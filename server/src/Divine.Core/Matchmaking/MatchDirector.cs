using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>
    /// The application service behind the Match API. It runs the matchmaking queue, creates matches,
    /// advances every match on the clock and records wins.
    /// MVP rule: a fixed room of four, filled by the first four players in the queue.
    /// </summary>
    public sealed partial class MatchDirector
    {
        public const int RoomSize = 4;

        private readonly IClock _clock;
        private readonly ICustodyPort _custody;
        private readonly Func<string, ILedgerPort> _ledgerFor;
        private readonly IProfileStore _profiles;
        private readonly IFaucet? _faucet;
        private readonly IMatchHistory? _history;
        private readonly long _botFillSeconds;
        private readonly MatchQueue _queue = new MatchQueue(RoomSize);
        private readonly Dictionary<string, MatchEntry> _matches = new Dictionary<string, MatchEntry>();
        private readonly Dictionary<string, string> _openMatchOf = new Dictionary<string, string>();
        private readonly HashSet<string> _recorded = new HashSet<string>();
        private readonly object _gate = new object();
        private int _counter;

        public MatchDirector(IClock clock, ICustodyPort custody, Func<string, ILedgerPort> ledgerFor, IProfileStore profiles,
            IFaucet? faucet = null, long botFillSeconds = 0, int matchesSoFar = 0, IMatchHistory? history = null)
        {
            _counter = matchesSoFar; // ids continue after the matches an earlier run left in the ledger
            _faucet = faucet;
            _history = history;
            _botFillSeconds = botFillSeconds;
            _clock = clock;
            _custody = custody;
            _ledgerFor = ledgerFor;
            _profiles = profiles;
        }

        /// <summary>Everything that touches matches runs under this lock, so requests never interleave.</summary>
        public T Run<T>(Func<T> action)
        {
            lock (_gate) return Execute(action);
        }

        public IReadOnlyCollection<MatchEntry> Matches => _matches.Values.ToList();

        public bool IsQueued(string wallet) => _queue.Contains(wallet);

        public string? OpenMatchOf(string wallet) =>
            _openMatchOf.TryGetValue(wallet, out string? id) && IsLive(_matches[id]) ? id : null;

        public MatchEntry Get(string id) =>
            _matches.TryGetValue(id, out MatchEntry? entry) ? entry : throw new InvalidOperationException("NOT_FOUND");

        /// <summary>Join the queue. When four are waiting, a match opens and goes to funding.</summary>
        public MatchEntry? Enqueue(string wallet, long stake, bool withBots = false)
        {
            if (stake < 0 || stake > Usdc.MaxEntryStake) throw new ArgumentOutOfRangeException(nameof(stake));
            if (IsQueued(wallet) || OpenMatchOf(wallet) != null) throw new InvalidOperationException("ALREADY_IN_MATCH");

            if (withBots) return Create(new List<KeyValuePair<string, long>> { new KeyValuePair<string, long>(wallet, stake) });
            var room = _queue.Add(wallet, stake, _clock.NowSeconds);
            return room == null ? null : Create(room);
        }

        public void LeaveQueue(string wallet)
        {
            if (!IsQueued(wallet)) throw new InvalidOperationException("NOT_QUEUED");
            _queue.Remove(wallet);
        }

        private MatchEntry Create(List<KeyValuePair<string, long>> room)
        {
            string id = "m" + (++_counter);
            var bots = BotRoster.Names(id, RoomSize - room.Count);
            foreach (string bot in bots) room.Add(new KeyValuePair<string, long>(bot, room[0].Value));
            ILedgerPort ledger = _ledgerFor(id);
            var match = new Match(id, RoomSize, _store == null ? _clock : new MatchTime(_clock.NowSeconds), _custody, ledger);
            foreach (var player in room) match.Join(player.Key, player.Value);

            var draws = ChampionDraw.For(room.Select(p => p.Key).ToList(), _counter * 7919);
            var entry = new MatchEntry(id, match, ledger, draws);
            _matches[id] = entry;
            _store?.Attach(entry);
            foreach (var player in room) _openMatchOf[player.Key] = id;
            PayForBots(match, bots, room[0].Value);
            return entry;
        }

        /// <summary>Advance every match on the clock and settle the ones that have a clear winner.</summary>
        public void Tick()
        {
            FillStaleRoom();
            foreach (MatchEntry entry in _matches.Values.ToList())
            {
                if (_store != null) _store.Advance(entry, _clock.NowSeconds);
                else entry.Match.Tick();
                if (entry.Match.CanFinish) Complete(entry);
            }
        }

        private void PayForBots(Match match, List<string> bots, long stake)
        {
            if (bots.Count == 0) return;
            if (_faucet == null) throw new InvalidOperationException("BOTS_UNAVAILABLE");
            foreach (string bot in bots)
            {
                _faucet.Grant(bot, Usdc.Ticket + stake, "bot ticket");
                match.Pay(bot);
            }
        }

        /// <summary>Players who waited too long start anyway, with bots in the empty seats.</summary>
        private void FillStaleRoom()
        {
            if (_botFillSeconds <= 0 || _faucet == null) return;
            var room = _queue.TakeIfWaitedLongerThan(_botFillSeconds, _clock.NowSeconds);
            if (room != null) Create(room);
        }

        /// <summary>Settle a finished match and record the win. Safe to repeat.</summary>
        public Settlement Complete(MatchEntry entry)
        {
            Settlement result = entry.Match.Finish();
            if (_recorded.Add(entry.Id))
                foreach (var winner in entry.Match.FinalStandings.Where(w => entry.Match.PlaceOf(w) == 1 && !entry.Bots.Contains(w)))
                    _profiles.RecordWin(winner, entry.Draws[winner].Pantheon);
            _history?.Record(MatchRecorder.Build(entry, _clock.NowSeconds));
            return result;
        }

        private static bool IsLive(MatchEntry e) =>
            e.Match.State != MatchState.Settled && e.Match.State != MatchState.Cancelled;
    }
}

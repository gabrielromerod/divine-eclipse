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
        private readonly Dictionary<string, MatchQueue> _queues = new Dictionary<string, MatchQueue>();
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

        /// <summary>
        /// The same lock for work that only reads match state, such as building a frame. It skips the
        /// store transaction, so sixty reads a second per player no longer wait on the database.
        /// </summary>
        public T Read<T>(Func<T> action)
        {
            lock (_gate) return action();
        }

        // Keep historical lookups independent of the simulation and snapshot working set.
        private readonly List<MatchEntry> _running = new List<MatchEntry>();
        public IReadOnlyList<MatchEntry> Running => _running;
        public void ForgetFinishedSteps() => _running.RemoveAll(e => !IsLive(e) && e.Match.Result != null);

        public IReadOnlyCollection<MatchEntry> Matches => _matches.Values.ToList();

        public bool IsQueued(string wallet) => _queues.Values.Any(q => q.Contains(wallet));

        public string? OpenMatchOf(string wallet) =>
            _openMatchOf.TryGetValue(wallet, out string? id) && IsLive(_matches[id]) && _matches[id].Match.Roster.Contains(wallet) ? id : null;

        public MatchEntry Get(string id) =>
            _matches.TryGetValue(id, out MatchEntry? entry) ? entry : throw new InvalidOperationException("NOT_FOUND");

        /// <summary>Advance every match on the clock and settle the ones that have a clear winner.</summary>
        public void Tick()
        {
            FillStaleRoom();
            foreach (MatchEntry entry in _running.ToList())
            {
                if (_store != null) _store.Advance(entry, _clock.NowSeconds);
                else entry.Match.Tick();
                if (entry.Match.CanFinish) Complete(entry);
            }
        }

        /// <summary>Settle a finished match and record the win. Safe to repeat.</summary>
        public Settlement Complete(MatchEntry entry)
        {
            Settlement result = entry.Match.Finish();
            // A Devnet result stays provisional until the verified payout worker confirms it.
            if (entry.Mode == "solana") return result;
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

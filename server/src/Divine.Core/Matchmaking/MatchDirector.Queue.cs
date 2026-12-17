using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    public sealed partial class MatchDirector
    {
        public IBotSeats? Seats { get; set; }

        public MatchEntry? Enqueue(string wallet, long stake, bool withBots = false,
            string mode = "simulated", string difficulty = "normal")
        {
            Guard.Require(mode == "simulated" || mode == "solana", "BAD_MODE");
            Guard.Require(difficulty == "easy" || difficulty == "normal" || difficulty == "hard", "BAD_DIFFICULTY");
            if (stake < 0 || stake > Usdc.MaxEntryStake) throw new ArgumentOutOfRangeException(nameof(stake));
            if (IsQueued(wallet) || OpenMatchOf(wallet) != null) throw new InvalidOperationException("ALREADY_IN_MATCH");
            if (withBots)
                return Create(new List<KeyValuePair<string, long>> { new KeyValuePair<string, long>(wallet, stake) }, mode, difficulty);
            string key = mode;
            if (!_queues.TryGetValue(key, out var queue)) _queues[key] = queue = new MatchQueue(RoomSize);
            string level = queue.Difficulty;
            var room = queue.Add(wallet, stake, _clock.NowSeconds, difficulty);
            return room == null ? null : Create(room, mode, level);
        }

        public void LeaveQueue(string wallet)
        {
            var queue = _queues.Values.FirstOrDefault(q => q.Contains(wallet));
            if (queue == null) throw new InvalidOperationException("NOT_QUEUED");
            queue.Remove(wallet);
        }

        private MatchEntry Create(List<KeyValuePair<string, long>> room, string mode, string difficulty)
        {
            string id = "m" + (_counter + 1);
            int missing = RoomSize - room.Count;
            var bots = mode == "simulated" ? BotRoster.Names(id, missing) : ChainSeats(missing);
            if (bots.Count > 0 && mode == "simulated" && _faucet == null) throw new InvalidOperationException("BOTS_UNAVAILABLE");
            foreach (string bot in bots) room.Add(new KeyValuePair<string, long>(bot, 0));
            Guard.Require(room.Select(p => p.Key).Distinct().Count() == RoomSize, "BAD_ROSTER");
            ILedgerPort ledger = _ledgerFor(id);
            var match = new Match(id, RoomSize, _store == null ? _clock : new MatchTime(_clock.NowSeconds), _custody, ledger);
            foreach (var player in room) match.Join(player.Key, player.Value);
            var draws = ChampionDraw.For(room.Select(p => p.Key).ToList(), ++_counter * 7919);
            var entry = new MatchEntry(id, match, ledger, draws, mode, bots, difficulty);
            _matches[id] = entry;
            _store?.Attach(entry);
            foreach (var player in room) _openMatchOf[player.Key] = id;
            if (Seats == null && mode == "simulated")
            {
                foreach (var bot in bots)
                {
                    _faucet!.Grant(bot, Usdc.Ticket, "offline bot ticket");
                    match.Pay(bot);
                }
            }
            return entry;
        }

        private List<string> ChainSeats(int count)
        {
            if (count == 0) return new List<string>();
            var wallets = Seats?.Available(RoomSize) ?? new List<string>();
            var free = wallets.Where(w => OpenMatchOf(w) == null && !IsQueued(w)).Take(count).ToList();
            Guard.Require(free.Count == count, "BOTS_UNAVAILABLE");
            return free;
        }

        private void FillStaleRoom()
        {
            if (_botFillSeconds <= 0 || _faucet == null) return;
            foreach (var pair in _queues)
            {
                string level = pair.Value.Difficulty;
                if (pair.Key == "solana" && pair.Value.Count > 0)
                {
                    try { ChainSeats(RoomSize - pair.Value.Count); }
                    catch (InvalidOperationException e) when (e.Message == "BOTS_UNAVAILABLE") { continue; }
                }
                var room = pair.Value.TakeIfWaitedLongerThan(_botFillSeconds, _clock.NowSeconds);
                if (room != null) Create(room, pair.Key, level);
            }
        }
    }
}

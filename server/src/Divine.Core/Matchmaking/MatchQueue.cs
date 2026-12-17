using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>Players waiting for a room, in arrival order, with the stake each chose.</summary>
    internal sealed class MatchQueue
    {
        private readonly int _roomSize;
        private readonly List<Waiter> _waiting = new List<Waiter>();

        private sealed class Waiter
        {
            public string Wallet = "";
            public long Stake;
            public long Since;
            public string Difficulty = "normal";
        }

        public MatchQueue(int roomSize) { _roomSize = roomSize; }

        public string Difficulty => _waiting.Count == 0 ? "normal" : _waiting[0].Difficulty;
        public int Count => _waiting.Count;
        public bool Contains(string wallet) => _waiting.Any(w => w.Wallet == wallet);

        /// <summary>Adds a player. Returns a full room when enough are waiting, otherwise null.</summary>
        public List<KeyValuePair<string, long>>? Add(string wallet, long stake, long now, string difficulty = "normal")
        {
            _waiting.Add(new Waiter { Wallet = wallet, Stake = stake, Since = now, Difficulty = difficulty });
            if (_waiting.Count < _roomSize) return null;
            return Take(_roomSize);
        }

        public void Remove(string wallet)
        {
            if (_waiting.RemoveAll(w => w.Wallet == wallet) == 0) throw new InvalidOperationException("NOT_QUEUED");
        }

        /// <summary>Everyone waiting once the longest wait reaches the limit, else nothing.</summary>
        public List<KeyValuePair<string, long>>? TakeIfWaitedLongerThan(long seconds, long now)
        {
            if (_waiting.Count == 0 || now - _waiting[0].Since < seconds) return null;
            return Take(_waiting.Count);
        }

        private List<KeyValuePair<string, long>> Take(int count)
        {
            var room = _waiting.Take(count).Select(w => new KeyValuePair<string, long>(w.Wallet, w.Stake)).ToList();
            _waiting.RemoveRange(0, count);
            return room;
        }
    }
}

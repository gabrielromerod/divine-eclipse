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
            public QueueSeat Seat = null!;
            public long Since;
            public string Difficulty = "normal";
        }

        public MatchQueue(int roomSize) { _roomSize = roomSize; }

        public string Difficulty => _waiting.Count == 0 ? "normal" : _waiting[0].Difficulty;
        public int Count => _waiting.Count;
        public bool Contains(string wallet) => _waiting.Any(w => w.Seat.Wallet == wallet);

        /// <summary>Adds a player. Returns a full room when enough are waiting, otherwise null.</summary>
        public List<QueueSeat>? Add(QueueSeat seat, long now, string difficulty = "normal")
        {
            _waiting.Add(new Waiter { Seat = seat, Since = now, Difficulty = difficulty });
            if (_waiting.Count < _roomSize) return null;
            return Take(_roomSize);
        }

        public void Remove(string wallet)
        {
            if (_waiting.RemoveAll(w => w.Seat.Wallet == wallet) == 0) throw new InvalidOperationException("NOT_QUEUED");
        }

        /// <summary>Everyone waiting once the longest wait reaches the limit, else nothing.</summary>
        public List<QueueSeat>? TakeIfWaitedLongerThan(long seconds, long now)
        {
            if (_waiting.Count == 0 || now - _waiting[0].Since < seconds) return null;
            return Take(_waiting.Count);
        }

        private List<QueueSeat> Take(int count)
        {
            var room = _waiting.Take(count).Select(w => w.Seat).ToList();
            _waiting.RemoveRange(0, count);
            return room;
        }
    }
}

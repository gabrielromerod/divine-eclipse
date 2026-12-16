using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>Players waiting for a room, in arrival order, with the stake each chose.</summary>
    internal sealed class MatchQueue
    {
        private readonly int _roomSize;
        private readonly List<KeyValuePair<string, long>> _waiting = new List<KeyValuePair<string, long>>();

        public MatchQueue(int roomSize) { _roomSize = roomSize; }

        public bool Contains(string wallet) => _waiting.Any(w => w.Key == wallet);

        /// <summary>Adds a player. Returns a full room when enough are waiting, otherwise null.</summary>
        public List<KeyValuePair<string, long>>? Add(string wallet, long stake)
        {
            _waiting.Add(new KeyValuePair<string, long>(wallet, stake));
            if (_waiting.Count < _roomSize) return null;

            var room = _waiting.Take(_roomSize).ToList();
            _waiting.RemoveRange(0, _roomSize);
            return room;
        }

        public void Remove(string wallet)
        {
            if (_waiting.RemoveAll(w => w.Key == wallet) == 0) throw new InvalidOperationException("NOT_QUEUED");
        }
    }
}

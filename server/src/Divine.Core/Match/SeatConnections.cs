using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>Each socket has a lease. An old socket cannot disconnect or control its replacement.</summary>
    public sealed class SeatConnections
    {
        public const int Grace = 60;
        private long _next;
        private readonly Dictionary<string, long> _leases = new Dictionary<string, long>();
        private readonly Dictionary<string, long> _deadlines = new Dictionary<string, long>();

        public long Attach(string wallet, long now)
        {
            Guard.Require(!_deadlines.TryGetValue(wallet, out var end) || now < end, "RESUME_EXPIRED");
            _deadlines.Remove(wallet);
            return _leases[wallet] = ++_next;
        }

        public bool Owns(string wallet, long lease) => _leases.TryGetValue(wallet, out var latest) && latest == lease;

        public bool Detach(string wallet, long lease, long now, bool startGrace = true)
        {
            if (!Owns(wallet, lease)) return false;
            _leases.Remove(wallet);
            if (startGrace) _deadlines[wallet] = now + Grace;
            return true;
        }

        public void AwaitFirstConnection(IEnumerable<string> humans, long now)
        {
            foreach (var wallet in humans)
                if (!_leases.ContainsKey(wallet) && !_deadlines.ContainsKey(wallet)) _deadlines.Add(wallet, now + Grace);
        }

        public Dictionary<string, long> Remaining(long now) =>
            _deadlines.ToDictionary(p => p.Key, p => Math.Max(0, p.Value - now));

        public void Restart(IEnumerable<string> humans, IReadOnlyDictionary<string, long> remaining, long now)
        {
            _leases.Clear();
            _deadlines.Clear();
            foreach (string wallet in humans)
                _deadlines[wallet] = now + (remaining.TryGetValue(wallet, out var left) ? Math.Min(Grace, Math.Max(0, left)) : Grace);
        }

        public IReadOnlyList<string> Due(long now) => _deadlines.Where(p => p.Value <= now).Select(p => p.Key).ToList();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>Allows at most <c>limit</c> calls per key in a sliding window of seconds.</summary>
    public sealed class RateLimiter
    {
        private readonly IClock _clock;
        private readonly int _limit;
        private readonly long _windowSeconds;
        private readonly Dictionary<string, List<long>> _calls = new Dictionary<string, List<long>>();

        public RateLimiter(IClock clock, int limit, long windowSeconds)
        {
            _clock = clock;
            _limit = limit;
            _windowSeconds = windowSeconds;
        }

        /// <summary>Counts the call, or throws RATE_LIMITED when the key made too many.</summary>
        public void Hit(string key)
        {
            lock (_calls)
            {
                long now = _clock.NowSeconds;
                if (!_calls.TryGetValue(key, out List<long>? times)) _calls[key] = times = new List<long>();
                times.RemoveAll(t => t <= now - _windowSeconds);
                if (times.Count >= _limit) throw new InvalidOperationException("RATE_LIMITED");
                times.Add(now);
            }
        }
    }
}

namespace Divine.Core
{
    /// <summary>Room-local seconds. Sample the live source or replay exact previously sampled instants.</summary>
    public sealed class MatchTime : IClock
    {
        private long _offset;
        public long NowSeconds { get; private set; }
        public long FundingAt { get; }
        public long StartedAt { get; private set; }

        public MatchTime(long createdAt) { FundingAt = NowSeconds = createdAt; }
        public void Started() => StartedAt = NowSeconds;
        public void Replay(long logical) => NowSeconds = logical;
        public void Resume(long logical, long actual)
        {
            NowSeconds = logical;
            _offset = actual - logical;
        }

        public void Observe(long actual) => NowSeconds = System.Math.Max(NowSeconds, actual - _offset);
    }
}

using Divine.Core;

namespace Divine.Fakes
{
    /// <summary>A clock that only moves when the test says so.</summary>
    public sealed class ManualClock : IClock
    {
        public long NowSeconds { get; private set; }

        public ManualClock(long startSeconds = 0) { NowSeconds = startSeconds; }

        public void Advance(long seconds) { NowSeconds += seconds; }
    }
}

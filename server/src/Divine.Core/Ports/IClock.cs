namespace Divine.Core
{
    /// <summary>Time source in whole seconds. The system clock in production, a manual one in tests.</summary>
    public interface IClock
    {
        long NowSeconds { get; }
    }
}

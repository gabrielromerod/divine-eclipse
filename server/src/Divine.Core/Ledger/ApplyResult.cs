namespace Divine.Core
{
    public enum ApplyStatus { Applied, Duplicate, Rejected }

    public sealed class ApplyResult
    {
        public ApplyStatus Status { get; }
        public string? Reason { get; }

        public ApplyResult(ApplyStatus status, string? reason = null)
        {
            Status = status;
            Reason = reason;
        }
    }
}

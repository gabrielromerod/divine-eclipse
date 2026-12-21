using Divine.Core;

namespace Divine.Api.Composition;

public static class FundingWindow
{
    public static long Sign(this IConfiguration? config) =>
        Math.Clamp(config?.GetValue<long?>("FundingSeconds") ?? MatchTiming.FundingSeconds,1,600);
    public static long Grace(this IConfiguration? config) =>
        Math.Clamp(config?.GetValue<long?>("ReceiptGraceSeconds") ?? MatchTiming.ReceiptGraceSeconds,0,60);
}

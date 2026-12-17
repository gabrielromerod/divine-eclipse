using Divine.Api.Http;
using Divine.Api.Logging;

namespace Divine.Api.Endpoints
{
    /// <summary>Reads the newest server log lines, so a problem on the phone can be traced without opening files.</summary>
    public static class LogEndpoints
    {
        public static void MapOperatorLogs(this IEndpointRouteBuilder app)
        {
            // /operator/logs?take=100&level=Warning&contains=payment&after=0 (after = last seq already seen)
            app.MapGet("/operator/logs", (HttpContext http, IConfiguration config, int? take, string? level, string? contains, long? after) =>
            {
                http.RequireOperator(config);
                return Results.Ok(LogSetup.Recent.Read(take ?? 100, level, contains, after ?? 0));
            });
        }
    }
}

using System.Text.Json;

namespace Divine.Api.Http
{
    /// <summary>Turns rule failures into JSON errors with a stable code and the right status.</summary>
    public sealed class ErrorMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly ILogger<ErrorMiddleware> _log;

        public ErrorMiddleware(RequestDelegate next, ILogger<ErrorMiddleware> log) { _next = next; _log = log; }

        public async Task InvokeAsync(HttpContext context)
        {
            try { await _next(context); }
            catch (Exception error) { await Write(context, error); }
        }

        private async Task Write(HttpContext context, Exception error)
        {
            // A WebSocket that fails after the upgrade has no HTTP response left to write.
            if (context.Response.HasStarted) { _log.LogError("Realtime failure during {Kind}",error.GetType().Name); return; }
            (int status, string code) = Classify(error);
            if(code.Length>72 || code.Any(c=>!char.IsAsciiLetterUpper(c)&&c!='_'&&!char.IsAsciiDigit(c)))code="INTERNAL_ERROR";
            if (status >= 500) _log.LogError("Unhandled {Code} during {Kind}", code,error.GetType().Name);
            else _log.LogWarning("Refused {Code}",code);
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new { code, message = code });
        }

        private static (int status, string code) Classify(Exception error) => error switch
        {
            ArgumentOutOfRangeException => (400, "STAKE_OUT_OF_RANGE"),
            ArgumentException or JsonException or BadHttpRequestException => (400, "BAD_REQUEST"),
            InvalidOperationException e => (StatusFor(e.Message), CodeOf(e.Message)),
            _ => (500, "INTERNAL_ERROR"),
        };

        private static string CodeOf(string message)
        {
            int colon = message.IndexOf(':');
            return colon < 0 ? message : message.Substring(0, colon);
        }

        private static int StatusFor(string message)
        {
            string code = CodeOf(message);
            if (code.EndsWith("NOT_FOUND", StringComparison.Ordinal)) return 404;
            return code switch
            {
                "UNAUTHORIZED" or "BAD_SIGNATURE" or "CHALLENGE_EXPIRED" => 401,
                "FORBIDDEN" => 403,
                "RATE_LIMITED" => 429,
                "SPLIT_INVALID" or "WRONG_TICK" or "BAD_LOADOUT" => 400,
                _ => 409,
            };
        }
    }
}

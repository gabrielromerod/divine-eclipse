using System.Text.Json;

namespace Divine.Api.Http
{
    /// <summary>Turns rule failures into JSON errors with a stable code and the right status.</summary>
    public sealed class ErrorMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorMiddleware(RequestDelegate next) { _next = next; }

        public async Task InvokeAsync(HttpContext context)
        {
            try { await _next(context); }
            catch (Exception error) { await Write(context, error); }
        }

        private static async Task Write(HttpContext context, Exception error)
        {
            // A WebSocket that fails after the upgrade has no HTTP response left to write.
            if (context.Response.HasStarted) { Console.Error.WriteLine("Realtime failure: " + error); return; }
            (int status, string code) = Classify(error);
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new { code, message = error.Message });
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
                "SPLIT_INVALID" or "WRONG_TICK" => 400,
                _ => 409,
            };
        }
    }
}

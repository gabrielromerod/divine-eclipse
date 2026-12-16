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
            (int status, string code) = Classify(error);
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new { code, message = error.Message });
        }

        private static (int status, string code) Classify(Exception error) => error switch
        {
            ArgumentOutOfRangeException => (400, "STAKE_OUT_OF_RANGE"),
            JsonException or BadHttpRequestException => (400, "BAD_REQUEST"),
            InvalidOperationException e => (StatusFor(e.Message), CodeOf(e.Message)),
            _ => (500, "INTERNAL_ERROR"),
        };

        private static string CodeOf(string message)
        {
            int colon = message.IndexOf(':');
            return colon < 0 ? message : message.Substring(0, colon);
        }

        private static int StatusFor(string message) => CodeOf(message) switch
        {
            "UNAUTHORIZED" or "BAD_SIGNATURE" => 401,
            "FORBIDDEN" => 403,
            "NOT_FOUND" => 404,
            _ => 409,
        };
    }
}

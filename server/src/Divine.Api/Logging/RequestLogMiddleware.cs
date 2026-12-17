using System.Diagnostics;
using Serilog.Context;

namespace Divine.Api.Logging
{
    /// <summary>
    /// Logs every call once with its status and time, and tags all lines of that call with a request id
    /// that is also sent back in X-Request-Id. Reads are quiet; changes and failures are not.
    /// </summary>
    public sealed class RequestLogMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLogMiddleware> _log;

        public RequestLogMiddleware(RequestDelegate next, ILogger<RequestLogMiddleware> log) { _next = next; _log = log; }

        public async Task InvokeAsync(HttpContext context)
        {
            string id = context.Request.Headers["X-Request-Id"].FirstOrDefault() ?? Guid.NewGuid().ToString("N")[..8];
            context.Response.Headers["X-Request-Id"] = id;
            var clock = Stopwatch.StartNew();
            using (LogContext.PushProperty("req", id))
            {
                try { await _next(context); }
                finally { Write(context, clock.ElapsedMilliseconds); }
            }
        }

        private void Write(HttpContext context, long ms)
        {
            int status = context.Response.StatusCode;
            bool quiet = HttpMethods.IsGet(context.Request.Method) && status < 400;
            var level = status >= 500 ? LogLevel.Error : status >= 400 ? LogLevel.Warning : quiet ? LogLevel.Debug : LogLevel.Information;
            _log.Log(level, "{Method} {Path} -> {Status} in {Ms} ms", context.Request.Method, context.Request.Path, status, ms);
        }
    }
}

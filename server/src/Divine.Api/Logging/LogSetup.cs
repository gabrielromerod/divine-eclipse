using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;
using Serilog.Sinks.Grafana.Loki;

namespace Divine.Api.Logging
{
    /// <summary>
    /// One place that decides where the server writes its story: readable lines on the console,
    /// one JSON line per event in logs/, the last lines in memory for GET /operator/logs and,
    /// when LokiUrl is set, a stream to Loki so Grafana can search it.
    /// </summary>
    public static class LogSetup
    {
        public static readonly RingBufferSink Recent = new(2000);

        public static void UseDivineLogging(this WebApplicationBuilder builder)
        {
            var config = builder.Configuration;
            var level = Enum.TryParse(config["LogLevel"], true, out LogEventLevel parsed) ? parsed : LogEventLevel.Information;
            var logger = new LoggerConfiguration()
                .MinimumLevel.Is(level)
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .Enrich.WithProperty("app", "divine-api")
                .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext:l,-14} {Message:lj}{NewLine}{Exception}")
                .WriteTo.File(new CompactJsonFormatter(), "logs/divine-.log", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
                .WriteTo.Sink(Recent);

            string? loki = config["LokiUrl"];
            if (!string.IsNullOrWhiteSpace(loki))
                logger.WriteTo.GrafanaLoki(loki, labels: new[] { new LokiLabel { Key = "app", Value = "divine-api" } });

            Log.Logger = logger.CreateLogger();
            builder.Host.UseSerilog(Log.Logger);
        }
    }
}

using Serilog.Core;
using Serilog.Events;

namespace Divine.Api.Logging
{
    public sealed record LogLine(long Seq, DateTimeOffset At, string Level, string Source, string Message);

    /// <summary>Keeps the last log lines in memory so the operator can read them without opening files.</summary>
    public sealed class RingBufferSink : ILogEventSink
    {
        private readonly object _gate = new();
        private readonly Queue<LogLine> _lines = new();
        private readonly int _capacity;
        private long _seq;

        public RingBufferSink(int capacity) { _capacity = capacity; }

        public void Emit(LogEvent logEvent)
        {
            string source = logEvent.Properties.TryGetValue("SourceContext", out var value) ? value.ToString().Trim('"') : "";
            string message = logEvent.RenderMessage();
            if (logEvent.Exception != null) message += " | " + logEvent.Exception.GetType().Name + ": " + logEvent.Exception.Message;
            lock (_gate)
            {
                _lines.Enqueue(new LogLine(++_seq, logEvent.Timestamp, logEvent.Level.ToString(), ShortName(source), message));
                while (_lines.Count > _capacity) _lines.Dequeue();
            }
        }

        /// <summary>The newest lines first, filtered by minimum level and text, newer than <paramref name="after"/>.</summary>
        public IReadOnlyList<LogLine> Read(int take, string? level, string? contains, long after)
        {
            LogEventLevel minimum = Enum.TryParse(level, true, out LogEventLevel parsed) ? parsed : LogEventLevel.Verbose;
            lock (_gate)
                return _lines.Where(l => l.Seq > after)
                    .Where(l => Enum.Parse<LogEventLevel>(l.Level) >= minimum)
                    .Where(l => string.IsNullOrEmpty(contains) || l.Message.Contains(contains, StringComparison.OrdinalIgnoreCase)
                                || l.Source.Contains(contains, StringComparison.OrdinalIgnoreCase))
                    .Reverse().Take(Math.Clamp(take, 1, 1000)).ToList();
        }

        private static string ShortName(string source)
        {
            int dot = source.LastIndexOf('.');
            return dot < 0 ? source : source.Substring(dot + 1);
        }
    }
}

using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>One movement of money. Every event is a set of these.</summary>
    public sealed class LedgerEntry
    {
        public string From { get; }
        public string To { get; }
        public long Amount { get; }

        public LedgerEntry(string from, string to, long amount)
        {
            From = from;
            To = to;
            Amount = amount;
        }
    }

    /// <summary>An economic event with a unique, deterministic ID so retries cannot pay twice.</summary>
    public sealed class LedgerEvent
    {
        public string EventId { get; }
        public string Type { get; }
        public IReadOnlyList<LedgerEntry> Entries { get; }

        public LedgerEvent(string eventId, string type, IReadOnlyList<LedgerEntry> entries)
        {
            EventId = eventId;
            Type = type;
            Entries = entries;
        }
    }
}

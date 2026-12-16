using System;
using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>Well-known ledger account names.</summary>
    public static class Accounts
    {
        public const string External = "external";
        public const string Pot = "pot";
        public const string Contracts = "contracts";
        public const string Loot = "loot";
        public const string Ascension = "ascension";
        public const string Reserve = "reserve";
        public const string Forfeit = "forfeit";
        public static string Earnings(string player) => "earnings:" + player;
        public static string Armor(string player) => "armor:" + player;
        public static string Returned(string player) => "returned:" + player;
    }

    /// <summary>One movement of money. Every event is a set of these and sums to zero.</summary>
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

    /// <summary>Port to the match ledger. Fake now, MagicBlock rollup later.</summary>
    public interface ILedgerPort
    {
        ApplyResult Apply(LedgerEvent ledgerEvent);
        long Balance(string account);
        IReadOnlyList<LedgerEvent> Events { get; }
        IReadOnlyDictionary<string, long> Snapshot();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Divine.Core;

namespace Divine.Persistence
{
    /// <summary>
    /// The match ledger in SQLite. Every event applies all or nothing inside one transaction,
    /// a repeated event ID is ignored, and no account except external can go negative.
    /// The rollup worker reads the same ordered ledger. Recording times never enter the economic digest.
    /// </summary>
    public sealed class SqliteLedger : ILedgerPort
    {
        private readonly SqliteDatabase _db;
        private readonly string _matchId;

        public SqliteLedger(SqliteDatabase db, string matchId)
        {
            _db = db;
            _matchId = matchId;
        }

        public IReadOnlyList<LedgerEvent> Events => _db
            .Query("SELECT event_id, type, entries, recorded_at FROM ledger_events WHERE match_id = $m ORDER BY seq", ("$m", _matchId))
            .Select(r => new LedgerEvent((string)r[0]!, (string)r[1]!,
                JsonSerializer.Deserialize<List<LedgerEntry>>((string)r[2]!)!, (long)r[3]!))
            .ToList();

        public long Balance(string account) =>
            Convert.ToInt64(_db.Scalar(
                "SELECT balance FROM ledger_balances WHERE match_id = $m AND account = $a",
                ("$m", _matchId), ("$a", account)) ?? 0L);

        public IReadOnlyDictionary<string, long> Snapshot() => _db
            .Query("SELECT account, balance FROM ledger_balances WHERE match_id = $m", ("$m", _matchId))
            .ToDictionary(r => (string)r[0]!, r => Convert.ToInt64(r[1]));

        public ApplyResult Apply(LedgerEvent ledgerEvent) =>
            _db.InTransaction(() => ApplyInside(ledgerEvent));

        private ApplyResult ApplyInside(LedgerEvent ledgerEvent)
        {
            if (AlreadySeen(ledgerEvent.EventId)) return new ApplyResult(ApplyStatus.Duplicate);

            var balances = Snapshot().ToDictionary(p => p.Key, p => p.Value);
            string? problem = ApplyEntries(ledgerEvent, balances);
            if (problem != null) return new ApplyResult(ApplyStatus.Rejected, problem);

            Save(ledgerEvent, balances);
            return new ApplyResult(ApplyStatus.Applied);
        }

        private static string? ApplyEntries(LedgerEvent ledgerEvent, Dictionary<string, long> balances)
        {
            foreach (LedgerEntry entry in ledgerEvent.Entries)
            {
                if (entry.Amount <= 0) return "Amount must be positive.";
                if (entry.From == entry.To) return "Same account on both sides.";
                balances[entry.From] = balances.GetValueOrDefault(entry.From) - entry.Amount;
                balances[entry.To] = balances.GetValueOrDefault(entry.To) + entry.Amount;
            }
            var overdrawn = balances.FirstOrDefault(p => p.Key != Accounts.External && p.Value < 0);
            return overdrawn.Key == null ? null : "Insufficient funds in " + overdrawn.Key + ".";
        }

        private bool AlreadySeen(string eventId) =>
            _db.Scalar("SELECT 1 FROM ledger_events WHERE match_id = $m AND event_id = $e",
                ("$m", _matchId), ("$e", eventId)) != null;

        private void Save(LedgerEvent ledgerEvent, Dictionary<string, long> balances)
        {
            long seq = Convert.ToInt64(_db.Scalar(
                "SELECT COUNT(*) FROM ledger_events WHERE match_id = $m", ("$m", _matchId))) + 1;
            _db.Execute("INSERT INTO ledger_events (match_id, event_id, seq, type, entries, recorded_at) VALUES ($m, $e, $s, $t, $j, unixepoch())",
                ("$m", _matchId), ("$e", ledgerEvent.EventId), ("$s", seq), ("$t", ledgerEvent.Type),
                ("$j", JsonSerializer.Serialize(ledgerEvent.Entries)));
            var proof=EventProof.From(ledgerEvent);
            _db.Execute("INSERT INTO ledger_witness VALUES($m,$n,$i,$d)",("$m",_matchId),("$n",seq),
                ("$i",proof.Id),("$d",proof.Digest));
            foreach (var pair in balances)
                _db.Execute(
                    "INSERT INTO ledger_balances (match_id, account, balance) VALUES ($m, $a, $b) " +
                    "ON CONFLICT (match_id, account) DO UPDATE SET balance = $b",
                    ("$m", _matchId), ("$a", pair.Key), ("$b", pair.Value));
        }
    }
}

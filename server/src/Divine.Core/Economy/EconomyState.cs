using System;
using System.Collections.Generic;
using System.Linq;

namespace Divine.Core
{
    /// <summary>
    /// What the economy of one match remembers: who joined, their stakes, the value left in
    /// each armor piece and who abandoned. The ledger holds the money itself.
    /// </summary>
    internal sealed class EconomyState
    {
        public string MatchId { get; }
        public ILedgerPort Ledger { get; }
        public List<string> Players { get; } = new List<string>();
        public Dictionary<string, long> Stake { get; } = new Dictionary<string, long>();
        public Dictionary<string, long[]> Pieces { get; } = new Dictionary<string, long[]>();
        public Dictionary<string, int> Breaks { get; } = new Dictionary<string, int>();
        public HashSet<string> Abandoned { get; } = new HashSet<string>();
        public HashSet<string> Purchases { get; } = new HashSet<string>();

        public EconomyState(string matchId, ILedgerPort ledger)
        {
            MatchId = matchId;
            Ledger = ledger;
        }

        /// <summary>Players still entitled to shared funds: everyone who did not abandon.</summary>
        public List<string> Eligible(string? except = null) =>
            Players.Where(p => p != except && !Abandoned.Contains(p)).ToList();

        /// <summary>Posts an event. Returns true only when it newly applied.</summary>
        public bool Post(string eventKey, string type, IReadOnlyList<LedgerEntry> entries)
        {
            var ledgerEvent = new LedgerEvent($"{MatchId}:{eventKey}", type, entries);
            ApplyResult result = Ledger.Apply(ledgerEvent);
            if (result.Status == ApplyStatus.Rejected)
                throw new InvalidOperationException("LEDGER_REJECTED: " + result.Reason);
            return result.Status == ApplyStatus.Applied;
        }

        /// <summary>The pot closes at exactly zero: every account except external is empty.</summary>
        public void AssertClosed()
        {
            foreach (var pair in Ledger.Snapshot())
                if (pair.Key != Accounts.External && pair.Value != 0)
                    throw new InvalidOperationException($"POT_NOT_CLOSED: {pair.Key} holds {pair.Value}");
        }
    }
}

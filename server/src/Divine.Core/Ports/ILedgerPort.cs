using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>Port to the match ledger. SQLite simulation now, MagicBlock rollup later.</summary>
    public interface ILedgerPort
    {
        /// <summary>Apply all entries or none. A repeated event ID has no effect.</summary>
        ApplyResult Apply(LedgerEvent ledgerEvent);

        long Balance(string account);

        IReadOnlyList<LedgerEvent> Events { get; }

        IReadOnlyDictionary<string, long> Snapshot();
    }
}

using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>A snapshot of every ledger balance at a point in the match.</summary>
    public sealed class Checkpoint
    {
        public int Index { get; }
        public long Elapsed { get; }
        public int Events { get; }
        public IReadOnlyDictionary<string, long> Balances { get; }

        internal Checkpoint(int index, long elapsed, int events, IReadOnlyDictionary<string, long> balances)
        {
            Index = index;
            Elapsed = elapsed;
            Events = events;
            Balances = balances;
        }
    }

    /// <summary>
    /// Commits the live ledger every 30 seconds. Here the commit is a stored snapshot. The MagicBlock
    /// adapter will commit the same snapshot to Solana.
    /// </summary>
    public sealed class CheckpointLog
    {
        public const long EverySeconds = 30;

        private readonly ILedgerPort _ledger;
        private readonly List<Checkpoint> _all = new List<Checkpoint>();
        private long _next = EverySeconds;

        internal CheckpointLog(ILedgerPort ledger) { _ledger = ledger; }

        public IReadOnlyList<Checkpoint> All => _all;

        internal void Tick(long elapsed)
        {
            if (elapsed < _next) return;
            _all.Add(new Checkpoint(_all.Count + 1, elapsed, _ledger.Events.Count, _ledger.Snapshot()));
            _next = elapsed - elapsed % EverySeconds + EverySeconds;
        }
    }
}

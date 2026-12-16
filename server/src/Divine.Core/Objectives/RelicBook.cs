using System;
using System.Collections.Generic;

namespace Divine.Core
{
    public enum RelicState { NotFunded, Funded, Captured }

    /// <summary>Approved relic timings (docs/07-economy.md).</summary>
    public static class RelicRules
    {
        public const long FundAtSeconds = 720;
        public const long CaptureSeconds = 20;
    }

    /// <summary>
    /// The Final Eclipse relic. At minute 12 the unclaimed contract and loot money funds it. A player
    /// who holds it for 20 uninterrupted seconds takes the whole fund. Enemy damage resets progress.
    /// </summary>
    internal sealed class RelicBook
    {
        private readonly MatchEconomy _economy;
        private readonly LootBook _loot;
        private string? _capturer;

        public RelicBook(MatchEconomy economy, LootBook loot)
        {
            _economy = economy;
            _loot = loot;
        }

        public RelicState State { get; private set; }
        public long Fund { get; private set; }
        public long Progress { get; private set; }
        public string? Winner { get; private set; }

        public void FundFrom(long elapsed)
        {
            if (State != RelicState.NotFunded) return;
            Guard.Require(elapsed >= RelicRules.FundAtSeconds, "WRONG_STATE");

            long contracts = _economy.Balance(Accounts.Contracts);
            long loot = _economy.Balance(Accounts.Loot);
            if (contracts + loot == 0) throw new InvalidOperationException("NOTHING_TO_FUND");

            var entries = new List<LedgerEntry>();
            if (contracts > 0) entries.Add(new LedgerEntry(Accounts.Contracts, Accounts.Relic, contracts));
            if (loot > 0) entries.Add(new LedgerEntry(Accounts.Loot, Accounts.Relic, loot));
            _economy.Record("relic:fund", "fund_relic", entries);
            Fund = contracts + loot;
            State = RelicState.Funded;
            _loot.VoidUnsecured();
        }

        /// <summary>Adds seconds of uninterrupted capture. Switching capturer starts over.</summary>
        public void Capture(string player, long seconds)
        {
            Guard.Require(State == RelicState.Funded && seconds > 0, "WRONG_STATE");
            if (_capturer != player) Progress = 0;
            _capturer = player;
            Progress = Math.Min(RelicRules.CaptureSeconds, Progress + seconds);
            if (Progress < RelicRules.CaptureSeconds) return;

            _economy.Record("relic:credit", "credit_relic", new[]
                { new LedgerEntry(Accounts.Relic, Accounts.Earnings(player), _economy.Balance(Accounts.Relic)) });
            Winner = player;
            State = RelicState.Captured;
        }

        public void Interrupt()
        {
            Progress = 0;
            _capturer = null;
        }

        /// <summary>At match end an uncaptured relic fund returns to the budget for equal sharing.</summary>
        public void ReleaseUncaptured()
        {
            long left = _economy.Balance(Accounts.Relic);
            if (left > 0)
                _economy.Record("relic:release", "release_relic", new[]
                    { new LedgerEntry(Accounts.Relic, Accounts.Contracts, left) });
        }
    }
}

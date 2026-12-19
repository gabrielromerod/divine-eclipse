using Divine.Core;
using Divine.Fakes;
using Divine.Persistence;

namespace Divine.Tests
{
    /// <summary>Four funded wallets, a manual clock and one match on SQLite ports.</summary>
    internal sealed class MatchRig
    {
        public readonly ManualClock Clock = new ManualClock();
        public readonly SqliteDatabase Db = TestKit.Database();
        public readonly SqliteCustody Custody;
        public readonly ILedgerPort Ledger;
        public readonly Match Match;
        public readonly long Funded;

        public MatchRig(long wallet = 30_000_000)
        {
            Custody = new SqliteCustody(Db);
            Ledger = new SqliteLedger(Db, "m1");
            foreach (string p in new[] { "zeus", "pacha", "rah", "inti" }) Custody.Grant(p, wallet, "test");
            Funded = Custody.TotalInWallets();
            Match = new Match("m1", 4, Clock, Custody, Ledger);
        }

        public void JoinAll(long zeusStake = 3_000_000, long pachaStake = 15_000_000)
        {
            Match.Join("zeus", zeusStake);
            Match.Join("pacha", pachaStake);
            Match.Join("rah", 0);
            Match.Join("inti", 0);
        }

        public void PayAll()
        {
            foreach (string p in new[] { "zeus", "pacha", "rah", "inti" }) Match.Pay(p);
        }

        public void ToCombat()
        {
            JoinAll();
            PayAll();
            Clock.Advance(MatchTiming.PreparationSeconds);
            Match.Tick();
        }

        /// <summary>Wallets plus the platform's share must equal what players funded.</summary>
        public long WalletsPlusReserve(Settlement result) => Custody.TotalInWallets() + result.PlatformReserve;
    }
}

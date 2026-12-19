using Divine.Core;

namespace Divine.Tests
{
    public class LoadoutSnapshotTests
    {
        [Fact]
        public void CacheAndBreakNeverRewriteTheOriginalQuote()
        {
            var rig=new MatchRig();
            var m=rig.Match;
            rig.JoinAll(0,0);
            var paid=new long[]{1_000_000,3_000_000,0};
            m.SetLoadout("zeus",paid);
            paid[0]=0;
            m.PiecesOf("zeus")[1]=0;
            rig.PayAll();
            m.Economy.GrantArmor("cache:test",Accounts.Contracts,"zeus",500_000);
            Assert.Equal(4_500_000,m.Economy.ArmorValue("zeus"));
            Assert.Equal(4_000_000,m.StakeOf("zeus"));
            Assert.Equal(new long[]{1_000_000,3_000_000,0},m.PiecesOf("zeus"));
            rig.Clock.Advance(MatchTiming.PreparationSeconds);
            m.Tick();
            m.BreakArmor("zeus",(ArmorPiece)0,new[]{new Attacker("ra",100)});
            Assert.Equal(new long[]{1_000_000,3_000_000,0},m.PiecesOf("zeus"));
            Assert.Equal(6_000_000,m.Cancel().Payouts["zeus"]);
        }
    }
}

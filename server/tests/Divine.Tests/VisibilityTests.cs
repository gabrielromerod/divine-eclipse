using Divine.Combat;
using Divine.Core;
using DivineEclipse.Arena;
using System.Text.Json;

namespace Divine.Tests
{
    public sealed class VisibilityTests
    {
        private readonly MatchRig rig = new();
        private readonly MatchCombat fight;
        public VisibilityTests()
        {
            rig.ToCombat();
            var data = ArenaData.Load();
            fight = new MatchCombat(data,rig.Match,rig.Match.Roster,new[] {"Zeus","Ra","Amaterasu","Inti"},
                Array.Empty<string>(),new ServerSurface(data.Grid),data.Grid.Passes);
        }

        [Fact]
        public void EnemyDamageAndBriefContestsResetPartialRelicSeconds()
        {
            rig.Clock.Advance(600);
            rig.Match.Tick();
            var player = fight.Game.Units[0];
            player.position = fight.World.Map.Relic.Point;
            for (int i=0;i<59;i++) fight.World.Control();
            Assert.Equal(1,rig.Match.Objectives.RelicProgress);
            fight.Game.Emit(new Notice(Signal.Damage,player,player.position,amount:10,other:fight.Game.Units[1]));
            Assert.Equal(0,rig.Match.Objectives.RelicProgress);
            for (int i=0;i<29;i++) fight.World.Control();
            Assert.Equal(0,rig.Match.Objectives.RelicProgress);
            fight.Game.Units[1].position = player.position;
            fight.World.Control();
            fight.Game.Units[1].position = new(17,0);
            for (int i=0;i<599;i++) fight.World.Control();
            Assert.Equal(19,rig.Match.Objectives.RelicProgress);
            fight.World.Control();
            Assert.Equal(RelicState.Captured,rig.Match.Objectives.RelicState);
        }

        [Fact]
        public void MaskedCarrierExposesNoPositionOrCombatNotice()
        {
            var game = fight.Game;
            var occupied = game.Map.sites.First(s => s.kind == "Cover" && s.region == 1);
            var hidden = game.Units[1];
            hidden.position = occupied.point;
            var me = game.Units[0];
            me.position = hidden.position + new GroundPoint(occupied.radius + 2,0);
            game.Sample(me); game.Sample(hidden);
            Assert.True(hidden.Hidden);
            Assert.False(game.Sees(me,hidden));
            rig.Match.Objectives.Pickup("l1","pacha");
            game.Emit(new Notice(Signal.Start,hidden,hidden.position,1));
            JsonElement Snapshot() => JsonSerializer.SerializeToElement(CombatFrame.For(fight,rig.Match,"zeus",0));
            var hiddenFrame = Snapshot();
            Assert.True(hiddenFrame.GetProperty("units")[1].GetProperty("masked").GetBoolean());
            Assert.False(hiddenFrame.GetProperty("units")[1].TryGetProperty("x",out _));
            Assert.DoesNotContain(hiddenFrame.GetProperty("events").EnumerateArray(),v=>v.GetProperty("Unit").GetInt32()==1);
            Assert.DoesNotContain(hiddenFrame.GetProperty("world").GetProperty("loot").EnumerateArray(),
                d => d.GetProperty("id").GetString() == "l1");
            hidden.revealed = game.Clock.After(game.Climate.coverReveal);
            Assert.True(game.Sees(me,hidden));
            Assert.True(Snapshot().GetProperty("units")[1].TryGetProperty("x",out _));
        }

        [Fact]
        public void AimIsLimitedToSixStepsAndCannotTrackAnUnseenTarget()
        {
            var game = fight.Game;
            var history = new AimHistory(game);
            var me = game.Units[0]; var rival = game.Units[1];
            me.position = new(0,12);
            game.Sample(me);
            for (int n=0;n<=20;n++)
            {
                rival.position = new(2 + n * .15f,12);
                game.Sample(rival); history.Save(game,n);
            }
            Assert.Equal(6,AimHistory.Steps);
            Assert.Equal(200,AimHistory.LimitMs);
            var cursor = new GroundPoint(4.1f,12);
            var recent = history.Resolve(game,me,cursor,14,20);
            Assert.Equal(1,recent.target);
            Assert.InRange(recent.aim.x,4.99f,5.01f);
            Assert.Equal(recent,history.Resolve(game,me,cursor,0,20));
            Assert.Equal(-1,history.Resolve(game,me,new GroundPoint(2,12),0,20).target);
            Assert.Equal(-1,history.Resolve(game,me,cursor,21,20).target);
            rival.ground.cover=39;
            Assert.Equal(-1,history.Resolve(game,me,cursor,14,20).target);
        }

        [Theory]
        [InlineData(300,10_500_000)]
        [InlineData(301,0)]
        public void EnvironmentalDefeatCreditsOnlyTheLastTenSeconds(int ticks,long expected)
        {
            var game = fight.Game;
            var victim = game.Units[1];
            var attacker = game.Units[0];
            game.Emit(new Notice(Signal.Damage,victim,victim.position,amount:20,other:attacker));
            for (int i=0;i<ticks;i++) game.Clock.Advance();
            game.Emit(new Notice(Signal.Defeat,victim,victim.position));
            Assert.Equal(expected,rig.Match.Economy.Balance(Accounts.Earnings("zeus")));
            Assert.Equal(0,rig.Match.Economy.ArmorValue("pacha"));
        }
    }
}

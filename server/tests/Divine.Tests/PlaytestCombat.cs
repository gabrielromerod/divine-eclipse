using Divine.Combat;
using Divine.Core;
using DivineEclipse.Arena;
namespace Divine.Tests;

public class PlaytestCombat
{
    static MatchCombat Create()
    {
        var r=new MatchRig();r.JoinAll(0,0);r.PayAll();
        return new MatchCombat(ArenaData.Load(),r.Match,r.Match.Roster,
            new[]{"Inti","Zeus","Ra","Amaterasu"},Array.Empty<string>());
    }

    [Theory]
    [InlineData(6)]
    [InlineData(24)]
    public void AreaImpact(int distance)
    {
        var fight=Create();
        var game=fight.Game;
        var hero=game.Player;
        hero.position=default;
        var requested=new GroundPoint(distance,0);
        var log=new List<string>();
        game.OnNotice+=n=>{
            if(n.subject==0 && n.slot==1)
                log.Add($"{game.Clock.Now:F4}s {n.kind} {n.point.x:F3},{n.point.z:F3}");
        };
        fight.AdvanceStep();
        fight.Submit(fight.Wallets[0],1,requested,false,0);
        for(int i=0;i<45;i++)fight.AdvanceStep();
        var impact=fight.Events.Single(e=>e.Kind=="Impact"&&e.Unit==0&&e.Slot==1);
        var start=fight.Events.Single(e=>e.Kind=="Start"&&e.Unit==0&&e.Slot==1);
        Assert.Equal(Math.Min(distance,game.Reach(hero,1)),impact.X,3);
        Assert.Equal(start.X,impact.X,3);
        Assert.Equal(start.Z,impact.Z,3);
        var dir=Environment.GetEnvironmentVariable("SWEEP_OUT");
        if(dir!=null)File.WriteAllLines(dir+"cast"+distance+".txt",log);
    }

    [Fact]
    public void MobileUsesVisibleNearestOrFacing()
    {
        var game=Create().Game;
        var hero=game.Player;
        hero.position=default;hero.direction=new(1,0);
        game.Units[1].position=new(2,0);
        game.Units[2].position=new(4,0);
        game.Units[1].masked=true;
        game.Units[3].position=new(15,0);
        Assert.True(game.Cast(hero,1,default,true));
        Assert.Equal(4,hero.aim.x);
        game=Create().Game;
        hero=game.Player;hero.position=default;hero.direction=new(1,0);
        foreach(var u in game.Units.Skip(1))u.masked=true;
        Assert.True(game.Cast(hero,1,default,true));
        Assert.Equal(game.Reach(hero,1),hero.aim.x);
    }

    [Fact]
    public void HealAfterQuietPeriodAndResetOnDamage()
    {
        var game=Create().Game;
        var hero=game.Player;
        hero.position=default;
        hero.hp=hero.MaxHp/2;
        float initial=hero.hp;
        while(game.Clock.Now+game.Clock.Step<game.Combat.regenDelay-.0001)game.Tick(default);
        Assert.Equal(initial,hero.hp);
        for(int i=0;i<30;i++)game.Tick(default);
        Assert.InRange(hero.hp-initial,hero.MaxHp*game.Combat.regenFraction-.1f,hero.MaxHp*game.Combat.regenFraction+.1f);
        var enemy=game.Units[1];
        enemy.position=new(3,0);
        Assert.True(game.Cast(enemy,0,default,true));
        for(int i=0;i<35;i++)game.Tick(default);
        Assert.True(hero.hp<initial);
        var wounded=hero.hp;
        for(int i=0;i<60;i++)game.Tick(default);
        Assert.Equal(wounded,hero.hp);
    }

    [Fact]
    public void BossPreservesFractionWhenRivalsArrive()
    {
        var game=Create().Game;
        var boss=game.Units.First(u=>u.Kind==Camp.Boss);
        game.Player.position=boss.position+new GroundPoint(1,0);
        game.Tick(default);
        float solo=boss.MaxHp;
        boss.hp=solo/2;
        game.Units[1].position=boss.position+new GroundPoint(0,2);
        game.Tick(default);
        Assert.Equal(solo*(1+game.Combat.bossExtraHp),boss.MaxHp,2);
        Assert.Equal(.5f,boss.hp/boss.MaxHp,3);
        Assert.Equal(1+game.Combat.bossExtraDamage,boss.bossDamageScale);
        game.Units[1].position=default;
        game.Tick(default);
        Assert.Equal(solo,boss.MaxHp,2);
        Assert.Equal(.5f,boss.hp/boss.MaxHp,3);
    }

    [Fact]
    public void SoloBossBasicAttack()
    {
        var game=Create().Game;
        var boss=game.Units.First(u=>u.Kind==Camp.Boss);
        game.Player.position=boss.position+new GroundPoint(2,0);
        game.Skip();
        double start=game.Clock.Now;
        while(game.Clock.Now-start<45 && boss.Alive && game.Player.Alive)
        {
            game.Order(0,0,boss.position,true,boss.Id);
            game.Tick(default);
        }
        var path=Environment.GetEnvironmentVariable("SWEEP_OUT");
        if(path!=null)File.WriteAllText(path+"boss.txt",$"{game.Player.Name} {game.Clock.Now-start:F2}s health {game.Player.hp} boss {boss.hp}");
        Assert.True(game.Player.Alive && !boss.Alive);
        Assert.InRange(game.Clock.Now-start,20,40);
    }
}

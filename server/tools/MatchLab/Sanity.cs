using Divine.Core;
using Divine.Combat;
using Divine.Persistence;
using Divine.Fakes;

namespace Divine.MatchLab;

// Local-only accelerated runs, with the same six-step batches as the hosted lab.
internal static class Sanity
{
    public static void Run()
    {
        var rng=new Random(21122026);
        var roster=ChampionDraw.Roster.ToArray();
        var ranged=new HashSet<string>{"Zeus","Athena","Ra","Anubis","Amaterasu","Tsukuyomi","Inti","Pachamama"};
        var groups=roster.GroupBy(d=>d.Pantheon).ToArray();
        Console.WriteLine("index,type,seat0,seat1,seat2,seat3,winner,range,steps");
        for(int i=0;i<100;i++)
        {
            Draw[] picks;
            do picks=groups.Select(g=>g.ElementAt(rng.Next(g.Count()))).OrderBy(_=>rng.Next()).ToArray();
            while(i<50 && picks.Count(p=>ranged.Contains(p.Champion))!=2);
            var db=new SqliteDatabase("Data Source=:memory:");
            var cash=new SqliteCustody(db);
            var ledger=new SqliteLedger(db,"m1");
            var time=new ManualClock();
            var m=new Match("m1",4,time,cash,ledger);
            var seats=new[]{"a","b","c","d"};
            foreach(var w in seats){cash.Grant(w,30000000,"test");m.Join(w,0);}
            foreach(var w in seats)m.Pay(w);
            var draws=seats.Zip(picks).ToDictionary(p=>p.First,p=>p.Second);
            var room=new MatchEntry("m1",m,ledger,draws,"simulated",seats);
            var engine=new GameEngine(ArenaData.Load());
            engine.Start(new MatchStart(room));
            for(int sec=0;sec<=MatchTiming.CombatEndSeconds+MatchTiming.SuddenDeathSeconds && !m.CanFinish;sec++)
            {
                for(int j=0;j<5;j++)FastClock.Batch(engine,m,6);
                time.Advance(1);
                m.Tick();
                if(m.State==MatchState.Ending && !m.CanFinish)engine.AdvanceStep();
            }
            m.Finish();
            m.Economy.AssertClosed();
            var winner=draws[m.FinalStandings.First()].Champion;
            Console.WriteLine($"{i},{(i<50?"controlled":"random")},{string.Join(",",picks.Select(p=>p.Champion))},{winner},{(ranged.Contains(winner)?"ranged":"melee")},{engine.Fight.Steps}");
        }
    }
}

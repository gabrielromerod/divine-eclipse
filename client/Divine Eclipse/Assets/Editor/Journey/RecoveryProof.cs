using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Experience;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        IEnumerator RecoveryPass()
        {
            string cold=Cache+"/relaunch";
            string prefix=Path.Combine(cold,File.ReadAllText(cold+"/latest"));
            var rows=new List<string>{"case,frame,ms,screen"};
            yield return Frames(12);
            foreach(string test in new[]{"fighting","pre-settlement","foregone"})
            {
                string dir=Path.Combine(prefix,test);
                string file=Directory.GetFiles(dir,"*.json").Single();
                string attempt=Path.Combine(Folder,Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(attempt);File.Copy(file,Path.Combine(attempt,Path.GetFileName(file)));
                wall=long.Parse(File.ReadAllText(dir+"/time"));
                host.StartSession(new MockBackend(new JournalStore(attempt),()=>wall,12),true,true);
                var auth=App.Boot(false,"cold-proof");
                double start=Time.realtimeSinceStartupAsDouble,prior=start;
                var times=new List<double>();
                while(!auth.IsCompleted&&times.Count<1400)
                {
                    yield return null;
                    double now=Time.realtimeSinceStartupAsDouble;
                    var dt=(now-prior)*1000;prior=now;times.Add(dt);
                    rows.Add(FormattableString.Invariant($"{test},{times.Count},{dt:F3},{App.Flow.Here}"));
                }
                Expect(auth.IsCompleted,"replay stalled");auth.GetAwaiter().GetResult();
                ExpectPage(Page.Home);
                Expect(App.Account.balance>0&&App.Account.tutorial,"restored wallet");
                var ordered=times.OrderBy(t=>t).ToArray();
                Log(FormattableString.Invariant($"{test} auth + reconstruction {times.Count} frames {(prior-start)*1000:F2} ms. p95 {ordered[(int)(times.Count*.95f)]:F2}, max {ordered.Last():F2} ms."));
                if(test!="foregone")Expect(times.Count>16,"replay did not yield");
                yield return Shot("Home-"+test);
                Submit(test=="pre-settlement"?"home.view":"go.resume");
                if(test=="fighting")
                {
                    yield return WaitFor(()=>App.Flow.Here==Page.Match||App.Flow.Here==Page.Eliminated,"restore combat");
                    Expect(App.Match.Phase==Phase.Combat&&App.Match.Id=="m2","combat mismatch");
                    yield return Shot("Match-restored");
                }
                else if(test=="pre-settlement")
                {
                    yield return WaitFor(()=>App.Flow.Here==Page.Results,"retrieve settlement");
                    Expect(App.Account.activity.Count(a=>a.type=="settlement")==1,"settlement count");
                    yield return Shot("Results-restored");
                }
                else
                {
                    yield return WaitFor(()=>App.Flow.Here==Page.Abandoned,"return to abandonment");
                    Expect(App.ArmorAtExit==3000000&&App.Forfeit==500000,"forfeit mismatch");
                    yield return Shot("Abandoned-restored");
                    string id=App.Match.Id;
                    Submit("go.home");yield return Frames(4);
                    wall+=(App.Rules.combatEndSeconds+App.Rules.suddenDeathSeconds)*1000L;
                    yield return WaitFor(()=>App.Account.history.Any(r=>r.id==id),"post-exit settlement");
                    Submit("go.history");
                    yield return WaitFor(()=>App.Flow.Here==Page.History&&!App.Flow.Busy,"load history");
                    yield return Frames(5);
                    Submit("open-"+id);
                    yield return WaitFor(()=>App.Flow.Here==Page.Detail&&!App.Flow.Busy,"open exit statement");
                    var r=App.Selected;
                    Expect(r.id==id&&r.forfeit==500000&&r.payout==3000000,"incorrect forfeited amount");
                    Expect(r.prize+r.returned+r.share+r.OtherActivity-r.forfeit==r.payout,"payout mismatch");
                    Expect(r.Net==-App.Rules.ticket,"entry should be the only loss");
                    Log($"After exit | activity {r.OtherActivity} | forfeited {r.forfeit} | armor {r.returned} | payout {r.payout} | net {r.Net}");
                    yield return Shot("Detail-forfeited");
                }
            }
            File.WriteAllLines(Folder+"/restart.csv",rows);
        }
    }
}

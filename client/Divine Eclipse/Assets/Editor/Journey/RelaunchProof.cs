using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DivineEclipse.Arena;
using DivineEclipse.Experience;
using UnityEngine;

namespace DivineEclipse.Tools
{
    // Run Seed in the first Unity Editor and Verify in a second process.
    // All identities and files are private to this fixture. Never use PlayerPrefs here.
    public static class RelaunchProof
    {
        const string Root="../../art/.scratch/journey/relaunch";
        const string Who="cold-proof";
        const long Start=1797480000603;
        static readonly string[] Cases={
            "lesson","waiting","assigned","intent","expired","paid","moving","disconnected",
            "fighting","foregone","pre-settlement","post-settlement","refund","receipt","repeat"
        };

        static void Check(bool condition,string detail)
        {
            if(!condition)throw new InvalidDataException("Relaunch failed | "+detail);
        }
        static void Do(Task task)=>task.GetAwaiter().GetResult();
        static string Key(string folder)=>Path.Combine(folder,JournalStore.Hash(Who)+".json");
        static string Stamp(Account user)
        {
            string text=string.Join("|",user.wallet,user.avatar,user.name,user.country,user.tutorial,user.lesson,
                user.queued,user.queuedAt,user.queueStake,user.serial,user.openMatchId,user.pendingResult,user.balance,
                user.wins,user.run?.digest,user.run?.reference,user.run?.abandoned,
                string.Join(",",user.activity.Select(e=>e.eventId+"@"+e.matchId+"/"+e.amount+"/"+e.time)),
                string.Join(",",user.history.Select(r=>r.id+"/"+r.state+"/"+r.place+"/"+r.Net+"/"+r.returned+"/"+r.refund+
                    "/"+string.Join("-",r.standings)+"/"+string.Join("-",r.payouts))));
            return JournalStore.Hash(text);
        }
        static void Snapshot(string prefix,string name,long now,int absentMs,MockBackend service,Action advance)
        {
            var folder=Path.Combine(prefix,name);
            Directory.CreateDirectory(folder);
            service.Checkpoint();
            File.Copy(Key(prefix),Key(folder));
            File.WriteAllText(Path.Combine(folder,"time"),(now+absentMs).ToString());
            if(absentMs>0)
            {
                advance();
                service.Step(absentMs*.001f);
                service.Checkpoint();
            }
            File.WriteAllText(Path.Combine(folder,"expected"),Stamp(service.User));
        }
        public static string Seed()
        {
            var prefix=Path.Combine(Root,Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(prefix);
            long ms=Start;
            using var service=new MockBackend(new JournalStore(prefix),()=>ms,0);
            var app=new PlayerJourney(service);
            void Shot(string name,int absent=0)=>Snapshot(prefix,name,ms,absent,service,()=>ms+=absent);
            void Step(int delta){ms+=delta;service.Step(delta*.001f);}
            Do(app.Boot(false));app.Play();app.Accept();Do(app.SignIn(Who));
            Do(app.Profile("Atlas","PE","Horus"));app.SaveLesson(17);Shot("lesson");
            Do(app.CompleteTutorial());Do(app.OpenWallet());Do(app.Grant());
            app.OpenStake();app.PreviewStake(4500001);
            Do(app.Join(false));Shot("waiting",3100);
            Shot("assigned",service.Rules.botFillSeconds*1000);
            Do(app.OpenDraft());Do(app.Choose("Zeus"));
            string first=app.Match.Id;
            var intent=service.PaymentIntent(first).GetAwaiter().GetResult();
            Shot("intent");
            Shot("expired",service.Rules.fundingSeconds*1000);
            Check(service.User.balance==service.Rules.faucet&&service.User.history.Single().refund==0,"expired intent");
            service.Acknowledge(first);
            string id=service.Queue(6000001,true).GetAwaiter().GetResult().matchId;
            Do(service.Pick(id,"Inti"));
            intent=service.PaymentIntent(id).GetAwaiter().GetResult();
            Do(service.PaymentConfirm(id,intent.reference));
            Shot("paid",117);
            for(int i=1;i<=110;i++)
            {
                var axis=new GroundPoint(Mathf.Sin(i*.0753f),Mathf.Cos(i*.0753f));
                service.Input(axis);if(i%4==0)service.Attack(axis);
                if(i%35==0)service.Ability(1,axis,true);
                Step(47);
            }
            Shot("moving",5500);
            service.Input(default);service.Force(Scenario.Disconnect);Shot("disconnected",61000);
            service.Force(Scenario.Normal);
            Step(service.Rules.preparationSeconds*1000-67000);
            Check(service.Current.Phase==Phase.Combat,"combat");
            Shot("fighting",17041);
            Shot("pre-settlement",1000000);
            Check(service.Current.Phase==Phase.Settled,"operator completion");
            Shot("post-settlement",1400);
            service.Acknowledge(id);Shot("receipt");
            Do(service.Queue(1,true));Shot("repeat");
            string other=service.Current.Id;
            intent=service.PaymentIntent(other).GetAwaiter().GetResult();
            Do(service.PaymentConfirm(other,intent.reference));
            service.Force(Scenario.Cancelled);
            Shot("refund");service.Acknowledge(other);
            Do(service.Queue(3000000,true));
            other=service.Current.Id;
            intent=service.PaymentIntent(other).GetAwaiter().GetResult();
            Do(service.PaymentConfirm(other,intent.reference));Step(7000);
            Do(service.Leave(other));Shot("foregone",1300);
            Check(service.Current.Abandoned,"abandon");
            File.WriteAllText(Path.Combine(prefix,"pid"),Process.GetCurrentProcess().Id.ToString());
            File.WriteAllText(Path.Combine(Root,"latest"),Path.GetFileName(prefix));
            return Cases.Length+" isolated checkpoints";
        }

        public static string Verify(bool separate=true)
        {
            string folder=Path.Combine(Root,File.ReadAllText(Path.Combine(Root,"latest")));
            int seed=int.Parse(File.ReadAllText(Path.Combine(folder,"pid")));
            int verify=Process.GetCurrentProcess().Id;
            if(separate)Check(seed!=verify,"use a fresh process");
            var log=new List<string>{
                "Unity "+Application.unityVersion+" | seed PID "+seed+" | restore PID "+verify,
                "Each restored state compared with uninterrupted play at the same clock.",
                "The digest covers the profile, tutorial, pending entry, every event ID and amount, receipts, balance, wins and the active match checksum.",
                "case | landing | balance in test USDC base units | results | activity | replay ms"
            };
            foreach(string name in Cases)
            {
                string source=Path.Combine(folder,name);
                string work=Path.Combine(source,Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(work);File.Copy(Key(source),Key(work));
                long ms=long.Parse(File.ReadAllText(Path.Combine(source,"time")));
                var clock=Stopwatch.StartNew();
                var backend=new MockBackend(new JournalStore(work),()=>ms,0);
                using var app=new PlayerJourney(backend);
                Do(app.Boot(false,Who));
                clock.Stop();
                var user=app.Account;
                Check(user!=null&&app.Flow.Here==Page.Home,name+" boot "+app.Flow.Here+" "+app.Flow.Message);
                string stamp=Stamp(user);
                Check(stamp==File.ReadAllText(Path.Combine(source,"expected")),name+" parity");
                Check(user.activity.Select(e=>e.eventId).Distinct().Count()==user.activity.Count,name+" unique activity");
                Check(user.history.Select(e=>e.id).Distinct().Count()==user.history.Count,name+" unique results");
                long sum=user.activity.Where(e=>e.type is "ticket" or "stake" or "faucet" or "settlement" or "refund").Sum(e=>e.amount);
                Check(user.balance>=0&&user.balance==sum,name+" wallet reconciliation");
                if(user.queued||app.InRoom||!string.IsNullOrEmpty(user.pendingResult))Do(app.ResumeRoom());
                if(name=="lesson")app.Tutorial();
                var expected=name switch{
                    "lesson"=>Page.Tutorial,"waiting"=>Page.Queue,"assigned" or "intent" or "repeat"=>Page.Draft,
                    "expired" or "refund"=>Page.Cancelled,"receipt"=>Page.Home,"foregone"=>Page.Abandoned,
                    "post-settlement" or "pre-settlement"=>Page.Results,_=>Page.Loading};
                Check(app.Flow.Here==expected,name+" expected "+expected+" got "+app.Flow.Here+" "+app.Flow.Message);
                if(name=="foregone")
                    Check(app.ArmorAtExit==3000000&&app.Forfeit==500000,"recovered receipt for abandoned armor");
                if(app.Flow.Here==Page.Results)
                {
                    long before=user.balance;
                    Do(app.Settle());Do(app.Settle());
                    Check(app.Flow.State==PanelState.Ready&&before==user.balance&&user.history.Count==2&&
                        user.activity.Count(e=>e.type=="settlement")<=1&&user.wins==user.history.Count(r=>r.place==1),name+" retry");
                    string paidMatch=app.Selected.id;
                    app.FinishView();app.OpenStake();Do(app.Join(true));
                    Check(app.Flow.Here==Page.Queue&&app.Match.Id!=paidMatch,name+" requeue");
                }
                log.Add($"{name} | {expected} | {user.balance} | {user.history.Count} | {user.activity.Count} | {clock.ElapsedMilliseconds}");
            }
            log.Add("PASS");
            File.WriteAllLines(separate?"../../art/evidence/ui/relaunch.txt":Path.Combine(folder,"trial.txt"),log);
            return log.Count+" log rows. "+log.Last();
        }
    }
}

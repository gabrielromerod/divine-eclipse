using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

namespace DivineEclipse.Experience.Tests
{
    public sealed class DurabilityTests
    {
        sealed class Interruptible:IJournalStore
        {
            public readonly Dictionary<string,string> files=new Dictionary<string,string>();
            public bool block,after;
            public Account Read(string name)
            {
                if(!files.TryGetValue(name,out var json))return new Account{wallet=name};
                var value=JsonUtility.FromJson<Account>(json);
                if(string.IsNullOrEmpty(value.run?.id))value.run=null;
                return value;
            }
            public void Save(Account user)
            {
                if(block&&!after)throw new IOException("storage interrupted before commit");
                files[user.wallet]=JsonUtility.ToJson(user);
                if(block)throw new IOException("storage interrupted after commit");
            }
        }
        static void Wait(Task task)=>task.GetAwaiter().GetResult();
        const string Id="sable";
        Interruptible disk;
        long ms;
        MockBackend offline;
        PlayerJourney app;
        [SetUp] public void Initialize()
        {
            disk=new Interruptible();ms=1797470000997;
            Open();Wait(app.Boot(false));
        }
        void Open()
        {
            offline=new MockBackend(disk,()=>ms,0);
            app=new PlayerJourney(offline);
        }
        [TearDown]public void Dispose()=>app?.Dispose();
        void Authenticate()
        {
            app.Play();app.Accept();Wait(app.SignIn(Id));
            Wait(app.Profile("Sable","PE","Ra"));
        }
        [Test] public void FreshProfileCanQueueWithoutCompletingTraining()
        {
            Authenticate();
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Home));
            Wait(app.OpenWallet());Wait(app.Grant());
            app.OpenStake();Wait(app.Join(true));
            Assert.That(app.Found);
            Assert.False(app.Account.tutorial);
        }
        void Start()
        {
            Authenticate();Wait(app.CompleteTutorial());
            Wait(app.OpenWallet());Wait(app.Grant());app.OpenStake();app.PreviewStake(1600001);
            Wait(app.Join(true));Wait(app.OpenDraft());Wait(app.Choose("Ra"));Wait(app.Pay());
            app.EnterArena();app.ShowArena();
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Match));
            ms+=2517;app.Tick(2.517f);app.Checkpoint();
        }
        [TestCase(false)][TestCase(true)]
        public void CrashOnPayoutCanOnlyPayOnce(bool afterCommit)
        {
            Start();
            string match=app.Match.Id;
            const long initial=20000000;
            disk.after=afterCommit;disk.block=true;
            ms+=1100000;
            Assert.Throws<IOException>(()=>app.Tick(1));
            // Drop this exact in-memory instance without running OnApplicationQuit.
            disk.block=false;
            Open();Wait(app.Boot(false,Id));Wait(app.ResumeRoom());
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Results),app.Flow.Message);
            var result=app.Selected;
            Assert.That(result.id,Is.EqualTo(match));
            Wait(app.Settle());Wait(app.Settle());app.FinishView();
            Assert.That(app.Account.balance,Is.EqualTo(initial+result.Net));
            Assert.That(app.Account.history.Count,Is.EqualTo(1));
            Assert.That(app.Account.activity.Count(x=>x.type=="settlement"),Is.EqualTo(result.payout>0?1:0));
            Assert.That(app.Account.wins,Is.EqualTo(result.place==1?1:0));
            app.OpenStake();Wait(app.Join(true));
            Assert.That(app.Found&&app.Match.Id!=match);
        }

        [Test] public void RetryConfigurationKeepsFirstLaunchAndOptionalLesson()
        {
            app.Force(Scenario.Unreachable);
            Wait(app.Boot(true));
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Offline));
            app.Force(Scenario.Normal);Wait(app.RetryBoot());
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Intro));
            app.IntroDone();Authenticate();app.SaveLesson(13);
            app.Interrupt("UNKNOWN");Wait(app.RetryBoot());
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Home));
            Assert.That(app.Account.lesson,Is.EqualTo(13));
            app.Go(Page.Stake);
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Stake));
            app.Dispose();Open();
            app.Force(Scenario.Unreachable);Wait(app.Boot(false,Id));
            app.Force(Scenario.Normal);Wait(app.RetryBoot());
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Home));
            app.Tutorial();
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Tutorial));Assert.That(app.Account.lesson,Is.EqualTo(13));
        }

        [Test] public void FailedFrameAndAdapterChangesNeverRepeatOrAbandonPayment()
        {
            Start();string room=app.Match.Id;
            using var other=new MockBackend(disk,()=>ms,0);
            Assert.Throws<InvalidOperationException>(()=>app.Switch(other));
            Assert.That(app.InRoom);
            app.Interrupt("UNKNOWN");
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Error));ms+=17000;
            Wait(app.RetryBoot());app.Tick(.1f);
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Home));Wait(app.ResumeRoom());
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Loading));
            Assert.That(app.Match.Id,Is.EqualTo(room));
            Assert.That(app.Account.balance,Is.EqualTo(16399999));
            Assert.That(app.Match.Abandoned,Is.False);
            Assert.That(app.Account.activity.Count(e=>e.type=="ticket"),Is.EqualTo(1));
        }

        [Test] public void JournalRejectsCorruptionAndNeverReplacesAnUnreadableIdentity()
        {
            string root=Path.Combine(Path.GetTempPath(),"journey-recovery-"+Guid.NewGuid().ToString("N"));
            try
            {
                var target=new JournalStore(root);
                var player=new Account{wallet=Id,name="First",balance=720001};
                target.Save(player);player.name="Latest";target.Save(player);
                string file=Directory.GetFiles(root,"*.json").Single();
                string latest=File.ReadAllText(file);
                File.WriteAllText(file,latest.Substring(0,latest.Length/2));
                Assert.That(target.Read(Id).name,Is.EqualTo("First"));
                File.WriteAllText(file+".bak","partial");
                Assert.That(Assert.Throws<InvalidDataException>(()=>target.Read(Id)).Message,Is.EqualTo("SAVE_DAMAGED"));
                Assert.That(File.ReadAllText(file+".bak"),Is.EqualTo("partial"));
                Assert.That(target.Read("other").balance,Is.Zero);
            }
            finally{if(Directory.Exists(root))Directory.Delete(root,true);}
        }
    }
}

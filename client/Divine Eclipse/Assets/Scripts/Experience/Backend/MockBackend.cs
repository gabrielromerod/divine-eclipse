using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Divine.Core;
using Divine.Combat;
using DivineEclipse.Net;
using UnityEngine;

namespace DivineEclipse.Experience
{
    public sealed partial class MockBackend : IGameBackend
    {
        public Task ConnectWallet()=>Task.FromException(new InvalidOperationException("WRONG_STATE"));
        public bool Guided {get;private set;}
        public RuleSet Rules {get;}
        public Account User {get;private set;}
        public Adapter Mode=>Adapter.Mock;
        public MatchModel Current {get;private set;}=new MatchModel();
        public event Action Changed;
        public event Action<string> Error;
        public Scenario Scenario {get; private set;}
        // A chapter jump advances the same clock used by deadlines,
        // contract expiry and the displayed phase timer.
        public long Now=>clock()/1000+(Stage?.StartTick??0)/MatchCombat.StepsPerSecond;
        readonly Func<long> clock;
        readonly IJournalStore store;
        readonly int delay;
        readonly ArenaData data;
        readonly Dictionary<string,Queue<long>> attempts=new Dictionary<string,Queue<long>>();
        string nonce,wallet;
        long challengeTime;
        int generation;
        bool disposed;
        MatchRun run;

        public MockBackend(IJournalStore store, Func<long> milliseconds=null,int latency=325,RuleSet rules=null,ArenaData simulation=null)
        {
            this.store=store;delay=latency;
            clock=milliseconds??(()=>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
            Rules=rules??RuleSet.Read();
            data=simulation??JsonUtility.FromJson<ArenaData>(Resources.Load<TextAsset>("Journey/Simulation").text);
            if(Rules.ticket!=Divine.Core.Usdc.Ticket||Rules.maxEntryStake!=Divine.Core.Usdc.MaxEntryStake||
                Rules.preparationSeconds!=MatchTiming.PreparationSeconds||Rules.altarSeconds!=WorldRules.AltarEverySeconds||
                Rules.fundingSeconds!=MatchTiming.FundingSeconds||Rules.preparationSeconds!=data.Climate.preparation)
                throw new InvalidOperationException("RULES_MISMATCH");
        }
        static void Require(bool ok,string code){if(!ok)throw new InvalidOperationException(code);}
        async Task Wait(int weight=1)
        {
            int token=generation;
            if(delay>0)
            {
                double until=Time.realtimeSinceStartupAsDouble+delay*weight/1000d;
                while(Time.realtimeSinceStartupAsDouble<until) await Awaitable.NextFrameAsync();
            }
            if(disposed||generation!=token)throw new OperationCanceledException();
            Require(Scenario!=Scenario.Unreachable,"NO_CONNECTION");
        }
        public async Task<RuleSet> Config()
        {
            await Wait();
            Require(Scenario!=Scenario.UpdateRequired,"UPDATE_REQUIRED");
            Require(Scenario!=Scenario.Maintenance,"MAINTENANCE");
            return Rules;
        }
        public async Task<ChallengeReply> Challenge(string name)
        {
            await Wait();
            Require(!string.IsNullOrWhiteSpace(name)&&name.Length>=3&&name.Length<=64&&!BotRoster.IsBot(name),"BAD_REQUEST");
            if(!attempts.TryGetValue(name,out var times))attempts[name]=times=new Queue<long>();
            while(times.Count>0&&Now-times.Peek()>=60)times.Dequeue();
            Require(times.Count<10,"RATE_LIMITED");times.Enqueue(Now);
            wallet=name;challengeTime=Now;nonce=Guid.NewGuid().ToString("N");
            return new ChallengeReply{challenge=nonce,expiresAt=Now+300};
        }
        public async Task Verify(string name,string challenge,string signature)
        {
            await Wait();
            string expected=nonce;nonce=null;
            Require(Scenario!=Scenario.ExpiredChallenge&&Now-challengeTime<=300,"CHALLENGE_EXPIRED");
            Require(Scenario!=Scenario.BadSignature&&wallet==name&&expected!=null&&challenge==expected&&
                signature=="dev:"+name+":"+challenge,"BAD_SIGNATURE");
            var profile=store.Read(name);
            int checkpoint=generation;
            var clockBudget=System.Diagnostics.Stopwatch.StartNew();
            async Task Pause()
            {
                if(clockBudget.Elapsed.TotalMilliseconds<4)return;
                await Awaitable.NextFrameAsync();
                if(disposed||generation!=checkpoint)throw new OperationCanceledException();
                clockBudget.Restart();
            }
            MatchRun recovered=profile.run==null?null:await MatchRun.Recover(data,name,profile.run,Rules,
                ()=>TargetTick(profile.run),delay==0?null:Pause);
            if(disposed||generation!=checkpoint)throw new OperationCanceledException();
            User=profile;run=recovered;Current=new MatchModel();ResetClocks();
            if(run!=null)
            {
                ActivityIndex=0;
                Restore();
            }
            else if(User.queued) TryFill();
            Changed?.Invoke();
        }
        public async Task<Account> Me(){await Wait();Require(User!=null,"UNAUTHORIZED");TryFill();return User;}
        public async Task SaveProfile(string nickname,string country,string avatar)
        {
            await Wait();
            Require(nickname!=null&&nickname.Trim().Length>=2&&nickname.Trim().Length<=20,"BAD_NICKNAME");
            Require(Rules.countries.Contains(country),"BAD_COUNTRY");
            User.name=nickname.Trim();User.country=country;User.avatar=avatar;
            Save();
        }
        public async Task CompleteTutorial(){await Wait();User.tutorial=true;User.lesson=0;Save();}
        public void Acknowledge(string id){if(User?.pendingResult==id){User.pendingResult=null;Checkpoint();}}
        public void SaveLesson(int step){if(!User.tutorial){User.lesson=step;Checkpoint();}}
        public async Task<FaucetReply> Faucet()
        {
            await Wait();Require(Scenario!=Scenario.FaucetFailure,"FAUCET_FAILED");
            Require(User.balance<Rules.faucet,"FAUCET_NOT_NEEDED");
            if(run!=null)
            {
                run.Bank.Grant(User.wallet,Rules.faucet,"player faucet");
                run.Journal.before+=Rules.faucet;
            }
            User.balance+=Rules.faucet;
            User.Record(new Activity{eventId="faucet:"+Guid.NewGuid().ToString("N"),type="faucet",amount=Rules.faucet,
                actor=User.wallet,time=Now,rules_version=Rules.rulesVersion});
            Save();return new FaucetReply{balance=User.balance};
        }
        public async Task<QuoteReply> Quote(long amount)
        {
            await Wait();Require(amount>=0&&amount<=Rules.maxEntryStake,"STAKE_OUT_OF_RANGE");
            return new QuoteReply{stake=amount,durability=ArmorCurve.Durability(amount),pieceValues=ArmorCurve.PieceValues(amount)};
        }
        public async Task<ShopRow[]> Shop(){await Wait();return Rules.shop;}
        public void Checkpoint()
        {
            if(User==null)return;
            if(run!=null)run.Journal.digest=run.Digest();
            store.Save(User);
        }
        void Save(){Checkpoint();Changed?.Invoke();}
        public void SignOut()
        {
            Checkpoint();generation++;User=null;run=null;nonce=null;wallet=null;Current=new MatchModel();ResetClocks();
        }
        public void Dispose(){if(!disposed){SignOut();disposed=true;}}
    }
}

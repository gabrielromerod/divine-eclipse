using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Divine.Combat;
using Divine.Core;
using DivineEclipse.Arena;

namespace DivineEclipse.Experience
{
    // Server rules, a deterministic command journal and a new custody/ledger pair
    // on every restore. No side effects cross the replay boundary.
    public sealed partial class MatchRun
    {
        public readonly MatchEntry Entry;
        public readonly TestBank Bank;
        public readonly TestLedger Ledger;
        public readonly LedgerView Statement;
        public readonly RunJournal Journal;
        public readonly string Wallet;
        readonly MatchDirector director;
        readonly ArenaData data;
        public MatchCombat Fight {get;private set;}
        public int ExitPlace {get;private set;}
        public Divine.Core.Match Game=>Entry.Match;
        public bool Finished=>Game.State==MatchState.Settled||Game.State==MatchState.Cancelled;
        MatchRun(ArenaData data,string wallet,RunJournal journal,RuleSet rules)
        {
            if(journal.revision!=data.revision)throw new InvalidOperationException("SAVE_VERSION");
            this.data=data;Journal=journal;Wallet=wallet;
            Bank=new TestBank(wallet,journal.before,journal.created);
            Ledger=new TestLedger(Bank);
            director=new MatchDirector(Bank,Bank,_=>Ledger,Bank,Bank,0,journal.seed-1);
            Entry=director.Enqueue(wallet,journal.stake,true);
            if(Entry.Id!=journal.id) throw new InvalidOperationException("SAVE_DAMAGED");
            Statement=new LedgerView(wallet,Entry.Id,rules.rulesVersion);
            if(!string.IsNullOrEmpty(journal.pick)) Entry.Picks.Pick(wallet,journal.pick);
            if(journal.pieces?.Length>0) Game.SetLoadout(wallet,journal.pieces);
        }
        public static MatchRun Start(ArenaData data,string wallet,RunJournal journal,RuleSet rules)
        {
            if(journal.paid||journal.tick!=0)throw new InvalidOperationException("WRONG_STATE");
            return new MatchRun(data,wallet,journal,rules);
        }

        // Keep replay private until both the checksum and the elapsed time have
        // been resolved. A closed sign-in cannot publish a half-restored match.
        public static async Task<MatchRun> Recover(ArenaData data,string wallet,RunJournal journal,
            RuleSet rules,Func<int> currentTick,Func<Task> pause)
        {
            var match=new MatchRun(data,wallet,journal,rules);
            await match.Replay(currentTick,pause);
            return match;
        }
        async Task Replay(Func<int> currentTick,Func<Task> pause)
        {
            var journal=Journal;
            if(journal.paid)
            {
                int target=journal.tick;
                Pay(journal.paidAt);
                int next=0;
                while(!Finished)
                {
                    while(next<journal.inputs.Count&&journal.inputs[next].tick==journal.tick)
                        Apply(journal.inputs[next++]);
                    if(journal.tick>=target)break;
                    OneStep();
                    if(pause!=null&&(journal.tick&15)==0)await pause();
                }
                if(next!=journal.inputs.Count||target!=journal.tick)throw new InvalidOperationException("SAVE_DAMAGED");
            }
            ReadLedger();
            if(!string.IsNullOrEmpty(journal.digest)&&journal.digest!=Digest())
                throw new InvalidOperationException("REPLAY_DIVERGED");

            // Simulate the time the client was away without creating commands.
            // Use modest slices even on a slow phone or the WebGL main thread.
            if(!journal.paid)return;
            int owed=currentTick();
            while(!Finished&&journal.tick<owed)
            {
                OneStep();
                if(pause!=null&&(journal.tick&15)==0)
                {
                    await pause();
                    owed=currentTick();
                }
            }
            ReadLedger();
        }
        public void ReadLedger()
        {
            for(int i=Statement.Seq;i<Ledger.Events.Count;i++)
            {
                var e=Ledger.Events[i];
                Statement.Apply(i+1,e.EventId,e.Type,e.Entries,Ledger.seconds[i],
                    (int)Math.Max(0,Ledger.seconds[i]-Journal.paidAt)*MatchCombat.StepsPerSecond);
            }
        }
        public void Pick(string hero)
        {
            if(Game.State!=MatchState.Funding)throw new InvalidOperationException("WRONG_STATE");
            Entry.Picks.Pick(Wallet,hero);
            Journal.pick=hero;
        }
        public void Pay(long now)
        {
            if(Fight!=null)return;
            Bank.NowSeconds=now;
            if(Game.State!=MatchState.Funding||now>=Game.PhaseEndsAt)throw new InvalidOperationException("PAYMENT_EXPIRED");
            var status=Game.Pay(Wallet);
            if(status!=CollectStatus.Collected&&status!=CollectStatus.AlreadyCollected)throw new InvalidOperationException("BALANCE_SHORT");
            Journal.paid=true;Journal.paidAt=now;Journal.tick=0;
            Fight=new MatchCombat(data,Game,Game.Roster,Game.Roster.Select(w=>Entry.Draws[w].Champion).ToList(),
                Game.Roster.Where(BotRoster.IsBot).ToArray());
            ReadLedger();
        }
        void OneStep()
        {
            Journal.tick++;
            Bank.NowSeconds=Journal.paidAt+Journal.tick/MatchCombat.StepsPerSecond;
            if(Journal.tick%MatchCombat.StepsPerSecond==0) Game.Tick();
            Fight.AdvanceTick();
            if(ExitPlace==0&&!Journal.abandoned&&!Fight.Game.Player.Alive)
                ExitPlace=Game.Alive.Count+1;
            // The real host needs an operator for multiple survivors. Settle after
            // MatchCombat's ordering, using the same idempotent completion service.
            if(Game.State==MatchState.Ending)
            {
                director.Complete(Entry);
            }
        }
        public void AdvanceTo(long now,int target)
        {
            if(Finished)return;
            if(!Journal.paid)
            {
                Bank.NowSeconds=now;Game.Tick();
                if(Finished)Journal.reason="PAYMENT_EXPIRED";
            }
            else while(!Finished&&Journal.tick<target) OneStep();
            ReadLedger();
        }
        public void Post(Order order)
        {
            if(Finished||Fight==null||Journal.abandoned)throw new InvalidOperationException("WRONG_STATE");
            order.tick=Journal.tick;
            Apply(order);
            Journal.inputs.Add(order);
            ReadLedger();
        }
        void Apply(Order order)
        {
            switch(order.kind)
            {
                case "Input":Fight.Steer(Wallet,order.point); break;
                case "Attack":Fight.Order(Wallet,0,order.point,true); break;
                case "Ability":Fight.Order(Wallet,order.slot,order.point,order.flag); break;
                case "ContractAccept":Game.Objectives.Accept(order.id,Wallet); break;
                case "CoopPropose":
                    Game.Objectives.ProposeSplit(order.id,Wallet,order.keys.Select((s,i)=>(s,i))
                        .ToDictionary(p=>p.s,p=>order.shares[p.i]));break;
                case "CoopRespond":Game.Objectives.RespondSplit(order.id,Wallet,order.flag);break;
                case "ForgeStart":
                    if(!Fight.World.Map.NearShop(Fight.Game.Player.position))throw new InvalidOperationException("NOT_AT_SHOP");
                    Game.BuyArmor(order.id,Wallet,order.amount);break;
                case "Leave":
                    if(!Game.Alive.Contains(Wallet))throw new InvalidOperationException("WRONG_STATE");
                    Game.Abandon(Wallet);Fight.Remove(Wallet);Journal.abandoned=true;break;
                case "Cancel":Game.Cancel(); break;
                default:throw new InvalidOperationException("BAD_REQUEST");
            }
        }
        public string Digest()
        {
            string units=Fight==null?"":string.Join("|",Fight.Game.Units.Select(u=>
                $"{BitConverter.SingleToInt32Bits(u.hp)},{BitConverter.SingleToInt32Bits(u.position.x)},{BitConverter.SingleToInt32Bits(u.position.z)}"));
            return JournalStore.Hash($"{Game.State}/{Journal.tick}/{Bank.WalletBalance(Wallet)}/{units}/"+
                string.Join("|",Ledger.Events.Select(e=>e.EventId))+"/"+
                string.Join("|",Ledger.Snapshot().OrderBy(p=>p.Key,StringComparer.Ordinal).Select(p=>p.Key+"="+p.Value)));
        }
    }
}

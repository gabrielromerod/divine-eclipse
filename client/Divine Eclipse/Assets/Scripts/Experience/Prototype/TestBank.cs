using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Core;

namespace DivineEclipse.Experience
{
    // One in-memory custody sandbox per match replay. Never shares state with the live adapter.
    public sealed class TestBank : ICustodyPort, IFaucet, IProfileStore, IClock
    {
        readonly Dictionary<string,long> balances = new Dictionary<string,long>();
        readonly HashSet<string> collected = new HashSet<string>(), paid = new HashSet<string>();
        readonly Dictionary<string,int> wins = new Dictionary<string,int>(), scores = new Dictionary<string,int>();
        readonly Dictionary<string,(string,string)> profiles = new Dictionary<string,(string,string)>();
        public long NowSeconds { get; set; }
        public TestBank(string player, long before, long now)
        {
            if (before < 0) throw new ArgumentOutOfRangeException(nameof(before));
            balances.Add(player,before);
            NowSeconds = now;
        }
        public long WalletBalance(string player) => balances.TryGetValue(player,out long b) ? b : 0;
        public long Grant(string wallet,long amount,string note)
        {
            if(amount<0) throw new ArgumentOutOfRangeException(nameof(amount));
            return balances[wallet] = checked(WalletBalance(wallet)+amount);
        }
        public CollectStatus Collect(string matchId,string player,long amount)
        {
            string key=matchId+"/"+player;
            if(collected.Contains(key)) return CollectStatus.AlreadyCollected;
            if(!balances.ContainsKey(player)) return CollectStatus.UnknownWallet;
            if(amount<0||balances[player]<amount) return CollectStatus.InsufficientFunds;
            balances[player]-=amount;
            collected.Add(key);
            return CollectStatus.Collected;
        }
        public void Pay(string matchId,string player,long amount)
        {
            string key=matchId+"/"+player;
            if(paid.Contains(key)) return;
            Grant(player,amount,matchId);
            paid.Add(key);
        }
        public void RecordWin(string w,string p)
        {
            wins[w]=Wins(w)+1;
            scores[p]=scores.TryGetValue(p,out int v)?v+1:1;
        }
        public int Wins(string w)=>wins.TryGetValue(w,out int v)?v:0;
        public (string Name,string Country) Info(string w)=>profiles.TryGetValue(w,out var v)?v:("","");
        public void SetInfo(string w,string name,string country)=>profiles[w]=(name,country);
        public IReadOnlyDictionary<string,int> PantheonWins()=>scores;
    }

    public sealed class TestLedger : ILedgerPort
    {
        readonly List<LedgerEvent> events = new List<LedgerEvent>();
        readonly HashSet<string> seen = new HashSet<string>();
        Dictionary<string,long> funds = new Dictionary<string,long>();
        public readonly List<long> seconds = new List<long>();
        readonly IClock clock;
        public TestLedger(IClock clock)=>this.clock=clock;
        public IReadOnlyList<LedgerEvent> Events=>events;
        public long Balance(string a)=>funds.TryGetValue(a,out var b)?b:0;
        public IReadOnlyDictionary<string,long> Snapshot()=>new Dictionary<string,long>(funds);
        public ApplyResult Apply(LedgerEvent item)
        {
            if(seen.Contains(item.EventId)) return new ApplyResult(ApplyStatus.Duplicate);
            var next=new Dictionary<string,long>(funds);
            checked
            {
                foreach(var row in item.Entries)
                {
                    if(row.Amount<0||string.IsNullOrEmpty(row.From)||string.IsNullOrEmpty(row.To))
                        return new ApplyResult(ApplyStatus.Rejected,"BAD_ENTRY");
                    if(row.From!=Accounts.External)
                    {
                        long v=next.TryGetValue(row.From,out var b)?b:0;
                        if(v<row.Amount) return new ApplyResult(ApplyStatus.Rejected,"BALANCE_SHORT");
                        next[row.From]=v-row.Amount;
                    }
                    if(row.To!=Accounts.External)
                        next[row.To]=(next.TryGetValue(row.To,out var a)?a:0)+row.Amount;
                }
            }
            funds=next;
            seen.Add(item.EventId);
            events.Add(item);
            seconds.Add(clock.NowSeconds);
            return new ApplyResult(ApplyStatus.Applied);
        }
        public bool Closed=>funds.Values.All(v=>v==0);
    }
}

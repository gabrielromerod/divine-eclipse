using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DivineEclipse.Net;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace DivineEclipse.Experience
{
    // HTTP and socket ownership ends at this boundary. Late completions from a
    // retired generation cannot install a token or mutate a different account.
    public sealed partial class LiveBackend : IGameBackend
    {
        public Adapter Mode=>Adapter.Live;
        public RuleSet Rules {get;private set;}
        public Account User {get;private set;}
        public MatchModel Current {get;private set;}=new MatchModel();
        public event Action Changed;
        public event Action<string> Error;
        long clockOffset;
        public long Now=>DateTimeOffset.UtcNow.ToUnixTimeSeconds()+clockOffset;
        int generation;
        bool disposed;
        readonly string address;
        string LocalKey=>JournalStore.Hash(address+"/"+(Rules.devnetWallet?"solana/":"")+User.wallet);
        public LiveBackend(string host)
        {
            address=ServerAddress.Normalize(host);
            if(!Uri.TryCreate(address,UriKind.Absolute,out var u)||(u.Scheme!="https"&&u.Scheme!="http")||
                (u.Scheme!="https"&&!u.IsLoopback)||u.AbsolutePath!="/"||!string.IsNullOrEmpty(u.UserInfo)||!string.IsNullOrEmpty(u.Query)||!string.IsNullOrEmpty(u.Fragment))
                throw new ArgumentException("BAD_ADDRESS");
            Session.Logout();
            ServerAddress.Http=address;
        }
        async Task<T> Gate<T>(Awaitable<T> pending)
        {
            int handle=generation;
            T value=await pending;
            if(disposed||handle!=generation||address!=ServerAddress.Http)throw new OperationCanceledException();
            return value;
        }
        public async Task<RuleSet> Config()
        {
            var c=await Gate(Calls.Config());
            if(c?.curve==null||c.roomSize<1||c.ticket<0||c.preparationSeconds<=0)throw new InvalidOperationException("RULES_MISMATCH");
            var r=RuleSet.Read();
            // /config currently publishes timing, price, armor and curve. Keep
            // informational entries for absent catalog fields in one local file.
            if(c.modes==null||!c.modes.Contains("simulated")||c.roomSize!=4||
               !new[]{"local","magicblock"}.Contains(c.ledger)||c.altarSeconds!=15||c.altarTick!=50000||
               c.difficulties==null||!c.difficulties.SequenceEqual(new[]{"easy","normal","hard"})||
               c.armorTiers==null||!c.armorTiers.SequenceEqual(new long[]{0,1000000,3000000,5000000}))
                throw new InvalidOperationException("RULES_MISMATCH");
            r.anchors=c.ledger=="magicblock";
            r.devnetAvailable=c.modes.Contains("solana")&&Chain.TicketPayment.Trusted(c)&&Chain.SolanaWallet.Available;
            r.devnetWallet=Rules?.devnetWallet==true;
            if(r.devnetWallet&&!r.devnetAvailable)throw new InvalidOperationException("RULES_MISMATCH");
            r.difficulty=Rules?.difficulty??"normal";r.armorTiers=c.armorTiers;
            r.negotiationSeconds=c.negotiationSeconds;r.reconnectSeconds=c.reconnectSeconds;
            r.altarSeconds=c.altarSeconds;r.tickCap=c.tickCap;r.botFillSeconds=c.botFillSeconds;
            config=c;
            r.rulesVersion=c.rulesVersion;r.roomSize=c.roomSize;r.ticket=c.ticket;
            r.maxEntryStake=c.maxEntryStake;r.maxArmor=c.maxArmor;r.fundingSeconds=c.fundingSeconds;
            r.preparationSeconds=c.preparationSeconds;r.combatEndSeconds=c.combatEndSeconds;
            r.suddenDeathSeconds=c.suddenDeathSeconds;r.baseDurability=c.curve.baseDurability;
            r.maxGain=c.curve.maxGain;r.midpoint=c.curve.midpoint;
            r.countries=(await Gate(Calls.Countries())).Select(c=>c.code).ToArray();
            r.shop=await Gate(Calls.Shop());
            if(!string.IsNullOrEmpty(c.walletMode))r.plates=(await Gate(Calls.Plates())).rows;
            return Rules=r;
        }
        public Task<ChallengeReply> Challenge(string wallet)=>Gate(Api.Post<ChallengeReply>("/auth/challenge",
            new JObject{["wallet"]=wallet,["mode"]=PaymentMode}.ToString()));
        public async Task Verify(string wallet,string challenge,string signature)
        {
            var body=new JObject{["wallet"]=wallet,["challenge"]=challenge,["signature"]=signature,["mode"]=PaymentMode};
            var reply=await Gate(Api.Post<TokenReply>("/auth/verify",body.ToString()));
            if(string.IsNullOrEmpty(reply?.token))throw new ApiException("BAD_SIGNATURE",null);
            User=new Account{wallet=wallet};
            Session.Accept(wallet,reply.token,Rules.devnetWallet);
            User.tutorial=PlayerPrefs.GetInt(LocalKey+".tutorial")==1;
            User.lesson=PlayerPrefs.GetInt(LocalKey+".lesson");
            User.avatar=PlayerPrefs.GetString(LocalKey+".avatar");
        }
        public async Task<Account> Me()
        {
            var row=await Gate(Calls.Me());
            if(row.wallet!=User.wallet||row.mode!=PaymentMode)throw new ApiException("UNAUTHORIZED",null);
            User.name=row.name;User.country=row.country;User.balance=row.balance;User.wins=row.wins;
            if(Rules.devnetWallet)
            {
                RequireAccount();
                var money=await Gate(Chain.ChainBalances.ReadWallet(User.wallet,config.mint));
                RequireAccount();
                User.balance=money.balance;
                User.testSol=money.lamports/1000000000d;
            }
            User.queued=row.queued;User.openMatchId=row.openMatchId;
            if(!row.queued)User.queuedAt=0;else if(User.queuedAt==0)User.queuedAt=Now;
            foreach(var item in row.history??Array.Empty<HistoryRow>())
                if(!User.history.Any(h=>h.id==item.id))
                    User.history.Insert(0,new Receipt{id=item.id,state=item.state,place=item.place,payout=item.payout,mode=item.mode,complete=item.mode=="simulated"});
            return User;
        }
        public async Task SaveProfile(string name,string country,string avatar)
        {
            var p=await Gate(Calls.SaveProfile(name,country));
            User.name=p.name;User.country=p.country;User.avatar=avatar;
            Checkpoint();Changed?.Invoke();
        }
        public Task CompleteTutorial()
        {
            User.lesson=0;User.tutorial=true;Checkpoint();
            return Task.CompletedTask;
        }
        public void SaveLesson(int step){if(!User.tutorial){User.lesson=step;Checkpoint();}}
        public void Acknowledge(string id){if(User?.pendingResult==id)User.pendingResult=null;}
        public void Checkpoint()
        {
            if(User==null)return;
            // The current server has no fields for these preferences. Never
            // persist a signing challenge, access token or live payment intent.
            PlayerPrefs.SetString(LocalKey+".avatar",User.avatar??"");
            PlayerPrefs.SetInt(LocalKey+".tutorial",User.tutorial?1:0);
            PlayerPrefs.SetInt(LocalKey+".lesson",User.lesson);
            PlayerPrefs.Save();
        }
        public async Task<FaucetReply> Faucet()
        {
            if(Rules.devnetWallet)throw new InvalidOperationException("USE_DEVNET_FAUCET");
            var r=await Gate(Calls.Faucet());
            User.Record(new Activity{type="faucet",eventId="local:"+Guid.NewGuid().ToString("N"),
                actor=User.wallet,amount=r.balance-User.balance,time=Now});
            User.balance=r.balance;Changed?.Invoke();return r;
        }
        public Task<ArmorReply> Armor(string id)=>Gate(Calls.Armor(id));
        public Task<ArmorReply> SetLoadout(string id,long[] pieces)=>Gate(Calls.SetLoadout(id,pieces));
        public Task<QuoteReply> Quote(long amount)=>Gate(Calls.Quote(amount));
        public Task<ShopRow[]> Shop()=>Gate(Calls.Shop());
        public async Task<PantheonRow[]> Rankings()
        {
            var rows=await Gate(Calls.Rankings());
            if(Rules.plates!=null)
            {
                User.leaders=await Gate(Calls.Leaders());
                User.countries=await Gate(Calls.CountryTops());
            }
            return rows;
        }
        public async Task<IntentReply> PaymentIntent(string id)
        {
            var reply=await Gate(Calls.PaymentIntent(id));
            if(Rules.devnetWallet)ValidateDevnet(reply);
            else if(reply.chain!=null)throw new InvalidOperationException("PAYMENT_MISMATCH");
            intent=reply;intentId=id;return reply;
        }
        public async Task<PayReply> PaymentConfirm(string id,string reference)
        {
            if(intentId!=id||intent==null||reference!=intent.reference)throw new InvalidOperationException("PAYMENT_MISMATCH");
            var r=Rules.devnetWallet?await ConfirmDevnet(id,intent):await Gate(Calls.PaymentConfirm(id,reference));
            intent=null;
            await Match(id);await Me();return r;
        }
        public async Task<QueueReply> Queue(long stake,bool fillBots,long[] pieces=null)
        {
            if(User==null||!User.tutorial)throw new InvalidOperationException("TUTORIAL_REQUIRED");
            var r=await Gate(Calls.Queue(stake,fillBots,PaymentMode,Rules.difficulty,pieces));
            User.queued=r.status=="queued";User.queuedAt=Now;User.queueStake=stake;
            User.openMatchId=r.matchId;
            StartRoom(r.matchId);
            return r;
        }
        public async Task LeaveQueue()
        {
            await Gate(Calls.LeaveQueue());User.queued=false;User.queuedAt=0;
        }
        public async Task Leave(string id)
        {
            var r=await Match(id);
            if(Current.Terminal||Current.Eliminated||Current.Abandoned)return;
            if(Current.Phase!=Phase.Funding&&!Current.Playing)throw new InvalidOperationException("WRONG_STATE");
            await Gate(Calls.Leave(id));
            if(r.state!="Funding")
            {
                Current.Abandoned=true;
                await Ledger(id,Current.Sequence);
            }
            await Match(id);
        }
        public async Task<MatchReply> Match(string id)
        {
            var r=await Gate(Calls.Match(Uri.EscapeDataString(id)));
            if(Current.Id!=id)StartRoom(id);
            ApplyRoom(r);return r;
        }
        public async Task<ChampionsReply> Champions(string id)
        {
            var draft=await Gate(Calls.Champions(id));
            if(Current.Id==id)Current.Draft=draft;
            return draft;
        }
        public async Task<ChampionsReply> Pick(string id,string champion)
        {
            if(Current.Draft?.champions?.Any(c=>c.champion==champion)!=true)throw new InvalidOperationException("BAD_REQUEST");
            return Current.Draft=await Gate(Calls.Pick(id,champion));
        }
        public void SignOut()
        {
            generation++;Detach();Session.Logout();intent=null;intentId=null;WalletStage=null;clockOffset=0;
            if(Rules!=null)Rules.devnetWallet=false;
            User=null;statements.Clear();Current=new MatchModel();
        }
        public void Dispose(){if(!disposed){SignOut();disposed=true;}}
    }
}

using System;
using System.Linq;
using System.Threading.Tasks;
using DivineEclipse.Net;

namespace DivineEclipse.Experience
{
    // The server quotes the whole stake once. Combat uses a new calculation
    // on each nonempty piece, so never divide the displayed total by three.
    public static class ArmorPreview
    {
        public static long Durability(RuleSet rules,long value)
        {
            if(value<0||value>rules.maxArmor||rules.midpoint<=0)throw new ArgumentOutOfRangeException(nameof(value));
            return checked(rules.baseDurability+rules.maxGain*value/(value+rules.midpoint));
        }
        public static QuoteReply Preview(RuleSet r,long n)
        {
            if(n<0||n>r.maxEntryStake)throw new InvalidOperationException("STAKE_OUT_OF_RANGE");
            return new QuoteReply{stake=n,durability=Durability(r,n),pieceValues=new[]{n/3,n/3+n%3,n/3}};
        }
        public static bool Matches(QuoteReply a,QuoteReply b)=>a!=null&&a.stake==b.stake&&a.durability==b.durability&&
            a.pieceValues!=null&&a.pieceValues.SequenceEqual(b.pieceValues);
    }

    public sealed partial class PlayerJourney
    {
        public long Stake {get;private set;}
        public long[] QueueLoadout {get;private set;}=new long[3];
        public void SelectTier(int slot,long units)
        {
            if(!Live||Flow.Here!=Page.Stake||processing||slot<0||slot>2||!Rules.armorTiers.Contains(units))return;
            QueueLoadout[slot]=units;Stake=QueueLoadout.Sum();Flow.Show();
        }
        public void SelectDifficulty(string level)
        {
            if(!Live||Flow.Here!=Page.Stake||processing||level is not ("easy" or "normal" or "hard"))return;
            Rules.difficulty=level;Flow.Show();
        }
        public void SelectMode(bool useWallet)
        {
            if(!Live||Flow.Here!=Page.Notice||Account!=null||processing||useWallet&&!Rules.devnetAvailable)return;
            Rules.devnetWallet=useWallet;Flow.Show();
        }
        public IntentReply Intent {get;private set;}
        public PlayerRow Mine=>Match.Roster?.FirstOrDefault(p=>p.wallet==Account?.wallet);
        public string Champion=>Match.Draft?.mine?.champion??Mine?.champion;
        public bool Paid=>Mine?.paid==true||Match.Playing;
        public long Due=>Rules.ticket+(Mine?.stake??Stake);
        public bool Found=>InRoom&&Match.Roster?.Length>0;
        public long SecondsLeft=>Math.Max(0,Match.EndsAt-Now);
        public long QueueLeft=>Math.Max(0,Account.queuedAt+Rules.botFillSeconds-Now);
        public bool FundingPage=>Flow.Here==Page.Queue||Flow.Here==Page.Draft||Flow.Here==Page.Payment;
        public string LastCharge {get;private set;}
        public bool GrantReceived {get;private set;}
        bool refreshing;
        float pollIn,readyTime;
        public bool Locked=>processing;
        public Task OpenWallet()
        {
            GrantReceived=false;
            Flow.Go(Page.Wallet,PanelState.Loading);
            return Run(async h=>{
                await h.Me();
                var latest=Account.history.FirstOrDefault();
                if(DevnetWallet&&latest!=null&&!latest.complete)await h.Result(latest.id);
                else if(Live&&latest!=null)await h.Ledger(latest.id,0);
            },()=>Flow.Show(Account.activity.Count==0?PanelState.Empty:PanelState.Ready),"wallet.checking");
        }
        public Task Grant()
        {
            GrantReceived=false;
            return Run(async h=>{await h.Faucet();},()=>{GrantReceived=true;Flow.Show();},"wallet.requesting");
        }
        public void OpenStake()
        {
            if(NeedsTutorial){Tutorial();return;}
            if(InRoom||Account.queued){_=ResumeRoom();return;}
            if(Flow.Here!=Page.Wallet||Live){Stake=0;QueueLoadout=new long[3];}
            Flow.Go(Page.Stake);
        }
        public void PreviewStake(long amount)
        {
            if(Flow.Here==Page.Stake&&!processing)Stake=amount;
        }
        public string CheckStake(long n)
        {
            if(n<0||n>Rules.maxEntryStake)return "STAKE_OUT_OF_RANGE";
            if(DevnetWallet&&Account.testSol<0.00001)return "SOL_NEEDED";
            return Account.balance<Rules.ticket+n?"BALANCE_SHORT":null;
        }
        public Task Join(bool bots)
        {
            if(Flow.Here!=Page.Stake||processing)return Task.CompletedTask;
            if(NeedsTutorial){Flow.Show(PanelState.Error,"TUTORIAL_REQUIRED");return Task.CompletedTask;}
            var reason=CheckStake(Stake);
            if(reason!=null){Flow.Show(PanelState.Error,reason);return Task.CompletedTask;}
            Equipment=null;LastCharge=null;Intent=null;Selected=null;readyTime=0;
            return Run(async h=>{
                var quote=await h.Quote(Stake);
                if(!ArmorPreview.Matches(quote,ArmorPreview.Preview(Rules,Stake)))
                    throw new InvalidOperationException("RULES_MISMATCH");
                if(Live&&Stake!=QueueLoadout.Sum())throw new InvalidOperationException("BAD_LOADOUT");
                var reply=await h.Queue(Stake,bots,Live?QueueLoadout.ToArray():null);
                if(!string.IsNullOrEmpty(reply.matchId))await h.Match(reply.matchId);
            },()=>{
                pollIn=1;
                Flow.Go(Page.Queue);
            },"stake.checking");
        }
        public Task CancelSearch()
        {
            if(processing)return Task.CompletedTask;
            return Run(async h=>{
                await h.Me();
                if(h.User.queued)
                {
                    try{await h.LeaveQueue();}
                    catch(Exception e)when(Code(e)=="NOT_QUEUED"){await h.Me();}
                }
            },()=>{
                if(InRoom){pollIn=0;Flow.Show();}
                else Flow.Go(Page.Home);
            });
        }
        public Task ResumeRoom()
        {
            if(processing)return Task.CompletedTask;
            return Run(async h=>{
                await h.Me();
                if(InRoom)
                {
                    await h.Match(Account.openMatchId);
                    if(Live&&Match.Abandoned&&!Match.Terminal)await h.Ledger(Match.Id,Match.Sequence);
                    Stake=Mine?.stake??Account.queueStake;
                    if(Match.Phase==Phase.Funding&&!Paid)await h.Champions(Match.Id);
                    if(Match.Terminal&&Match.Result==null)Selected=await h.Result(Match.Id);
                }
                else if(!string.IsNullOrEmpty(Account.pendingResult))Selected=await h.Result(Account.pendingResult);
            },()=>{
                Equipment=null;LastCharge=null;Intent=null;readyTime=0;pollIn=1;
                if(Account.queued){Stake=Account.queueStake;Flow.Go(Page.Queue);return;}
                if(!InRoom&&Selected!=null&&Account.pendingResult==Selected.id)
                {
                    Flow.Go(Selected.state=="Cancelled"?Page.Cancelled:Page.Results);return;
                }
                if(!InRoom&&!Match.Terminal){Flow.Show();return;}
                if(Match.Terminal){ToResult();return;}
                if(Match.Abandoned){ExplainExit();return;}
                if(Match.Playing||Match.Phase>=Phase.Ending){Flow.Go(Page.Loading);return;}
                Flow.Go(Paid?Page.Payment:Match.Draft!=null?Page.Draft:Page.Queue);
            });
        }
        public Task OpenDraft()
        {
            if(processing||refreshing||!Found||Paid)return Task.CompletedTask;
            string id=Account.openMatchId;
            Flow.Go(Page.Draft,PanelState.Loading);
            return Run(async h=>{
                await h.Match(id);
                if(Match.Phase==Phase.Funding&&!Paid)await h.Champions(id);
            },()=>{if(!FundingExit())Flow.Show(Match.Draft?.champions?.Length>0?PanelState.Ready:PanelState.Empty);});
        }
        public Task Choose(string hero)
        {
            if(Flow.Here!=Page.Draft||processing||Paid)return Task.CompletedTask;
            string id=Match.Id;
            return Run(async h=>{
                await h.Match(id);
                if(Match.Phase!=Phase.Funding)return;
                if(hero!=null)await h.Pick(id,hero);
                else await h.Champions(id);
                await h.Match(id);
            },()=>{
                if(FundingExit())return;
                Equipment=null;LastCharge=null;readyTime=0;
                Flow.Go(Page.Payment);
            },"draft.locking");
        }
        public ArmorReply Equipment {get;private set;}
        public Task OpenEquipment()
        {
            if(Flow.Here!=Page.Payment||processing||Paid||Match.Terminal)return Task.CompletedTask;
            string id=Match.Id;
            return Run(async h=>{
                var armor=await h.Armor(id);
                if(armor?.slots?.Length!=3||armor.slots.Any(s=>s?.options?.Length!=4||
                    s.chosen < -1||s.chosen>=s.options.Length||
                    s.options.Any(o=>o==null||o.tier<0||o.tier>3||o.value<0)))
                    throw new InvalidOperationException("BAD_RESPONSE");
                Equipment=armor;
            });
        }
        public void CloseEquipment(){Equipment=null;Flow.Show();}
        public Task SetEquipment(long[] pieces)
        {
            if(processing||Flow.Here!=Page.Payment||Paid||Equipment==null)return Task.CompletedTask;
            string id=Match.Id;
            var values=pieces.ToArray();
            return Run(async h=>{
                if(values.Length!=3||values.Any(p=>p<0))throw new InvalidOperationException("BAD_LOADOUT");
                string error=CheckStake(values.Sum());
                if(error!=null)throw new InvalidOperationException(error);
                var reply=await h.SetLoadout(id,values);
                await h.Match(id);
                if(reply.stake!=values.Sum()||Mine?.stake!=reply.stake)throw new InvalidOperationException("RULES_MISMATCH");
                Equipment=null;Intent=null;Stake=reply.stake;
            });
        }
        // True from the start of a payment attempt until its wallet and server steps end, even
        // after the player stopped waiting. A second attempt must not ask Phantom for a second transfer.
        bool payInFlight;
        public bool PayInFlight=>payInFlight;
        /// <summary>
        /// Frees the Payment page while Phantom or the server is still answering. The attempt is not
        /// cancelled: an approval that arrives later still counts and the next room refresh shows it.
        /// </summary>
        public void StopWaitingForPayment()
        {
            if(disposed||!processing||!payInFlight||Flow.Here!=Page.Payment)return;
            Generation++;processing=false;
            Flow.Show(PanelState.Ready,"pay.stopped");
        }
        public Task Pay()
        {
            if(Flow.Here!=Page.Payment||processing||payInFlight||Paid||Match.Terminal)return Task.CompletedTask;
            string id=Match.Id;
            long authorized=Due;
            LastCharge=null;
            return Run(async h=>{
                payInFlight=true;
                try
                {
                // A failed response is ambiguous. Re-read the room on every
                // attempt before requesting an intent or submitting a signature.
                await h.Match(id);
                if(Paid||Match.Terminal)return;
                if(Match.Phase!=Phase.Funding||Mine==null)throw new InvalidOperationException("WRONG_STATE");
                if(SecondsLeft<=0)throw new InvalidOperationException("PAYMENT_EXPIRED");
                var intent=await h.PaymentIntent(id);
                if(intent==null||string.IsNullOrEmpty(intent.reference)||intent.ticket!=h.Rules.ticket||
                    intent.stake!=Mine.stake||intent.amount!=authorized||intent.amount!=intent.ticket+intent.stake)
                    throw new InvalidOperationException("PAYMENT_MISMATCH");
                if(intent.deadline>0&&intent.deadline<=h.Now)throw new InvalidOperationException("PAYMENT_EXPIRED");
                Intent=intent;
                var pay=await h.PaymentConfirm(id,intent.reference);
                LastCharge=pay.payment;
                if(!Match.Terminal)await h.Match(id);
                }
                finally{payInFlight=false;}
            },()=>{
                readyTime=0;pollIn=1;
                if(Match.Terminal)ToResult();
                else Flow.Show(PanelState.Ready,Paid?"pay.confirmed":"pay.pending");
            },"pay.pending");
        }
        public Task CancelEntry()
        {
            if(processing||Paid||!FundingPage)return Task.CompletedTask;
            string id=Match.Id;
            return Run(async h=>{
                await h.Match(id);
                if(Paid||Match.Terminal)return;
                if(Match.Phase!=Phase.Funding&&Match.Phase!=Phase.Open)throw new InvalidOperationException("WRONG_STATE");
                await h.Leave(id,DepartureReview.Cancel());
                if(Live)await h.Me();
            },()=>{
                if(Paid&&!Match.Terminal){Flow.Go(Page.Loading);return;}
                if(Match.Terminal&&Match.Result!=null)ToResult();
                else Flow.Go(Page.Home);
            });
        }
        public void EnterArena()
        {
            if(Paid&&Match.Playing&&Flow.Allows(Page.Loading))Flow.Go(Page.Loading);
        }
        void ToResult()
        {
            Selected=Match.Result??Selected;
            bool cancelled=Match.Phase==Phase.Cancelled;
            if(Live && cancelled && FundingPage)
            {
                Account.openMatchId=null;
                Flow.Go(Page.Queue,PanelState.Error,"FUNDING_CLOSED");
                return;
            }
            if(cancelled||Flow.Allows(Page.Results))Flow.Go(cancelled?Page.Cancelled:Page.Results);
            else Flow.Go(Page.Home);
        }
        bool FundingExit()
        {
            if(Match.Terminal){ToResult();return true;}
            if(Paid&&Flow.Here!=Page.Payment){Flow.Go(Match.Playing?Page.Loading:Page.Payment);return true;}
            return false;
        }
        async Task RefreshRoom()
        {
            int gen=Generation,visit=Flow.Visit;
            var h=host;
            refreshing=true;
            var draft=Match.Draft;
            string existing=Match.Id;
            bool wasPaid=Paid;
            try
            {
                if(!InRoom||Account.queued)await h.Me();
                if(gen!=Generation||visit!=Flow.Visit||processing)return;
                if(InRoom)
                {
                    await h.Match(Account.openMatchId);
                    if(gen!=Generation||visit!=Flow.Visit||processing)return;
                    if(Flow.Here==Page.Draft&&Match.Phase==Phase.Funding)await h.Champions(Match.Id);
                    if(Match.Terminal&&Match.Result==null)await h.Result(Match.Id);
                }
                if(gen!=Generation||visit!=Flow.Visit||processing)return;
                if(Match.Terminal){ToResult();return;}
                if(!InRoom&&!Account.queued){Flow.Show(PanelState.Error,"QUEUE_TIMEOUT");return;}
                if(existing!=Match.Id||wasPaid!=Paid||DraftChanged(draft,Match.Draft))Flow.Show();
            }
            catch(Exception e)
            {
                if(gen==Generation&&visit==Flow.Visit&&!processing&&!(e is OperationCanceledException))
                {
                    if(Live && !DevnetWallet && (Code(e)=="FORBIDDEN" || Code(e)=="FUNDING_CLOSED"))
                    {
                        await h.Me();
                        if(gen==Generation&&visit==Flow.Visit&&!InRoom)
                            Flow.Go(Page.Queue,PanelState.Error,"FUNDING_CLOSED");
                    }
                    else Error(Code(e));
                }
            }
            finally{if(gen==Generation)refreshing=false;}
        }
        static bool DraftChanged(ChampionsReply a,ChampionsReply b)
            =>a?.mine?.champion!=b?.mine?.champion||a?.mine?.locked!=b?.mine?.locked||
                (a!=null&&b!=null&&a.champions!=null&&b.champions!=null&&
                !a.champions.Select(c=>c.takenBy).SequenceEqual(b.champions.Select(c=>c.takenBy)));
        void FundingTick(float dt)
        {
            if(!FundingPage||processing||Flow.Busy||Account==null||Flow.Message=="FUNDING_CLOSED")return;
            if(Match.Terminal)
            {
                if(Live&&Match.Result==null){if(!refreshing)_=RefreshRoom();return;}
                ToResult();return;
            }
            if(Flow.State==PanelState.Error&&Flow.Message=="QUEUE_TIMEOUT")return;
            if(Flow.Here==Page.Queue&&Found&&Match.Phase==Phase.Funding)
            {
                if(readyTime==0)Flow.Show();
                readyTime+=dt;
                if(readyTime>=1.5f&&!Paid)_=OpenDraft();
            }
            else if(Paid&&Match.Playing)
            {
                if(readyTime==0)Flow.Show();
                readyTime+=dt;
                if(readyTime>1.2f)EnterArena();
            }
            else readyTime=0;
            pollIn-=dt;
            if(Live&&!refreshing&&pollIn<=0)
            {
                pollIn=1;
                _=RefreshRoom();
            }
        }
    }
}

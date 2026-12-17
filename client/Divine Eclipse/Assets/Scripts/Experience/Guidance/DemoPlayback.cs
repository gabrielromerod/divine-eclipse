using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using DivineEclipse.Arena;

namespace DivineEclipse.Experience
{
    // The conductor only requests regular player actions. Staged actors and
    // preview-only adjudication live inside the isolated adapter.
    public sealed class DemoPlayback
    {
        public Chapter? Topic {get;}
        public Scenario Case {get;}
        public IGameBackend Adapter=>host;
        public bool Auto {get;private set;}
        public bool Guided=>Topic.HasValue;
        public bool Completed {get;private set;}
        public bool Steering=>Auto&&Guided&&app.Flow.Here==Page.Match;
        public float Progress=>stage?.Hold??0;
        public GroundPoint? Target=>stage?.Target;
        public string Tip {get;private set;}
        public bool Interrupted=>stage?.Interrupted??false;
        public int Ticks=>stage?.offer?.TicksPaid??0;
        public bool ReadyForNext=>Auto&&Guided&&Completed&&sinceDone>=4;
        public bool Frozen {get;set;}
        public event Action ControlChanged;
        public float Clock=>age;
        readonly MockBackend host;
        PreviewStage stage=>host.Stage;
        PlayerJourney app;
        long time;
        double rest;
        float age,sinceDone,proposedAt=-1;
        int visit=-1;
        bool issued,second,showedReceipt;
        int firstUnseen=1;
        readonly List<GroundPoint> route=new List<GroundPoint>();
        GroundPoint destination;
        IArenaSurface navigation;
        public void RouteThrough(IArenaSurface surface)
        {
            navigation=surface;
            route.Clear();
        }
        GroundPoint Waypoint(GroundPoint from,GroundPoint to)
        {
            if(navigation==null)return to;
            if(route.Count==0||to.Distance(destination)>.05f)
            {
                destination=to;route.Clear();
                navigation.Path(from,to,route);
            }
            while(route.Count>0&&route[0].Distance(from)<.72f)route.RemoveAt(0);
            return route.Count>1?route[0]:to;
        }
        public DemoPlayback(Chapter? chapter,Scenario scenario=Scenario.Normal)
        {
            time=DateTimeOffset.UtcNow.ToUnixTimeSeconds()*1000;
            Topic=chapter;Case=scenario;Auto=Guided;
            host=MockBackend.Isolated(()=>time,chapter);
            Tip=chapter?.ToString()??scenario.ToString();
        }
        // This host has a synchronous, private clock during chapter preparation.
        // Calling Start against an ordinary wallet is always rejected.
        static void Ready(Task task)
        {
            if(!task.IsCompleted)throw new InvalidOperationException("WRONG_STATE");
            task.GetAwaiter().GetResult();
        }
        public void Start(PlayerJourney player)
        {
            if(!ReferenceEquals(player.Controls,host)||app!=null)throw new InvalidOperationException("WRONG_STATE");
            app=player;
            if(Case==Scenario.UpdateRequired||Case==Scenario.Maintenance||Case==Scenario.Unreachable)
            {
                app.Force(Case);Ready(app.Boot(false));return;
            }
            Ready(app.Boot(false));app.Play();app.Accept();
            if(Case==Scenario.BadSignature||Case==Scenario.ExpiredChallenge)app.Force(Case);
            Ready(app.SignIn("exhibition"));
            if(app.Account==null)return;
            Ready(app.OpenWallet());
            if(Case==Scenario.NeedsSol){app.Force(Case);app.Flow.Show();return;}
            if(Case==Scenario.FaucetFailure){app.Force(Case);Ready(app.Grant());return;}
            Ready(app.Grant());
            if(Topic==Chapter.Wallet)return;
            app.OpenStake();
            if(Case==Scenario.QueueTimeout||Case==Scenario.ChampionTaken)app.Force(Case);
            bool timeout=Case==Scenario.QueueTimeout;
            app.PreviewStake(Topic==Chapter.Forfeit||Topic==Chapter.Expiry||Topic==Chapter.Drop||Topic==Chapter.Relic?0:3000000);
            Ready(app.Join(!timeout));
            if(timeout){time+=app.Rules.queueTimeout*1000;app.Tick(0);return;}
            Ready(app.OpenDraft());
            Ready(app.Choose("Zeus"));
            if(Case==Scenario.ChampionTaken)return;
            if(Case==Scenario.PaymentRejected||Case==Scenario.PaymentExpired)app.Force(Case);
            Ready(app.Pay());
            if(!app.Paid){app.Tick(0);return;}
            if(Case==Scenario.Cancelled){app.Force(Case);app.Tick(0);return;}
            if(Case==Scenario.SettlementDelayed||Case==Scenario.SettlementFailed)
            {
                time+=(app.Rules.combatEndSeconds+app.Rules.suddenDeathSeconds+1)*1000L;
                app.Tick(1);app.Force(Case);Ready(app.Settle());return;
            }
            app.EnterArena();
        }
        public void HandOver(bool automatic)
        {
            if(!Guided||Auto==automatic)return;
            app.Controls.Input(default);
            route.Clear();Auto=automatic;
            if(automatic&&Completed&&stage?.offer!=null&&stage.offer.Kind==Divine.Core.ContractKind.AltarOfFaith
                &&stage.offer.State==Divine.Core.ContractState.Active)
            {
                firstUnseen=stage.offer.TicksPaid+1;
                Completed=false;
            }
            sinceDone=0;
            ControlChanged?.Invoke();
        }
        void Done()
        {
            if(Completed)return;
            Completed=true;sinceDone=0;
            if(app.InMatch)app.Controls.Input(default);
        }
        public void Advance(float dt)
        {
            if(app==null||Frozen)return;
            var screen=app.Flow.Here;
            if(visit!=app.Flow.Visit){visit=app.Flow.Visit;age=0;}
            age+=dt;
            if(screen!=Page.Loading)
            {
                double ms=rest+dt*1000.0;
                if(screen==Page.Reconnecting&&app.ForcedExpiry&&Auto)ms=rest+dt*5000;
                time+=(long)ms;rest=ms-(long)ms;
            }
            if(Completed&&Auto)sinceDone+=dt;
            if(Case!=Scenario.Normal&&!Guided){Failure(screen);return;}
            if(screen==Page.Match&&app.CanAct&&stage!=null&&!Completed)Play();
            if(!Auto||Completed||app.Locked)return;
            if(Topic==Chapter.Wallet)
            {
                if(screen==Page.Wallet&&age>4)app.OpenStake();
                if(screen==Page.Stake&&age>3)
                {
                    app.PreviewStake(0);Ready(app.Join(true));
                }
                if(screen==Page.Draft&&age>3)Ready(app.Choose(null));
                if(screen==Page.Payment&&!app.Paid&&age>3)Ready(app.Pay());
            }
            if(screen==Page.Eliminated&&age>=4){Done();return;}
            if(screen==Page.Abandoned&&age>=4){Done();return;}
            if((screen==Page.Victory||screen==Page.Defeat)&&age>3)app.Results();
            if(screen==Page.Results&&age>4)
            {
                if(Topic==Chapter.Settlement&&!showedReceipt)
                {
                    showedReceipt=true;app.Force(Scenario.SettlementDelayed);
                }
                Ready(app.Settle());
            }
            if(screen==Page.Settlement&&age>=3)
            {
                if(app.Flow.State==PanelState.Error){app.Force(Scenario.Normal);Ready(app.Settle());}
                else if(Topic==Chapter.Rankings){app.FinishView();app.Go(Page.Rankings);}
                else Done();
            }
            if(screen==Page.Rankings&&age>=3)Done();
            if(screen==Page.Home&&age>3&&Topic!=Chapter.Wallet)Done();
        }
        void Failure(Page screen)
        {
            if(!issued&&screen==Page.Match)
            {
                issued=true;
                app.Force(Case==Scenario.Reconnected?Scenario.Disconnect:Case);
            }
            else if(Case==Scenario.Reconnected&&screen==Page.Reconnecting&&age>=3)app.Force(Scenario.Reconnected);
        }
        void Play()
        {
            var s=stage;
            var objective=s.job?.id??s.offer?.Id;
            var game=app.Match.Simulation;
            if(s.Complete||s.offer!=null&&s.offer.TicksPaid>=firstUnseen)
            {
                if(Topic==Chapter.Drop)return;
                Tip=Topic==Chapter.Warning||Topic==Chapter.Eclipse?"Safe":Topic==Chapter.Forge?"Equipped":Topic==Chapter.Alliance?"Shared":"Credited";
                Done();return;
            }
            if(s.offer?.State==Divine.Core.ContractState.Expired||s.job?.state=="Expired")
            {Tip="Expired";Done();return;}
            if(Topic==Chapter.Alliance)
            {
                var c=s.offer;
                if(c.Proposal.Count>0&&c.LockedSplit.Count==0)
                {
                    if(proposedAt<0)proposedAt=s.Seconds;
                    if(s.Seconds-proposedAt>2&&!c.Agreed.Contains(s.Partner))host.ConfirmPartner();
                }
                else proposedAt=-1;
            }
            if(!Auto)return;
            if(objective!=null&&app.Objective(objective) is Objective item&&!item.accepted.Contains(app.Account.wallet))
            {app.AcceptObjective(objective);return;}
            var at=game.Player.position;
            void Walk(float radius)
            {
                var gap=s.Target.Distance(at);
                app.Controls.Input(gap>radius?(Waypoint(at,s.Target)-at).Unit:default);
            }
            void Strike(int index)
            {
                var enemy=game.Units[index];var gap=enemy.position-at;
                app.Controls.Input(gap.Length>6.5f?gap.Unit:default);
                if(gap.Length<=7.5f&&enemy.Alive&&game.Player.Ready(0))app.Controls.Attack(enemy.position);
            }
            switch(Topic)
            {
                case Chapter.Altar:
                case Chapter.Wallet:Tip=s.Near(3)?"Holding":"Altar";Walk(.6f);break;
                case Chapter.Delivery:
                case Chapter.Loot:
                    if(s.PickedUp)Tip="Return";
                    Walk(.8f);break;
                case Chapter.Explorer: Walk(1);break;
                case Chapter.Guardian:
                    Walk(2);
                    if(s.Near(3))Strike(1);break;
                case Chapter.ChampionHunt:
                case Chapter.Break:Strike(1);break;
                case Chapter.Alliance:
                    if(s.offer.LockedSplit.Count==0)
                    {
                        if(s.offer.Proposal.Count==0)host.OfferFromPartner();
                        else if(proposedAt>=0&&s.Seconds-proposedAt>3)
                            app.Respond(s.offer.Id,true);
                    }
                    else {Tip="Together";Walk(1);}
                    break;
                case Chapter.Forge:
                    if(!s.Near(2)){Walk(1);return;}
                    app.Controls.Input(default);
                    if(!issued||s.Interrupted&&!second&&s.Seconds>4)
                    {
                        if(issued){second=true;Tip="Again";}
                        issued=true;app.Buy(app.Rules.shop.Min(p=>p.price));
                    }
                    break;
                case Chapter.Eclipse:if(age>3)Walk(.6f);break;
                case Chapter.Relic:
                    if(s.Interrupted)Tip="Reset";
                    Walk(.5f);break;
                case Chapter.Forfeit:
                    if(age>4)Ready(app.Abandon());break;
                case Chapter.Expiry:
                    if(age>2)app.Force(Scenario.ResumeExpired);break;
                case Chapter.Victory:
                case Chapter.Settlement:
                case Chapter.Rankings:
                    if(age>1)Strike(2);break;
                case Chapter.SuddenDeath:
                    if(app.Match.Phase==Phase.SuddenDeath&&age>=4)time+=Math.Max(0,app.SecondsLeft-1)*1000;
                    break;
            }
        }
    }
}

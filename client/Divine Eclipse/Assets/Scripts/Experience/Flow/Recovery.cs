using System;
using System.Linq;
using System.Threading.Tasks;

namespace DivineEclipse.Experience
{
    public sealed partial class PlayerJourney
    {
        string trackedRoom;
        bool retrying,sawSudden,watching,gettingEnd,notifiedWait;
        long disconnectedAt;
        float retryDelay,retryIn,suddenVisible,resultPoll;
        public bool Watching=>watching;
        public bool FieldReady;
        public long ResumeLeft=>Math.Max(0,disconnectedAt+Rules.reconnectSeconds-Now);
        public int FallPlace {get;private set;}
        public long AtFall {get;private set;}
        public long ArmorAtExit {get;private set;}
        public long Forfeit {get;private set;}
        public bool Dropped {get;private set;}
        public bool TimeoutExit {get;private set;}
        public bool Rejoining=>retrying;
        public bool ForcedExpiry=>Guided&&Scenario==Scenario.ResumeExpired;
        public bool WaitingOnHost=>Live&&(Match.Phase==Phase.Ending||Match.Phase==Phase.Settling);
        public long ProtectedStake=>Math.Min(Mine?.stake??0,Match.Armor);
        public (long loss,long protectedArmor,long ticket,int pickups) ExitEstimate
        {
            get
            {
                long intact=ProtectedStake;
                return (Match.Earnings+Match.Armor-intact,intact,Rules.ticket,Match.World?.carrying??0);
            }
        }
        int held;
        long gear;
        void ResetEnd()
        {
            trackedRoom=Match.Id;
            notifiedWait=watching=sawSudden=TimeoutExit=Dropped=retrying=gettingEnd=false;
            disconnectedAt=Forfeit=AtFall=gear=ArmorAtExit=0;
            FallPlace=held=0;retryIn=suddenVisible=resultPoll=0;
        }
        void EndTick(float seconds)
        {
            if(Account==null)return;
            if(trackedRoom!=Match.Id)ResetEnd();
            if(Flow.Here==Page.Home)
            {
                string key=Account.openMatchId??Account.pendingResult;
                if(key!=homeStatus||Account.queued!=homeQueue)
                {
                    homeStatus=key;homeQueue=Account.queued;
                    if(!processing)Flow.Show();
                }
                return;
            }
            if(processing)return;
            // A match awaiting a host result may have no more gameplay
            // snapshots. Never wait for one before showing the pending view.
            if(WaitingOnHost&&Match.Result==null)
            {
                if(Flow.Here==Page.SuddenDeath||Flow.Here==Page.Loading||Flow.Here==Page.Reconnecting)
                    Flow.Go(Page.Match);
                if(Flow.Here==Page.Match&&!notifiedWait)
                {
                    notifiedWait=true;
                    Flow.Show(); // Close any forge, proposal or leave dialog.
                }
            }
            if(!InMatch)return;
            if(Match.Terminal||WaitingOnHost)
            {
                if(Match.Result!=null){FinishRoute();return;}
                if(Live)
                {
                    resultPoll-=seconds;
                    if(resultPoll<=0&&!gettingEnd){resultPoll=3;_=ReadEnd();}
                }
                return;
            }
            if(Match.Abandoned){ExplainExit();return;}
            if(Match.Disconnected||Flow.Here==Page.Reconnecting)
            {
                HandleLoss(seconds);return;
            }
            if(Match.Eliminated)
            {
                if(!watching&&Flow.Here!=Page.Eliminated)
                {
                    AtFall=Match.Earnings;Dropped=held>0;
                    int alive=Live?Match.Snapshot?.units?.Count(u=>u.hero&&u.alive)??-1:
                        Match.Roster.Count(p=>p.alive);
                    FallPlace=Match.ExitPlace>0?Match.ExitPlace:alive+1;
                    Flow.Go(Page.Eliminated);
                }
                return;
            }
            held=Match.World?.carrying??0;gear=ProtectedStake;
            if(Match.Phase==Phase.SuddenDeath&&!sawSudden)
            {
                sawSudden=true;suddenVisible=3;
                Flow.Go(Page.SuddenDeath);
            }
            if(Flow.Here==Page.SuddenDeath&&(suddenVisible-=seconds)<=0)Go(Page.Match);
        }
        string homeStatus;
        bool homeQueue;
        void HandleLoss(float seconds)
        {
            if(Flow.Here!=Page.Reconnecting)
            {
                disconnectedAt=Now;retryDelay=1;retryIn=Live?.5f:2;
                host.Input(default);
                Flow.Go(Page.Reconnecting);
                return;
            }
            if(!Match.Disconnected&&StreamReady&&FieldReady&&!retrying)
            {
                disconnectedAt=0;
                Flow.Go(Page.Match);
                Alert?.Invoke("hud.restored");return;
            }
            if(retrying)return;
            if(!Live&&ResumeLeft==0)
            {
                if(ForcedExpiry)
                {
                    TimeoutExit=true;
                    _=AbandonOnExpiry();
                }
                else if(Flow.State!=PanelState.Error)Flow.Show(PanelState.Error,"RESUME_EXPIRED");
                return;
            }
            retryIn-=seconds;
            if(retryIn<=0&&Match.Disconnected&&!ForcedExpiry&&Scenario!=Scenario.Disconnect)_=RetryConnection();
        }
        async Task AbandonOnExpiry()
        {
            // Only an explicitly isolated scenario can exercise timed forfeiture.
            if(!Guided||retrying)return;
            retrying=true;
            int gen=Generation;
            try
            {
                if(!Match.Eliminated&&!Match.Terminal&&host is MockBackend demo)await demo.Leave(Match.Id);
                if(gen!=Generation)return;
                if(Match.Abandoned)ExplainExit();
                else if(Match.Terminal)FinishRoute();
                else if(Match.Eliminated)
                {
                    TimeoutExit=false;
                    Flow.Go(Page.Match);
                    EndTick(0);
                }
                else Flow.Go(Page.Home);
            }
            catch(Exception e){if(gen==Generation){Alert?.Invoke(Code(e));Flow.Go(Page.Home);}}
            finally{if(gen==Generation)retrying=false;}
        }
        public async Task RetryConnection()
        {
            if(retrying||Flow.Here!=Page.Reconnecting)return;
            int visit=Flow.Visit,gen=Generation;
            retrying=true;Flow.Show(PanelState.Loading);
            try
            {
                await host.Resume(Match.Id,Match.Sequence);
                if(Flow.Visit!=visit||Generation!=gen)return;
                if(Match.Terminal){FinishRoute();return;}
                if(Match.Abandoned){TimeoutExit=true;ExplainExit();return;}
                Flow.Show();
            }
            catch(Exception e)
            {
                if(gen==Generation&&visit==Flow.Visit&&!(e is OperationCanceledException))
                    Flow.Show(PanelState.Error,Code(e));
            }
            finally
            {
                if(Generation==gen){retryIn=Live?retryDelay:4;retryDelay=Math.Min(4,retryDelay*2);retrying=false;}
            }
        }
        void ExplainExit()
        {
            var id=Match.Id;
            Forfeit=-Account.activity.Where(e=>e.type=="forfeit"&&e.matchId==id).Sum(e=>e.amount);
            ArmorAtExit=Match.Result?.returned??Match.Preserved??gear;
            Dropped=held>0;
            Flow.Go(Page.Abandoned);
        }
        public void Watch()
        {
            if(Flow.Here!=Page.Eliminated||!Match.Eliminated)return;
            watching=true;Flow.Go(Page.Match);
        }
        async Task ReadEnd()
        {
            int gen=Generation;string key=Match.Id;gettingEnd=true;
            try
            {
                var r=await host.Result(key);
                if(gen==Generation&&Match.Id==key&&InMatch){Selected=r;FinishRoute();}
            }
            catch(Exception e)
            {
                string code=Code(e);
                if(gen==Generation&&code!="NOT_ENDED"&&code!="NOT_SETTLED"&&!(e is OperationCanceledException))
                    Alert?.Invoke(code);
            }
            finally{if(gen==Generation)gettingEnd=false;}
        }
        void FinishRoute()
        {
            Selected=Match.Result??Selected;
            if(Match.Phase==Phase.Cancelled){Flow.Go(Page.Cancelled);return;}
            if(Match.Abandoned){ExplainExit();return;}
            if(Selected==null){Flow.Go(Page.Results,PanelState.Empty);return;}
            Flow.Go(Selected.place==1?Page.Victory:Page.Defeat);
        }
        public void Results()
        {
            if(Selected!=null)Flow.Go(Selected.state=="Cancelled"?Page.Cancelled:Page.Results);
        }
        public Task Settle()
        {
            if(processing)return Task.CompletedTask;
            string id=Selected?.id??Match.Id;
            if(string.IsNullOrEmpty(id)){Flow.Go(Page.Settlement,PanelState.Empty);return Task.CompletedTask;}
            bool wasCancelled=Selected?.state=="Cancelled",explainRefund=false;
            Flow.Go(Page.Settlement,PanelState.Loading);
            return Run(async h=>{
                var receipt=await h.Settlement(id);
                if(receipt==null||receipt.id!=id)throw new InvalidOperationException("NOT_SETTLED");
                Selected=receipt;
                explainRefund=!wasCancelled&&receipt.state=="Cancelled";
                if(!receipt.complete&&!explainRefund)throw new InvalidOperationException("NOT_SETTLED");
            },()=>{
                if(Selected.complete)host.Acknowledge(id);
                if(explainRefund)Flow.Go(Page.Cancelled);else Flow.Show();
            },"settle.pending");
        }
        public void FinishView()
        {
            if(processing)return;
            if(Selected?.complete==true)host.Acknowledge(Selected.id);
            if(Live)_=Home();else Flow.Go(Page.Home);
        }
    }
}

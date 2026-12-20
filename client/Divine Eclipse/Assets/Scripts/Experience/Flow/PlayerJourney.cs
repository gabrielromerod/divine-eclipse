using System;
using System.Linq;
using System.Threading.Tasks;
using DivineEclipse.Net;

namespace DivineEclipse.Experience
{
    // The presentation observes Flow and Match. All service calls are issued
    // here, including polling, retries and the equivalent scripted demo actions.
    public sealed partial class PlayerJourney : IDisposable
    {
        public readonly AppFlow Flow=new AppFlow();
        public event Action<string> Alert;
        public event Action Refreshed;
        public Account Account=>host.User;
        public MatchModel Match=>host.Current;
        public RuleSet Rules=>host.Rules;
        public Adapter Mode=>host.Mode;
        public long Now=>host.Now;
        public Scenario Scenario=>(host as MockBackend)?.Scenario??Scenario.Normal;
        public Receipt Selected {get;private set;}
        public IMatch Controls=>host;
        public bool NeedsTutorial=>Account==null||!Account.tutorial;
        public bool InRoom=>!string.IsNullOrEmpty(Account?.openMatchId);
        public bool CheckingExit=>InRoom&&(Account.openMatchAbandoned||
            (Match?.Id==Account.openMatchId&&Match.Abandoned));
        public bool CanSwitch=>!InRoom&&Account?.queued!=true&&!processing;
        public bool InMatch=>Flow.Here==Page.Match||Flow.Here==Page.Reconnecting||Flow.Here==Page.Eliminated||Flow.Here==Page.SuddenDeath;
        public bool Consent {get; private set;}
        public bool Replay {get;private set;}
        public bool Live=>Mode==Adapter.Live;
        public bool DevnetWallet=>Live&&Rules?.devnetWallet==true;
        public int Generation {get;private set;}
        bool disposed,processing,firstFilm;
        string restoring;
        IGameBackend host;
        public PlayerJourney(IGameBackend adapter){Attach(adapter);}
        void Attach(IGameBackend service)
        {
            host=service;host.Changed+=Refresh;host.Error+=OnError;
        }
        void Release()
        {
            Generation++;processing=refreshing=false;host.Changed-=Refresh;host.Error-=OnError;
            host.Dispose();Selected=null;Consent=false;
            restoring=null;firstFilm=false;
        }
        public void Switch(IGameBackend service)
        {
            if(!CanSwitch)throw new InvalidOperationException("ALREADY_IN_MATCH");
            Release();Attach(service);ResetRecords();Flow.Go(Page.Boot,PanelState.Loading);
        }
        public void Dispose(){if(!disposed){disposed=true;Release();}}
        public void Checkpoint()=>host.Checkpoint();
        public void Force(Scenario value)
        {
            if(host is MockBackend mock)mock.Force(value);
        }
        void Refresh()=>Refreshed?.Invoke();
        void OnError(string code)
        {
            if(code=="QUEUE_TIMEOUT"&&Flow.Here==Page.Queue)Flow.Show(PanelState.Error,code);
            else Alert?.Invoke(code);
        }
        public static string Code(Exception e)
        {
            if(e is ApiException a)return a.Code;
            if(e is TimeoutException)return "TIMEOUT";
            if(e is InvalidOperationException||e is ArgumentException||e is System.IO.InvalidDataException)
                return e.Message.Split(':')[0];
            return "UNKNOWN";
        }
        public void Interrupt(string code)
        {
            // Freeze the failed screen and invalidate its outstanding callbacks.
            // Retry reloads configuration and asks the same account for its room.
            Flow.Go(Page.Error,PanelState.Error,code);
        }
        public void Error(string code)
        {
            if(code=="UNAUTHORIZED"&&Live)
            {
                host.SignOut();ResetRecords();Consent=false;Selected=null;
                restoring=null;firstFilm=false;
                Flow.Go(Page.Error,PanelState.Error,code);
                return;
            }
            var target=code switch{
                "MAINTENANCE"=>Page.Maintenance,"UPDATE_REQUIRED"=>Page.Update,
                "NO_CONNECTION" or "TIMEOUT"=>Page.Offline,
                _=>Flow.Here==Page.Boot?Page.Error:Flow.Here
            };
            if(target!=Flow.Here&&Flow.Allows(target))Flow.Go(target,PanelState.Error,code);
            else Flow.Show(PanelState.Error,code);
        }
        async Task Run(Func<IGameBackend,Task> action,Action done=null,string pending=null)
        {
            if(processing||disposed)return;
            int gen=Generation,visit=Flow.Visit;
            processing=true;
            try
            {
                Flow.Show(PanelState.Loading,pending);
                await action(host);
                if(gen!=Generation||visit!=Flow.Visit)return;
                if(done!=null)done();else Flow.Show();
            }
            catch(OperationCanceledException){ }
            catch(Exception e)
            {
                if(gen==Generation&&visit==Flow.Visit)Error(Code(e));
            }
            finally{if(gen==Generation)processing=false;}
        }
        public Task Boot(bool playIntro,string restoreWallet=null)
        {
            if(processing)return Task.CompletedTask;
            firstFilm=playIntro;
            restoring=Live?null:restoreWallet;
            Flow.Go(Page.Boot,PanelState.Loading);
            bool resume=!string.IsNullOrEmpty(restoring);
            bool refresh=Consent&&Account!=null;
            return Run(async h=>{
                await h.Config();
                if(refresh)await h.Me();
                else if(resume)await Authenticate(h,restoring);
            },()=>{
                restoring=null;firstFilm=false;
                Consent=refresh||resume;
                if(Consent)AfterLogin();
                else Flow.Go(playIntro?Page.Intro:Page.Title);
            });
        }
        public async Task RetryBoot()
        {
            if(processing||disposed)return;
            var previous=Flow.Here;
            int current=Generation;
            await Boot(firstFilm,restoring);
            if(!disposed&&Generation==current&&(Flow.Here==Page.Title||Flow.Here==Page.Home))
                Alert?.Invoke(previous switch{
                    Page.Offline=>"restored.Offline",Page.Maintenance=>"restored.Maintenance",
                    Page.Update=>"restored.Update",Page.Error=>"restored.Error",_=>"restored.Boot"
                });
        }
        public void Play()
        {
            if(!Consent){Flow.Go(Page.Notice);return;}
            if(Account==null)Flow.Go(Page.SignIn);
            else AfterLogin();
        }
        public void Accept(){Consent=true;Flow.Go(Page.SignIn);}
        public void IntroDone()=>Flow.Go(Flow.From==Page.Settings?Page.Settings:Page.Title);
        static async Task Authenticate(IGameBackend h,string wallet)
        {
            var challenge=await h.Challenge(wallet);
            await h.Verify(wallet,challenge.challenge,"dev:"+wallet+":"+challenge.challenge);
            await h.Me();
        }
        public Task SignIn(string name)
        {
            if(!Consent)throw new InvalidOperationException("NOTICE_REQUIRED");
            if(DevnetWallet)return Run(h=>h.ConnectWallet(),AfterLogin);
            return Run(h=>Authenticate(h,(name??"").Trim().ToLowerInvariant()),AfterLogin);
        }
        /// <summary>
        /// Leaves a wallet sign-in that is still waiting for the phone app (up to 90 seconds).
        /// The backend generation moves on, so a late approval from Phantom cannot open a session.
        /// </summary>
        public void CancelWalletConnect()
        {
            if(disposed||!processing||Flow.Here!=Page.SignIn||!DevnetWallet)return;
            Generation++;processing=false;host.SignOut();
            // Cancel only this prompt. Changing payment mode requires the player's explicit choice.
            Rules.devnetWallet=true;
            Flow.Show();
        }
        void AfterLogin()
        {
            Replay=false;
            Flow.Go(string.IsNullOrEmpty(Account.name)?Page.Setup:NeedsTutorial?Page.Tutorial:Page.Home);
        }
        public Task Profile(string name,string country,string avatar)=>Run(h=>h.SaveProfile(name,country,avatar),AfterLogin);
        public void Tutorial()
        {
            if(InRoom||Account?.queued==true){OnError("ALREADY_IN_MATCH");return;}
            Replay=!NeedsTutorial;Flow.Go(Page.Tutorial);
        }
        public void SaveLesson(int step)=>host.SaveLesson(step);
        public Task CompleteTutorial()=>Run(h=>h.CompleteTutorial(),()=>Flow.Go(Page.Home));
        public void SignOut()
        {
            if(processing)return;
            restoring=null;firstFilm=false;Generation++;refreshing=false;Stake=0;LastCharge=null;Intent=null;host.SignOut();ResetRecords();Selected=null;Consent=false;
            Flow.Go(Page.Boot);Flow.Go(Page.Title);
        }
        public Task Home()=>Run(async h=>{await h.Me();},()=>Flow.Go(Page.Home));
        public void Go(Page page)
        {
            if((page==Page.Stake||page==Page.Queue||page==Page.Draft||page==Page.Payment)&&NeedsTutorial)
                throw new InvalidOperationException("TUTORIAL_REQUIRED");
            if(page==Page.Activity||page==Page.History||page==Page.Rankings||page==Page.Profile||page==Page.Detail)
            {
                _=RecordPage(page);return;
            }
            if(page==Page.Settlement){_=Settle();return;}
            if(page==Page.Wallet){_=OpenWallet();return;}
            if(page==Page.Stake){OpenStake();return;}
            Flow.Go(page);
        }
        public void Tick(float seconds)
        {
            if(disposed||Flow.Here==Page.Error||Flow.Here==Page.Offline)return;
            host.Step(seconds);
            FundingTick(seconds);
            Monitor();
            EndTick(seconds);
            ProofTick(seconds);
        }
    }
}

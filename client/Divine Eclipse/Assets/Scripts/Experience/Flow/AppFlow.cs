using System;
using System.Collections.Generic;
using System.Linq;

namespace DivineEclipse.Experience
{
    public enum Page
    {
        Boot, Intro, Title, Notice, SignIn, Setup, Tutorial, Home, Wallet, Stake, Queue,
        Draft, Payment, Loading, Match, Reconnecting, Abandoned, Eliminated, SuddenDeath,
        Victory, Defeat, Results, Settlement, Cancelled, History, Detail, Activity, Profile,
        Rankings, Codex, Settings, Credits, Offline, Error, Maintenance, Update, Practice
    }
    public enum PanelState { Loading, Empty, Ready, Error }

    // One graph for buttons, asynchronous callbacks, restored matches and demos.
    // A new page invalidates any outstanding callback from the previous visit.
    public sealed class AppFlow
    {
        readonly Dictionary<Page,HashSet<Page>> routes=new Dictionary<Page,HashSet<Page>>();
        public event Action Changed;
        public Page Here {get;private set;}=Page.Boot;
        public PanelState State {get;private set;}=PanelState.Loading;
        public string Message {get;private set;}
        public int Visit {get;private set;}
        public Page From {get;private set;}=Page.Boot;
        public bool Busy=>State==PanelState.Loading;
        public AppFlow()
        {
            void Add(Page a,params Page[] to)=>routes[a]=new HashSet<Page>(to);
            Add(Page.Boot,Page.Title,Page.Intro,Page.Maintenance,Page.Update,Page.SignIn,Page.Home,Page.Setup,Page.Tutorial);
            Add(Page.Intro,Page.Title,Page.Settings);
            Add(Page.Title,Page.Notice,Page.Settings,Page.Credits,Page.SignIn,Page.Setup,Page.Tutorial,Page.Home);
            Add(Page.Notice,Page.Title,Page.SignIn);
            Add(Page.SignIn,Page.Title,Page.Setup,Page.Tutorial,Page.Home);
            Add(Page.Setup,Page.SignIn,Page.Tutorial,Page.Home,Page.Profile);
            Add(Page.Tutorial,Page.Home,Page.Settings,Page.Title);
            Add(Page.Home,Page.Wallet,Page.Stake,Page.Queue,Page.Draft,Page.Payment,Page.Loading,
                Page.Tutorial,Page.Practice,Page.Profile,Page.History,Page.Activity,Page.Rankings,
                Page.Settings,Page.Codex,Page.Credits,Page.Results,Page.Cancelled,Page.Settlement,Page.Abandoned);
            Add(Page.Practice,Page.Home);
            Add(Page.Wallet,Page.Home,Page.Activity,Page.Stake);
            Add(Page.Stake,Page.Queue,Page.Home,Page.Wallet,Page.Tutorial);
            Add(Page.Queue,Page.Home,Page.Stake,Page.Draft,Page.Payment,Page.Loading,Page.Cancelled);
            Add(Page.Draft,Page.Queue,Page.Payment,Page.Home,Page.Loading,Page.Cancelled);
            Add(Page.Payment,Page.Queue,Page.Draft,Page.Home,Page.Loading,Page.Cancelled);
            Add(Page.Loading,Page.Match,Page.Reconnecting,Page.Abandoned,Page.Cancelled,Page.Home,Page.Eliminated,
                Page.SuddenDeath,Page.Victory,Page.Defeat,Page.Results,Page.Draft,Page.Payment);
            Add(Page.Match,Page.Reconnecting,Page.Abandoned,Page.Eliminated,Page.SuddenDeath,
                Page.Victory,Page.Defeat,Page.Cancelled,Page.Results,Page.Home);
            Add(Page.Reconnecting,Page.Match,Page.Abandoned,Page.Eliminated,Page.Home,Page.Cancelled,Page.Results,Page.Victory,Page.Defeat);
            Add(Page.SuddenDeath,Page.Match,Page.Reconnecting,Page.Eliminated,Page.Abandoned,Page.Cancelled,Page.Victory,Page.Defeat);
            Add(Page.Abandoned,Page.Home,Page.Results,Page.Cancelled);
            Add(Page.Eliminated,Page.Match,Page.Home,Page.Defeat,Page.Reconnecting,Page.Cancelled,Page.Results);
            Add(Page.Victory,Page.Results);Add(Page.Defeat,Page.Results);
            Add(Page.Results,Page.Home,Page.Settlement,Page.Activity,Page.Cancelled);
            Add(Page.Cancelled,Page.Home,Page.Settlement,Page.Activity);
            Add(Page.Settlement,Page.Home,Page.Activity,Page.History,Page.Results,Page.Cancelled);
            Add(Page.History,Page.Home,Page.Detail,Page.Activity);
            Add(Page.Detail,Page.History,Page.Activity,Page.Settlement,Page.Home);
            Add(Page.Activity,Page.Home,Page.Detail,Page.History,Page.Wallet,Page.Settlement,Page.Results,Page.Cancelled);
            Add(Page.Profile,Page.Home,Page.Setup,Page.History);
            Add(Page.Rankings,Page.Home);Add(Page.Codex,Page.Home);
            Add(Page.Settings,Page.Title,Page.Home,Page.Intro,Page.Tutorial,Page.Credits);
            Add(Page.Credits,Page.Title,Page.Settings,Page.Home);
            Add(Page.Maintenance,Page.Boot);Add(Page.Update,Page.Boot);
            Add(Page.Offline,Page.Boot,Page.Home,Page.Title,Page.SignIn);
            Add(Page.Error,Page.Boot,Page.Home,Page.Title,Page.SignIn);
        }
        public bool Allows(Page next)=>Here==next||next==Page.Boot||next==Page.Error||next==Page.Offline||
            routes[Here].Contains(next);
        public void Go(Page next,PanelState state=PanelState.Ready,string message=null)
        {
            if(!Allows(next))throw new InvalidOperationException("WRONG_STATE");
            if(next!=Here)From=Here;
            Here=next;Visit++;Show(state,message);
        }
        public void Show(PanelState value=PanelState.Ready,string message=null)
        {
            Message=message;State=value;Changed?.Invoke();
        }
    }
}

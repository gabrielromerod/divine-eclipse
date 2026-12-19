// Disposable macOS copy only. Never add this file to the distribution project.
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using DivineEclipse.Arena;
using DivineEclipse.Experience;
using DivineEclipse.Menu;
using UnityEngine;

namespace DivineEclipse.Tools
{
    internal sealed class OnlinePeer
    {
        readonly string folder=Environment.GetEnvironmentVariable("DE_PEER");
        MenuController host;
        PlayerJourney app=>host.App;
        Page Here=>app.Flow.Here;
        static double Now=>Time.realtimeSinceStartupAsDouble;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            MenuController.BeforeBoot=player=>
            {
                var probe=new OnlinePeer{host=player};
                Application.runInBackground=true;
                Application.logMessageReceived+=probe.OnLog;
                if(string.IsNullOrEmpty(probe.folder)||!Directory.Exists(probe.folder))
                    throw new InvalidOperationException("QA folder required");
                player.Options.temporary=true;
                player.Options.quality="Desktop";player.Options.Apply();
                player.StartSession(new LiveBackend("http://127.0.0.1:5199"),true,true);
                player.StartCoroutine(probe.Run());
                return true;
            };
        }
        void OnLog(string text,string trace,LogType type)
        {
            if(type!=LogType.Error&&type!=LogType.Exception&&type!=LogType.Assert)return;
            if(Directory.Exists(folder))Note("stopped "+type);
            Application.Quit(3);
        }
        void Note(string value)=>File.AppendAllText(Path.Combine(folder,"peer.txt"),DateTime.UtcNow.ToString("O")+" "+value+"\n");
        IEnumerator Wait(Func<bool> done,string what,int seconds=45)
        {
            double end=Now+seconds;
            while(!done()){
                if(Now>=end){Note("timeout "+what+" at "+Here);throw new TimeoutException(what);}
                yield return null;
            }
        }
        IEnumerator RunTask(Task task,Page expected)
        {
            yield return Wait(()=>task.IsCompleted,"request");
            task.GetAwaiter().GetResult();
            if(Here!=expected||app.Flow.State==PanelState.Error||app.DevnetWallet){
                Note("expected "+expected+" reached "+Here+" "+app.Flow.State);
                throw new InvalidOperationException("Simulated peer");
            }
        }
        IEnumerator Shot(string name)
        {
            yield return new WaitForEndOfFrame();
            var texture=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(folder,name+".jpg"),texture.EncodeToJPG(88));
            UnityEngine.Object.Destroy(texture);
        }
        IEnumerator Run()
        {
            Note("StandaloneOSX "+Application.unityVersion+" "+SystemInfo.graphicsDeviceType);
            yield return RunTask(app.Boot(false),Page.Title);
            app.Play();app.SelectMode(false);app.Accept();
            var identity="qa-mac-"+Guid.NewGuid().ToString("N").Substring(0,9);
            yield return RunTask(app.SignIn(identity),Page.Setup);
            yield return RunTask(app.Profile("Mountain","PE","Inti"),Page.Tutorial);
            Note("Test profile reached mandatory tutorial. Marking this QA fixture trained.");
            yield return RunTask(app.CompleteTutorial(),Page.Home);
            yield return RunTask(app.OpenWallet(),Page.Wallet);
            yield return RunTask(app.Grant(),Page.Wallet);
            app.OpenStake();app.SelectDifficulty("normal");
            yield return Wait(()=>host.Staged,"preload",90);
            yield return Shot("NativeStake");
            Note("ready");
            yield return Wait(()=>File.Exists(Path.Combine(folder,"join")),"start",1200);
            yield return RunTask(app.Join(false),Page.Queue);
            yield return Wait(()=>Here==Page.Draft&&!app.Locked,"draft",55);
            Note(app.Match.Id+" seats "+app.Match.Roster.Length+" non-bot participants "+app.Match.Roster.Count(p=>!p.bot));
            yield return Shot("NativeDraft");
            yield return RunTask(app.Choose(null),Page.Payment);
            if(app.Due!=2000000 || app.DevnetWallet)throw new InvalidOperationException("Price or mode");
            yield return RunTask(app.Pay(),Page.Payment);
            Note("paid simulated "+app.Due+" as "+app.Champion);
            yield return Wait(()=>Here==Page.Match&&app.StreamReady&&host.ArenaView&&host.ArenaView.Running,"socket",95);
            var view=host.ArenaView;
            var origin=view.Session.Player.position;
            view.GuidedDirection=()=>new GroundPoint(.2f,.7f);
            yield return Wait(()=>origin.Distance(view.Session.Player.position)>2,"movement");
            view.GuidedDirection=null;
            app.Controls.Input(default);
            Note("moved "+origin.Distance(view.Session.Player.position).ToString("F2")+" m");
            yield return Shot("NativeMatch");
            double end=Now+1080,next=Now;
            Page last=Page.Match;
            while(Here!=Page.Victory&&Here!=Page.Defeat&&Here!=Page.Results){
                if(Now>end||Here==Page.Abandoned||Here==Page.Cancelled)throw new TimeoutException("match");
                if(Here!=last){Note(Here.ToString());last=Here;}
                if(Here==Page.Eliminated)app.Watch();
                if(Now>=next&&Here==Page.Match&&app.StreamReady&&!app.Match.Eliminated){
                    var me=view.Session.Player.position;
                    app.Controls.Attack(me);app.Controls.Ability(1,me,true);
                    next=Now+3;
                }
                yield return null;
            }
            app.Results();
            yield return Wait(()=>app.Selected!=null&&!app.Locked,"result");
            yield return Shot("NativeResult");
            yield return RunTask(app.Settle(),Page.Settlement);
            yield return Shot("NativeSettlement");
            Note("settled "+app.Match.Id+" place "+app.Selected.place+" payout "+app.Selected.payout+" sequence "+app.Match.Sequence);
            Application.Quit(0);
        }
    }
}
#endif

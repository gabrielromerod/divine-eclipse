using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DivineEclipse.Experience;
using DivineEclipse.Menu;
using DivineEclipse.Arena;
using DivineEclipse.Visuals;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Object=UnityEngine.Object;

namespace DivineEclipse.Tools
{
    // A separate render target for each real panel avoids taking pictures of
    // other windows. Captures use isolated accounts. Only the explicit
    // live check invokes the localhost transport and restores its preferences.
    [InitializeOnLoad]
    public sealed partial class JourneyRecorder
    {
        const string Request="DivineEclipse.Record";
        const string Cache="../../art/.scratch/journey";
        const string Evidence="../../art/evidence/ui";
        readonly string kind;
        readonly int width,height,fps;
        readonly bool movie;
        readonly MenuController host;
        PlayerJourney App=>host.App;
        JourneySurface UI=>host.ScreenUI;
        PracticeView View=>host.ArenaView;
        string Folder=>Cache+"/"+kind;
        int frame;
        RenderTexture scene,play,sheet,image;
        Texture2D pixels;
        Material layers;
        PanelSettings hudPanel;
        Camera lens;
        System.Diagnostics.Process encoder;
        readonly List<string> errors=new List<string>();
        long wall=1797470000000;
        int frames;
        static JourneyRecorder(){MenuController.BeforeBoot=Begin;}
        public static string Start(string task)
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().name!="Menu")
                throw new InvalidOperationException("Open Menu outside Play Mode");
            if(!System.Text.RegularExpressions.Regex.IsMatch(task,@"^[A-Za-z0-9_-]+$"))throw new ArgumentException();
            Directory.CreateDirectory(Cache+"/"+task);
            File.WriteAllText(Cache+"/"+task+"/progress.txt","Starting\n");
            SessionState.SetString(Request,task);
            EditorApplication.EnterPlaymode();return task;
        }
        static bool Begin(MenuController game)
        {
            string task=SessionState.GetString(Request,"");
            if(task=="")return false;
            SessionState.EraseString(Request);
            try
            {
                var run=new JourneyRecorder(task,game);
                game.StartCoroutine(run.Drive());
            }
            catch(Exception e)
            {
                File.AppendAllText(Cache+"/"+task+"/progress.txt",e.ToString());
                EditorApplication.ExitPlaymode();
            }
            return true;
        }
        JourneyRecorder(string task,MenuController player)
        {
            host=player;kind=task;startQuality=QualitySettings.GetQualityLevel();
            movie=task=="tutorial"||task=="intro";
            width=task.StartsWith("intro")?1920:task.EndsWith("phone")?1560:task.EndsWith("tablet")?960:1280;
            height=width==1920?1080:720;
            fps=movie?24:10;
            if(task!="loading"&&task!="live-check"&&!task.StartsWith("relaunch"))Time.captureFramerate=fps;
            Application.runInBackground=true;
            QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
            Application.logMessageReceived+=Message;
            host.Options.temporary=true;host.Options.subtitles=true;host.Options.voice=1;
            layers=new Material(AssetDatabase.LoadAssetAtPath<Shader>("Assets/Editor/Journey/Proof.shader"));
            Texture(out scene);Texture(out play);Texture(out sheet);Texture(out image);
            pixels=new Texture2D(width,height,TextureFormat.RGB24,false);
            Panel(host.ExhibitPanel,sheet);
            host.BeforeDisplay=view=>{
                lens=view.lens;lens.targetTexture=scene;
                var screen=view.hud.GetComponent<PanelRenderer>();
                if(hudPanel)Object.Destroy(hudPanel);
                hudPanel=Object.Instantiate(screen.panelSettings);
                Panel(hudPanel,play);screen.panelSettings=hudPanel;
                if(view.hud.Root==null)throw new Exception("Missing practice panel");
            };
            host.Played+=(cue,level)=>Log($"fx {frames} {cue} {level:F3}");
            host.Narrated+=(key,clip)=>Log($"cue {frames} {key} {clip.length:F3}");
            host.StartSession(new MockBackend(new TempWallet(),()=>wall,0),true,true);
            Directory.CreateDirectory(Folder);
        }
        sealed class TempWallet:IJournalStore
        {
            public Account Read(string wallet)=>new Account{wallet=wallet};
            public void Save(Account a){}
        }
        void Texture(out RenderTexture dest)
        {
            dest=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32);
            dest.Create();var prior=RenderTexture.active;RenderTexture.active=dest;
            GL.Clear(true,true,Color.clear);RenderTexture.active=prior;
        }
        static void Panel(PanelSettings panel,RenderTexture target)
        {
            panel.match=1;panel.referenceResolution=new Vector2Int(1280,720);
            panel.clearColor=true;panel.colorClearValue=Color.clear;panel.targetTexture=target;
        }
        void Message(string text,string stack,LogType category)
        {
            if(category==LogType.Log)return;
            if(category==LogType.Warning&&text.IndexOf("audio listeners",StringComparison.OrdinalIgnoreCase)<0)return;
            if(errors.Count<6)errors.Add(text+"\n"+stack);
        }
        void Log(string text)=>File.AppendAllText(Folder+"/progress.txt",text+"\n");
        void Read()
        {
            layers.SetTexture("_Scene",lens?scene:Texture2D.blackTexture);
            layers.SetTexture("_Play",lens?play:Texture2D.blackTexture);
            layers.SetTexture("_Sheet",sheet);
            var prior=RenderTexture.active;
            Graphics.Blit(null,image,layers);
            RenderTexture.active=image;
            pixels.ReadPixels(new Rect(0,0,width,height),0,0,false);pixels.Apply(false);
            RenderTexture.active=prior;
        }
        void Picture(string name)
        {
            Read();
            File.WriteAllBytes(Folder+"/"+name+".jpg",pixels.EncodeToJPG(91));
            if(!kind.StartsWith("matrix"))Layout(UI.Root,name);
            Log($"still {frames} {name}");
        }
        void WriteFrame()
        {
            if(encoder==null)
            {
                var settings=new System.Diagnostics.ProcessStartInfo(
                    "/opt/homebrew/bin/ffmpeg",
                    $"-loglevel error -y -f rawvideo -pixel_format rgb24 -video_size {width}x{height} -framerate {fps} -i pipe:0 -vf vflip -vcodec libx264 -preset veryfast -crf 19 -threads 4 -pix_fmt yuv420p {Folder}/silent.mp4");
                settings.UseShellExecute=false;settings.RedirectStandardInput=true;
                encoder=System.Diagnostics.Process.Start(settings);
            }
            Read();
            var data=pixels.GetRawTextureData();
            encoder.StandardInput.BaseStream.Write(data,0,data.Length);frames++;
        }
        void End()
        {
            if(encoder!=null)
            {
                encoder.StandardInput.BaseStream.Close();
                encoder.WaitForExit();
                Log($"ffmpeg {encoder.ExitCode} frames {frames} at {fps} fps");
                if(encoder.ExitCode!=0)errors.Add("Encoder failure");
                encoder.Dispose();
            }
            CleanInputs();
            restorePreferences?.Invoke();
            Application.logMessageReceived-=Message;
            foreach(var error in errors)Log(error);
            Log(errors.Count==0?"PASS":"FAIL");
            if(kind=="loading")
            {
                QualitySettings.SetQualityLevel(startQuality);
                QualitySettings.renderPipeline=beforePipeline;
            }
            Time.captureFramerate=0;
            EditorApplication.ExitPlaymode();
        }
        IEnumerator Drive()
        {
            var stack=new Stack<IEnumerator>();stack.Push(Run());
            while(errors.Count==0)
            {
                object wait;
                try
                {
                    if(stack.Count==0)break;
                    var go=stack.Peek();
                    if(!go.MoveNext()){stack.Pop();continue;}
                    wait=go.Current;
                    if(wait is IEnumerator child){stack.Push(child);continue;}
                }
                catch(Exception e){errors.Add(e.ToString());break;}
                yield return wait;
            }
            End();
        }
        static void Expect(bool ok,string text)
        {
            if(!ok)throw new InvalidOperationException(text);
        }
        void Submit(string id)
        {
            var button=(UI.Modal?UI.Root.Q("curtain"):UI.Root).Q<Button>(id);
            Expect(button!=null&&button.enabledInHierarchy,"Missing control "+id);
            button.Focus();
            using var e=NavigationSubmitEvent.GetPooled();
            e.target=button;button.SendEvent(e);
        }
        IEnumerator Run()
        {
            yield return null;
            Log($"initialized {width}x{height} at {fps}");
            if(kind.StartsWith("insets")){yield return InsetsPass();yield break;}
            if(kind.StartsWith("player")){yield return PlayerPass();yield break;}
            if(kind.StartsWith("trial")){yield return TrialPass();yield break;}
            if(kind.StartsWith("control")){yield return ControlPass();yield break;}
            if(kind.StartsWith("matrix")){yield return MatrixPass();yield break;}
            if(kind=="live-check"){yield return LivePass();yield break;}
            if(kind.StartsWith("relaunch")){yield return RecoveryPass();yield break;}
            if(kind.StartsWith("scout")){yield return SelectLocations();yield break;}
            if(kind.StartsWith("cinema")||kind.StartsWith("cut")||kind=="intro")
            {yield return FilmPass();yield break;}
            App.Boot(false).GetAwaiter().GetResult();App.Play();App.Accept();
            App.SignIn(kind.StartsWith("fight")||kind.StartsWith("tie")?"orion":"northstar").GetAwaiter().GetResult();
            if(!kind.StartsWith("training")&&kind!="tutorial")App.Account.tutorial=true;
            App.Profile("Northstar","PE","Zeus").GetAwaiter().GetResult();
            if(!App.Account.tutorial)App.Tutorial();
            if(kind.StartsWith("visuals-")){yield return OnlineVisualPass();yield break;}
            if(kind.StartsWith("fight")||kind.StartsWith("tie")){yield return FightPass();yield break;}
            if(kind.StartsWith("force")){yield return ScenarioPass();yield break;}
            if(kind.StartsWith("demo")||kind.StartsWith("pilot")){yield return DemoPass();yield break;}
            if(kind.StartsWith("record")){yield return RecordPass();yield break;}
            if(kind.StartsWith("ending")){yield return EndPass();yield break;}
            if(kind.StartsWith("battle")){yield return BattlePass();yield break;}
            if(kind.StartsWith("loading"))
            {
                var stream=Loading();while(stream.MoveNext())yield return stream.Current;
                yield break;
            }
            if(kind=="gallery")
            {
                var gallery=GuideArt();
                while(gallery.MoveNext())yield return gallery.Current;
                yield break;
            }
            yield return Train(false);
        }
        IEnumerator Train(bool interactive)
        {
            var waiting=new WaitForEndOfFrame();
            int last=-1;
            for(int i=0;i<1600&&host.Course==null;i++)yield return waiting;
            Expect(host.Course!=null,"Training did not open");
            var step=host.Course;
            var nav=new UnitySurface();
            var route=new List<GroundPoint>();
            GroundPoint steering=default;
            View.GuidedDirection=()=>steering;
            int local=0;
            bool solved=false;
            while(App.Flow.Here==Page.Tutorial)
            {
                if(step.Done)
                {
                    yield return WaitFor(()=>App.Flow.Here==Page.Home,"save course");
                    break;
                }
                if(last!=step.Index)
                {
                    if(interactive&&step.Key=="funds")
                    {
                        for(int attempt=1;attempt<=3;attempt++)
                        {
                            Submit("alternative");
                            yield return Frames(2);
                            Expect((UI.Root.Q<Button>("train.skip")!=null)==(attempt==3),"skip threshold");
                        }
                        yield return Shot("Run-fallback");
                        Expect(!step.Satisfied,"advanced on a wrong answer");
                    }
                    last=step.Index;local=0;solved=false;
                    route.Clear();
                    if(step.Moving)nav.Path(step.Game.Player.position,step.Target,route);
                    Log($"lesson {step.Key} path {route.Count} start {step.Distance:F2}");
                }
                if(local>0&&local%(10*fps)==0)Log($"at {local} {step.Key} {host.LineTime:F2} over {host.Narrator.clip.length} modal {UI.Modal} dt {Time.deltaTime}");
                // Allow both configured earning intervals in addition to approach time.
                int allowance=35+(step.Key=="altar"?2*step.Rules.altarSeconds:0);
                if(++local>allowance*fps)throw new Exception($"Stuck on {step.Key}, distance {step.Distance} HP {step.Game.Player.hp}");
                steering=default;
                if(step.Moving&&step.CanAct&&host.LineTime>1.75f)
                {
                    var me=step.Game.Player;
                    while(route.Count>0&&me.position.Distance(route[0])<.55f)route.RemoveAt(0);
                    if((step.RequiredSlot<0||step.Distance>step.Game.Reach(me,step.RequiredSlot)-1)&&
                        (step.Key!="altar"||step.Distance>1.1f))
                        steering=((route.Count>0?route[0]:step.Target)-me.position).Unit;
                    if(step.RequiredSlot==0&&host.LineTime>2.2f)View.Link.Attack(step.Target);
                    if(step.RequiredSlot>0&&host.LineTime>3.3f)View.Link.Ability(step.RequiredSlot,step.Target,true);
                }
                if(!step.Moving&&!step.Satisfied&&host.LineTime>host.Narrator.clip.length*.77f)
                    Submit("answer");
                if(!solved&&step.Satisfied)
                {
                    solved=true;
                    Log($"solved {step.Key} {host.LineTime:F2} at {step.Game.Player.position.x:F1},{step.Game.Player.position.z:F1}");
                }
                yield return waiting;
                if(!interactive&&local==fps&&App.Flow.Here==Page.Tutorial)Picture((movie?"":"Tutorial-")+step.Key);
                if(!interactive&&local==fps*6&&step.Moving)Picture((movie?"":"Tutorial-")+step.Key+"-action");
                if(movie)WriteFrame();else frames++;
            }
            Expect(App.Flow.Here==Page.Home&&App.Account.tutorial,"Training incomplete");
            if(!interactive)Picture(movie?"finished":"Tutorial-completed");
        }
    }
}

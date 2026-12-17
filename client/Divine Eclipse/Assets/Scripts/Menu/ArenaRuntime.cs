using System;
using System.Collections;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Experience;
using DivineEclipse.Visuals;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Menu
{
    public sealed partial class MenuController
    {
        const string ArenaName="Arena_MVP";
        public PracticeView ArenaView {get;private set;}
        public TrainingCourse Course=>ScreenUI?.Lesson;
        public AudioSource Narrator {get;private set;}
        public float LineTime {get;private set;}
        public event Action<string,AudioClip> Narrated;
        public event Action<bool> ArenaStreaming;
        bool cycling,sceneFailed,inArena;
        int revision,arenaOwner;
        Page stagePage;
        AudioListener listener;
        int lastLine=-1;
        bool suspended;
#if UNITY_EDITOR
        public Action<PracticeView> BeforeDisplay;
#endif
        partial void SetupRuntime()
        {
            SceneManager.sceneLoaded+=RouteListener;
            if(menuCamera)listener=menuCamera.GetComponent<AudioListener>();
            Narrator=Speaker();
            CreateScore();
        }
        AudioSource Speaker()
        {
            var sound=gameObject.AddComponent<AudioSource>();
            sound.playOnAwake=false;sound.spatialBlend=0;return sound;
        }
        partial void CreateScore();
        partial void WireSound();
        partial void OnTransition(Page page);
        partial void OnArenaReady(Page page);
        partial void PlayScene(float dt);
        partial void ResetScene();
        partial void ResetPresentation();
        partial void DisposePresentation();
        partial void BindExperience();
        partial void BindRuntime()
        {
            WireSound();BindExperience();
        }
        partial void ResetRuntime()
        {
            revision++;
            ResetPresentation();
            if(inArena)Detach();
            sceneFailed=false;
        }
        void RouteListener(Scene scene,LoadSceneMode mode)
        {
            if(!listener||scene.name!=ArenaName)return;
            foreach(var root in scene.GetRootGameObjects())
            {
                var channel=root.GetComponentInChildren<AudioListener>();
                if(channel&&channel.isActiveAndEnabled){listener.enabled=false;return;}
            }
        }
        partial void DisposeRuntime()
        {
            SceneManager.sceneLoaded-=RouteListener;
            if(inArena)Detach();
            DisposePresentation();
        }
        static bool RequiresArena(Page page)=>page==Page.Practice||page==Page.Tutorial||
            page==Page.Intro||page==Page.Loading||page==Page.Match||page==Page.Eliminated||
            page==Page.SuddenDeath||page==Page.Reconnecting;
        static Page SceneFor(Page p)=>p==Page.Match||p==Page.Eliminated||p==Page.SuddenDeath||p==Page.Reconnecting?Page.Loading:p;
        partial void OnPage(Page page)
        {
            sceneFailed=false;
            if(!RequiresArena(page)||SceneFor(page)!=stagePage)
            {
                revision++;
                if(inArena)Detach();
            }
            OnTransition(page);
            EnsureScene();
        }
        PracticeView staged;
        static bool Funding(Page p)=>p==Page.Stake||p==Page.Queue||p==Page.Draft||p==Page.Payment;
        public bool Staged=>staged;
        void EnsureScene()
        {
            if(cycling||shuttingDown||quitting||sceneFailed||inArena)return;
            var page=App.Flow.Here;
            var scene=SceneManager.GetSceneByName(ArenaName);
            if(RequiresArena(page)||Funding(page)&&!staged||!Funding(page)&&scene.isLoaded)
                StartCoroutine(ChangeScene());
        }
        IEnumerator ChangeScene()
        {
            cycling=true;
            var scene=SceneManager.GetSceneByName(ArenaName);
            if(scene.isLoaded&&!staged)
            {
                SceneManager.SetActiveScene(gameObject.scene);
                yield return SceneManager.UnloadSceneAsync(scene);
            }
            if(!RequiresArena(App.Flow.Here)&&!Funding(App.Flow.Here))
            {
                if(staged)
                {
                    staged=null;
                    yield return SceneManager.UnloadSceneAsync(ArenaName);
                }
                cycling=false;yield break;
            }
            if(!staged)
            {
                ScreenUI.LoadPortion=0;
                ArenaStreaming?.Invoke(true);
                yield return null;
                // The menu keeps playing until the scene owns an active listener.
                var operation=SceneManager.LoadSceneAsync(ArenaName,LoadSceneMode.Additive);
                if(operation==null){FailScene();yield break;}
                while(!operation.isDone)
                {
                    ScreenUI.LoadPortion=operation.progress;
                    yield return null;
                }
                scene=SceneManager.GetSceneByName(ArenaName);
                if(!scene.isLoaded){FailScene();yield break;}
                staged=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<PracticeView>(true)).FirstOrDefault();
                if(!staged){FailScene();yield break;}
                if(listener&&staged.lens.GetComponent<AudioListener>()?.isActiveAndEnabled==true)
                    listener.enabled=false;
                float until=Time.realtimeSinceStartup+10;
                while(staged.hud.Root==null&&Time.realtimeSinceStartup<until)yield return null;
                if(staged.hud.Root==null){FailScene();yield break;}
                staged.enabled=false;
                staged.lens.gameObject.SetActive(false);
                staged.hud.Root.style.display=DisplayStyle.None;
                if(listener)listener.enabled=true;
                ScreenUI.LoadPortion=1;
                ArenaStreaming?.Invoke(false);
            }
            if(!RequiresArena(App.Flow.Here)){cycling=false;yield break;}
            int owner=revision;
            stagePage=SceneFor(App.Flow.Here);
            scene=staged.gameObject.scene;
            ArenaView=staged;staged=null;
            SceneManager.SetActiveScene(scene);
            if(menuCamera)menuCamera.enabled=false;
            var other=ArenaView.lens.GetComponent<AudioListener>();
            if(listener)listener.enabled=!other||!other.enabled;
            ArenaView.lens.gameObject.SetActive(true);
            ArenaView.enabled=true;
            ArenaView.hud.Root.style.display=DisplayStyle.Flex;
#if UNITY_EDITOR
            BeforeDisplay?.Invoke(ArenaView);
#endif
            arenaOwner=owner;
            inArena=true;
            ScreenUI.LoadPortion=1;ScreenUI.ArenaReady=true;
            ArenaView.OverOverlay=ScreenUI.OverUI;
            ArenaView.Blocked=()=>ScreenUI.Modal||App.Flow.State!=PanelState.Ready||App.Flow.Here switch
            {
                Page.Tutorial=>Course==null||!Course.CanAct,
                Page.Practice=>false,Page.Match=>BlockMatch?.Invoke()??false,
                _=>true
            };
            try
            {
                if(stagePage==Page.Tutorial)BeginTraining();
                else if(stagePage==Page.Practice)
                {
                    ArenaView.LeavePractice=()=>App.Go(Page.Home);
                    ArenaView.hud.OfferHome(ArenaView.LeavePractice);
                    ScreenUI.Redraw();
                }
                else OnArenaReady(stagePage);
            }
            catch(Exception e){Debug.LogException(e);FailScene();yield break;}
            ArenaStreaming?.Invoke(false);cycling=false;
        }
        public Func<bool> BlockMatch;
        void FailScene(bool obsolete=false)
        {
            Detach();ArenaStreaming?.Invoke(false);cycling=false;
            if(obsolete)return;
            sceneFailed=true;
            App.Flow.Show(PanelState.Error,"SCENE_UNAVAILABLE");
        }
        void Detach()
        {
            if(ArenaView)
            {
                ArenaView.enabled=false;
                ArenaView.Link=null;
                if(ArenaView.hud)ArenaView.hud.gameObject.SetActive(false);
                if(ArenaView.lens)ArenaView.lens.gameObject.SetActive(false);
            }
            if(Course!=null)
            {
                Course.Changed-=RefreshLesson;
                Course.Progress-=App.SaveLesson;
                Course.Hint-=ScreenUI.Alert;
                Course.Finished-=SaveTraining;
            }
            ScreenUI.Lesson=null;ScreenUI.ArenaReady=false;
            ScreenUI.LoadPortion=0;ScreenUI.Placed=ScreenUI.FieldTotal=0;
#if UNITY_WEBGL && !UNITY_EDITOR
            CancelWebVoice();
#endif
            lastLine=-1;if(Narrator){Narrator.Stop();Narrator.clip=null;}
            ResetScene();
            ArenaView=null;
            if(listener)listener.enabled=true;
            if(menuCamera)menuCamera.enabled=true;
            inArena=false;
        }
        public void Speak(string path)
        {
            var clip=Resources.Load<AudioClip>("Journey/Audio/"+path);
            if(!clip)throw new InvalidOperationException("MISSING_VOICE");
            LineTime=0;
            Narrator.Stop();
#if UNITY_WEBGL && !UNITY_EDITOR
            Narrator.clip=null;
            StartCoroutine(StartWebVoice(path,clip,++speechGeneration));
#else
            PlayLine(path,clip);
#endif
        }
        void PlayLine(string path,AudioClip clip)
        {
            Narrator.clip=clip;Narrator.volume=Options.voice;
            Narrator.Play();Narrated?.Invoke(path,clip);
        }
        void BeginTraining()
        {
            var view=ArenaView;
            var rules=view.hud.catalog.settings;
            ScreenUI.Lesson=new TrainingCourse(App.Rules,view.world.Map,new UnitySurface(),rules.combat,rules.climate,
                rules.progression,App.Replay?0:App.Account.lesson);
            view.AssistKeyboard=true;
            // Remove the permanent cache replicas. The exercise marker vanishes on collection.
            foreach(var prop in view.gameObject.scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)))
                if(prop.name=="DE_Eclipse_StartingCache")prop.gameObject.SetActive(false);
            view.AttachSession(Course.Game,new Coach(this));
            Course.Progress+=App.SaveLesson;
            Course.Changed+=RefreshLesson;
            Course.Hint+=ScreenUI.Alert;
            Course.Finished+=SaveTraining;
            ScreenUI.RepeatLine=()=>Speak("training/"+Course.Key);
            ScreenUI.Spoken=()=>Narrator.clip?LineTime/Mathf.Max(.001f,Narrator.clip.length):0;
            ScreenUI.TargetPoint=()=>{
                ArenaFooting.At(Course.Target,out var world);
                return view.lens.WorldToViewportPoint(world+Vector3.up*.65f);
            };
            foreach(var key in new[]{"phasebox","labels","map","pause"})
                view.hud.Root.Q(key).style.display=DisplayStyle.None;
            RefreshLesson();
        }
        void SaveTraining()
        {
            if(App.Replay)App.Go(App.Flow.From==Page.Settings?Page.Settings:Page.Home);
            else _=App.CompleteTutorial();
        }
        void RefreshLesson()
        {
            var step=Course;
            var root=ArenaView.hud.Root;
            if(step.Satisfied)Sound("Chime",.4f);
            if(lastLine!=step.Index)
            {
                lastLine=step.Index;
                ArenaView.ClearHeld();
                ScreenUI.RepeatLine();
            }
            foreach(var id in new[]{"game","stick","hotbar","player"})
                root.Q(id).style.display=step.Moving&&(id!="hotbar"||step.RequiredSlot>=0)?DisplayStyle.Flex:DisplayStyle.None;
            for(int i=0;i<4;i++)
            {
                var icon=root.Q("cast-"+i);
                bool current=step.RequiredSlot==i;
                icon.style.opacity=current?1:.46f;
                icon.EnableInClassList("aiming",current);
            }
            ScreenUI.Redraw();
        }
        partial void StepRuntime(float dt)
        {
            EnsureScene();ListenToArena();
            if(suspended!=ScreenUI.Modal)
            {
                suspended=ScreenUI.Modal;
                if(suspended){Narrator.Pause();if(ArenaView)ArenaView.ClearHeld();}
                else Narrator.UnPause();
            }
            if(inArena&&arenaOwner==revision&&Course!=null&&!suspended&&Narrator.clip)
            {
                if(Time.captureFramerate>0||!Narrator.isPlaying)LineTime+=dt;
                else LineTime=Narrator.time;
                if(Course.Satisfied&&LineTime>=Narrator.clip.length+.45f)Course.Next();
            }
            PlayScene(dt);
        }
        sealed class Coach:IMatchLink
        {
            readonly MenuController host;
            public Coach(MenuController app){host=app;}
            public void Advance(float dt){if(!host.ScreenUI.Modal)host.Course?.Step(dt);}
            public void Steer(GroundPoint value)=>host.Course?.Steer(value);
            public void Attack(GroundPoint aim)=>host.Course?.Cast(0,aim,true);
            public void Ability(int slot,GroundPoint aim,bool assist)=>host.Course?.Cast(slot,aim,assist);
            public void Quit()=>host.ScreenUI.Back();
        }
    }
}

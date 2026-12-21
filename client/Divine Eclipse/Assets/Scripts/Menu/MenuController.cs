using System;
using System.IO;
using System.Threading.Tasks;
using DivineEclipse.Experience;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Menu
{
    // Menu remains loaded while the arena and cinematic are additive. The
    // existing Menu asset keeps its GUID and its original build index.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    [RequireComponent(typeof(UIDocument))]
    public sealed partial class MenuController:MonoBehaviour
    {
        public PlayerJourney App {get;private set;}
        public JourneySurface ScreenUI {get;private set;}
        public Preferences Options {get;private set;}
        public bool Sandbox {get;private set;}
        public GameSettings Settings {get;private set;}
        PanelSettings panel;
        UIDocument document;
        Camera menuCamera;
        int width,height;
        Rect previousArea;
        bool quitting,shuttingDown;
        public string JournalFolder=>Path.Combine(Application.persistentDataPath,"Journey","offline");
        IGameBackend Create(Adapter mode)
        {
            return mode==Adapter.Live?new LiveBackend(Settings.address){PredictMovement=Settings.predictMovement,
                    PredictAbilities=Settings.predictAbilities,AdaptiveInterpolation=Settings.adaptiveInterpolation,
                    Protocol2=Settings.protocol2}:
                new MockBackend(new JournalStore(JournalFolder),latency:Settings.delayMilliseconds);
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        // Browsers may suspend audio until the player interacts with the canvas.
        // Avoid advancing the first Timeline or a restored lesson before that input.
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern int JourneyReady();
        System.Collections.IEnumerator Start()
        {
            while(JourneyReady()==0) yield return null;
            yield return null;
            StartMenu();
        }
        void StartMenu()
#else
        void Start()
#endif
        {
            Settings=GameSettings.Load();
            Settings.address=PlayerPrefs.GetString("divine.server",Settings.address);
#if UNITY_WEBGL && !UNITY_EDITOR
            if(Uri.TryCreate(Application.absoluteURL,UriKind.Absolute,out var site)&&
                (site.Scheme=="https"||site.Scheme=="http"&&(site.Host=="localhost"||site.Host=="127.0.0.1")))
                Settings.address=site.GetLeftPart(UriPartial.Authority);
#endif
            Options=Preferences.Read();Options.Apply();
            document=GetComponent<UIDocument>();
            panel=Instantiate(document.panelSettings);
            panel.sortingOrder=20;panel.referenceResolution=new Vector2Int(1280,720);panel.match=1;
            document.panelSettings=panel;
            menuCamera=Camera.main;
            if(menuCamera&&!menuCamera.GetComponent<AudioListener>())menuCamera.gameObject.AddComponent<AudioListener>();
            SetupRuntime();
#if UNITY_EDITOR
            if(BeforeBoot?.Invoke(this)==true)return;
#endif
            try{StartSession(Create(Settings.backend),false);}
            catch(Exception e)
            {
                Settings.backend=Adapter.Mock;
                StartSession(Create(Adapter.Mock),false,true);App.Error(PlayerJourney.Code(e));
            }
        }
#if UNITY_EDITOR
        public static Func<MenuController,bool> BeforeBoot;
        public PanelSettings ExhibitPanel=>panel;
#endif
        partial void SetupRuntime();
        partial void BindRuntime();
        partial void OnPage(Page page);
        partial void StepRuntime(float dt);
        partial void ResetRuntime();
        partial void DisposeRuntime();
        partial void MovePresenter(float dt);
        partial void DemoTools(VisualElement target);
        partial void DebugSession(Scenario value);
        public void StartSession(IGameBackend adapter,bool sandbox,bool skipBoot=false)
        {
            if(App!=null)
            {
                ResetRuntime();
                ScreenUI.Dispose();App.Dispose();
            }
            Sandbox=sandbox;
            App=new PlayerJourney(adapter);
            ScreenUI=new JourneySurface(document.rootVisualElement,App,JourneyAssets.Load()){Prefs=Options,WalletStage=()=>(adapter as LiveBackend)?.WalletStage};
            ScreenUI.SwitchServer=(server,online)=>{
                if(Sandbox||!App.CanSwitch)return;
                try
                {
                    var next=online?Adapter.Live:Adapter.Mock;
                    Settings.address=server;
                    var backend=Create(next);
                    Settings.backend=next;
                    StartSession(backend,false);
                }
                catch(Exception e){ScreenUI.Alert(PlayerJourney.Code(e));}
            };
            ScreenUI.ServerAddress=Settings.address;
            ScreenUI.Opened+=Opened;ScreenUI.DebugRequested+=Developer;
            BindRuntime();
            if(!skipBoot)_=App.Boot(!Options.introSeen&&!sandbox,sandbox?null:Options.remembered);
        }
        void Opened(Page page)
        {
            if(!Sandbox&&!App.Live&&App.Consent&&App.Account!=null&&Options.remembered!=App.Account.wallet)
            {
                Options.remembered=App.Account.wallet;Options.Save();
            }
            OnPage(page);
        }
        void Update()
        {
            if(quitting||App==null)return;
            float dt=Time.captureFramerate>0?Time.deltaTime:Time.unscaledDeltaTime;
            if(width!=Screen.width||height!=Screen.height||previousArea!=Screen.safeArea)
            {
                width=Screen.width;height=Screen.height;previousArea=Screen.safeArea;ScreenUI.Fit();
            }
            if(Keyboard.current?.f8Key.wasPressedThisFrame==true||
                Gamepad.current?.selectButton.wasPressedThisFrame==true)Developer();
            try{MovePresenter(dt);App.Tick(dt);StepRuntime(dt);ScreenUI.Tick(dt);}
            catch(Exception ex)
            {
                Debug.LogException(ex);
                App.Interrupt(PlayerJourney.Code(ex));
            }
        }
        void Developer()
        {
            if(ScreenUI.Modal){ScreenUI.CloseModal();return;}
            var box=ScreenUI.ModalBox(T("debug.title"));
            var scroll=new ScrollView();scroll.style.flexShrink=1;box.Add(scroll);
            var row=JourneySurface.Box(scroll,"row");
            JourneySurface.LabelAt(row,T("debug.mode"),"strong gap");
            var server=new TextField{value=Settings.address,name="server"};
            JourneySurface.Classes(server,"field grow");row.Add(server);
            foreach(Adapter mode in Enum.GetValues(typeof(Adapter)))
            {
                var next=mode;
                var b=ScreenUI.ButtonAt(row,"mode-"+mode,T(mode==Adapter.Live?"debug.live":"debug.mock"),()=>{
                    if(!Sandbox&&!App.CanSwitch){ScreenUI.Alert("ALREADY_IN_MATCH");return;}
                    Settings.address=server.value;
                    try
                    {
                        var backend=Create(next);
                        Settings.backend=next;
                        StartSession(backend,false);
                    }
                    catch(Exception e){ScreenUI.CloseModal();ScreenUI.Alert(PlayerJourney.Code(e));}
                },mode==App.Mode&&!Sandbox?"picked":"");
                b.SetEnabled(Sandbox||App.CanSwitch);
            }
            if(!Sandbox&&!App.CanSwitch)JourneySurface.LabelAt(scroll,T("debug.noSwitch"),"small warning break copy");
            if(App.Live)return;
            DemoTools(scroll);
            JourneySurface.LabelAt(scroll,T("debug.scenarios"),"display h3 gold");
            JourneySurface.LabelAt(scroll,T("debug.safe"),"small quiet break copy");
            var choices=JourneySurface.Box(scroll,"row wrap");
            foreach(Scenario value in Enum.GetValues(typeof(Scenario)))
            {
                Scenario capture=value;
                ScreenUI.ButtonAt(choices,"scenario-"+value,T("debug."+value),()=>{
                    ScreenUI.CloseModal();DebugSession(capture);
                },"compact").SetEnabled(Sandbox||App.CanSwitch);
            }
        }
        void OnApplicationPause(bool paused){if(paused)SaveSession();}
        void OnApplicationFocus(bool focused){if(!focused)SaveSession();}
        void SaveSession(){if(!shuttingDown){App?.Checkpoint();if(!Sandbox)Options?.Save();}}
        void OnApplicationQuit(){quitting=true;SaveSession();}
        void OnDestroy()
        {
            shuttingDown=true;
            DisposeRuntime();ScreenUI?.Dispose();App?.Dispose();
            if(panel)Destroy(panel);
            if(Settings)Destroy(Settings);
        }
    }
}

#if UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityEngine.UIElements.TestFramework;
using NUnit.Framework;
using static UnityEditor.AssetDatabase;

namespace DivineEclipse.Experience.PlayTests
{
    public class JourneyHudStates:RuntimeUITestFixture
    {
        GameObject ui,backdrop;
        PanelSettings settings;
        RenderTexture target;
        JourneySurface surface;
        PlayerJourney app;
        sealed class RAM : IJournalStore
        {
            public Account Read(string wallet)=>new Account{wallet=wallet};
            public void Save(Account a){}
        }
        [UnityTest] public IEnumerator Desktop()=>LaunchAndCreateProfile(1280);
        [UnityTest] public IEnumerator Tablet()=>LaunchAndCreateProfile(960);
        [UnityTest] public IEnumerator Phone()=>LaunchAndCreateProfile(1560);
        IEnumerator LaunchAndCreateProfile(int width)
        {
            backdrop=new GameObject("Journey backdrop",typeof(Camera));
            backdrop.GetComponent<Camera>().backgroundColor=Color.black;
            ui=new GameObject("Journey UI");ui.SetActive(false);
            var panel=ui.AddComponent<PanelRenderer>();
            settings=Object.Instantiate(LoadAssetAtPath<PanelSettings>("Assets/Settings/TrainingPanel.asset"));
            settings.match=1;
            target=new RenderTexture(width,720,24,RenderTextureFormat.ARGB32);target.Create();
            settings.targetTexture=target;settings.clearColor=true;settings.colorClearValue=Color.black;
            panel.panelSettings=settings;
            panel.visualTreeAsset=LoadAssetAtPath<VisualTreeAsset>("Assets/Journey/Shell.uxml");
            ui.SetActive(true);yield return null;
            SetPanelRenderer(panel);simulate.FrameUpdate();
            app=new PlayerJourney(new MockBackend(new RAM(),latency:0));
            surface=new JourneySurface(rootVisualElement,app,JourneyAssets.Load()){Prefs=Preferences.Read()};
            app.Boot(false).GetAwaiter().GetResult();
            yield return Capture("Title","title.action","eclipse");
            Click("go.settings");
            yield return Capture("Settings","go.replay","music");
            var button=rootVisualElement.Q<Button>("go.back");
            button.Focus();
            using(var cancel=NavigationCancelEvent.GetPooled())
            {
                cancel.target=button;
                button.SendEvent(cancel);
            }
            simulate.FrameUpdate();
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Title),"Controller cancel from a focused button");
            Click("title.action");
            yield return Capture("Notice","notice.action");
            Click("notice.action");
            rootVisualElement.Q<TextField>("signin.wallet").value="orion";
            yield return Capture("SignIn","signin.go");
            Click("signin.go");
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Setup));
            rootVisualElement.Q<TextField>("setup.name").value="Nova";
            Click("portrait-Ra");
            yield return Capture("Setup","setup.start","portrait-Ra");
            Click("setup.start");
            // Optional onboarding enters Home first. Exercise the same lesson in both flows.
            if(app.Flow.Here==Page.Home)Click("go.tutorial");
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Tutorial));
            // A player can answer again before the four-second error message times out.
            var data=JsonUtility.FromJson<Divine.Combat.ArenaData>(
                Resources.Load<TextAsset>("Journey/Simulation").text);
            var exercise=new TrainingCourse(app.Rules,data.Map,new Divine.Combat.FlatSurface(80),
                data.Tuning,data.Climate,data.Progression,1);
            surface.Lesson=exercise;
            exercise.Hint+=surface.Alert;
            exercise.Changed+=surface.Redraw;
            surface.Redraw();
            simulate.FrameUpdate();
            Click("alternative");
            var feedback=rootVisualElement.Q("toast");
            Assert.That(exercise.Satisfied,Is.False);
            Assert.That(feedback.childCount,Is.EqualTo(1));
            Click("answer");
            Assert.That(exercise.Satisfied,Is.True);
            Assert.That(feedback.childCount,Is.Zero,"A corrected answer still asks the player to retry");
            exercise.Next();
            Assert.That(feedback.childCount,Is.Zero,"Feedback from a previous step is still visible");
            exercise.Changed-=surface.Redraw;
            exercise.Hint-=surface.Alert;
            surface.Lesson=null;
            app.CompleteTutorial().GetAwaiter().GetResult();
            Assert.That(app.Account.avatar,Is.EqualTo("Ra"));
            yield return Capture("Home","go.play","balance");
            Click("balance");
            yield return Capture("Wallet-empty","wallet-grant");
            Click("wallet-grant");
            yield return Capture("Wallet","wallet-total","wallet.begin","go.activity");
            Click("wallet.begin");
            Click("stake-6000000");
            yield return Capture("Stake","cost","go.match","stake.instant");
            Click("stake.instant");
            yield return Capture("Queue","queue.pick");
            Click("queue.pick");
            yield return Capture("Draft","choose-Zeus","draft-skip");
            Click("choose-Horus");
            Click("draft-confirm");
            Assert.That(app.Champion,Is.EqualTo("Horus"));
            Click("gear.equip");
            yield return Capture("Loadout","Head-tier-3","Torso-tier-1","Legs-tier-0","gear.play");
            Click("Head-tier-3");Click("Torso-tier-1");Click("Legs-tier-0");
            Click("gear.preview");
            yield return Capture("Loadout-broken","gear.play");
            Click("gear.play");
            Assert.That(app.Due,Is.EqualTo(app.Rules.ticket+6000000));
            yield return Capture("Payment","pay-authorize");
            Click("pay-authorize");
            yield return Capture("Payment-confirmed","pay.enter");
            Assert.That(app.Account.balance,Is.EqualTo(12000000));
            Assert.That(app.Match.Playing,Is.True);
            surface.FieldGame=app.Match.Simulation;
            app.EnterArena();app.ShowArena();
            Assert.That(app.Flow.Here,Is.EqualTo(Page.Match));
            Assert.That(app.CanAct,Is.True);
            app.Match.Armor=app.Mine.stake+500_000;app.Match.Earnings=0;
            simulate.FrameUpdate();
            Click("hud.options");
            Click("hud.abandon");
            var message=rootVisualElement.Q<Button>("approve").parent.parent.Q<Label>(className:"body");
            Assert.That(message.text,Does.Contain("0.50 test USDC"));
            yield return Capture("ExitBefore","approve","decline");
            app.Match.Armor=0;app.Match.Earnings=50_000;
            yield return Capture("ExitAfterBreak","approve","decline");
            Assert.That(message.text,Does.Contain("0.05 test USDC"));
            Assert.That(message.text,Does.Not.Contain("0.50 test USDC"));
            // Simulate a ledger delta reaching the model between drawing and tapping.
            int requests=0;
            surface.LeaveBattle=()=>requests++;
            app.Match.Earnings=100_000;
            Click("approve");
            Assert.That(requests,Is.Zero);
            message=rootVisualElement.Q<Button>("approve").parent.parent.Q<Label>(className:"body");
            Assert.That(message.text,Does.Contain("0.10 test USDC"));
            yield return Capture("ExitRecheck","approve","decline");
            Click("decline");
            Assert.That(app.CanAct,Is.True);
            Click("hud.options");Click("hud.abandon");Click("approve");
            Assert.That(requests,Is.EqualTo(1));
            // The controller must show the authoritative correction without resending the exit.
            surface.LeaveBattle=()=>app.Abandon().GetAwaiter().GetResult();
            Click("hud.options");Click("hud.abandon");Click("approve");
            Assert.That(app.Match.Abandoned,Is.False);
            Assert.That(app.CanAct,Is.True);
            yield return Capture("ExitConflict","approve","decline");
            message=rootVisualElement.Q<Button>("approve").parent.parent.Q<Label>(className:"body");
            Assert.That(message.text,Does.Contain("6.00 test USDC"));
            Assert.That(message.text,Does.Not.Contain("0 pickups"));
            app.Match.World.carrying=1;
            surface.Tick(.2f);
            Assert.That(message.text,Does.Contain("one pickup"));
            app.Match.World.carrying=2;
            surface.Tick(.2f);
            Assert.That(message.text,Does.Contain("2 pickups"));
            Click("decline");Assert.That(app.CanAct,Is.True);
        }
        void Click(string id)
        {
            var b=rootVisualElement.Q<Button>(id);
            Assert.That(b,Is.Not.Null,id);
            var hit=b.panel.Pick(b.worldBound.center);
            Assert.That(hit==b||b.Contains(hit),$"{id} hit {hit?.name} at {b.worldBound}");
            simulate.Click(b);simulate.FrameUpdate();
        }
        IEnumerator Capture(string key,params string[] expected)
        {
            for(int frame=0;frame<5;frame++){surface.Tick(.2f);simulate.FrameUpdate();}
            yield return new WaitForEndOfFrame();
            foreach(var name in expected)
            {
                var element=rootVisualElement.Q(name);
                Assert.That(element,Is.Not.Null,name);
                Assert.That(element.layout.width>0&&element.layout.height>0,name);
                if(element is Button)
                {
                    var b=element.worldBound;
                    Assert.That(b.yMin>=-1&&b.yMax<=721&&b.xMin>=-1&&b.xMax<=target.width+1,key+" "+name+" "+b);
                }
                Debug.Log($"[UI check] {key} {name} {element.worldBound}");
            }
            var shot=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            var old=RenderTexture.active;
            RenderTexture.active=target;shot.ReadPixels(new Rect(0,0,target.width,target.height),0,0);shot.Apply();
            RenderTexture.active=old;
            Directory.CreateDirectory("Temp/UIStates");
            var first=shot.GetPixel(0,0);
            Assert.That(shot.GetPixel(target.width/2,target.height/2),Is.Not.EqualTo(first),"Uniform image");
            File.WriteAllBytes($"Temp/UIStates/{key}-{target.width}.png",shot.EncodeToPNG());
            Object.Destroy(shot);
        }
        [UnityTearDown] public IEnumerator Cleanup()
        {
            surface?.Dispose();app?.Dispose();
            if(settings)Object.Destroy(settings);if(target){target.Release();Object.Destroy(target);}
            if(ui)Object.Destroy(ui);if(backdrop)Object.Destroy(backdrop);
            yield return null;
        }
    }
}
#endif

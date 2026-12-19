using System;
using System.Collections;
using System.Linq;
using DivineEclipse.Experience;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Tools
{
    public sealed partial class JourneyRecorder
    {
        Keyboard keyboard;
        Gamepad controller;
        Action restoreQuality;
        void CleanInputs()
        {
            if(keyboard?.added==true)InputSystem.RemoveDevice(keyboard);
            if(controller?.added==true)InputSystem.RemoveDevice(controller);
            restoreQuality?.Invoke();
        }
        void ArenaButton(string id)
        {
            var b=View.hud.Root.Q<Button>(id);
            Expect(b!=null&&b.enabledInHierarchy,"Missing practice control "+id);
            using var e=NavigationSubmitEvent.GetPooled();e.target=b;b.SendEvent(e);
        }
        IEnumerator KeyPress(Key key,int count=2)
        {
            keyboard??=InputSystem.AddDevice<Keyboard>();
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));
            yield return Frames(count);
            InputSystem.QueueStateEvent(keyboard,new KeyboardState());
            yield return Frames(3);
        }
        IEnumerator Pad(GamepadButton key)
        {
            controller??=InputSystem.AddDevice<Gamepad>();
            InputSystem.QueueStateEvent(controller,new GamepadState().WithButton(key));
            yield return Frames(2);
            InputSystem.QueueStateEvent(controller,new GamepadState());
            yield return Frames(3);
        }
        IEnumerator PlayPractice()
        {
            Submit("go.practice");
            yield return WaitFor(()=>UI.ArenaReady&&View&&View.hud.Root!=null,"load practice",3000);
            yield return Shot("Practice-ready");
            Expect(!View.Running,"practice started without a selection");
            Expect(View.hud.Root.Query<Button>().ToList().Count(b=>b.name.StartsWith("pick-"))==16,"champion count");
            yield return Pad(GamepadButton.DpadRight);
            Expect(View.hud.Selection!="Zeus","D-pad didn't change champion");
            yield return Shot("Practice-gamepad");
            yield return Pad(GamepadButton.South);
            Expect(View.Running,"submit didn't start practice");
            string who=View.Session.Player.Name;
            var at=View.Session.Player.position;
            yield return KeyPress(Key.W,11);
            float travelled=at.Distance(View.Session.Player.position);
            Expect(travelled>1,"No keyboard movement");
            yield return Shot("Practice-walking");
            yield return Pad(GamepadButton.Start);
            Expect(View.Paused,"no pause");
            yield return Shot("Practice-paused");
            yield return Pad(GamepadButton.East);
            Expect(View.Running&&!View.Paused,"no resume");
            yield return KeyPress(Key.F);
            Expect(View.Session.Clock.Combat,"no combat");
            yield return Shot("Practice-combat");
            yield return KeyPress(Key.Escape);
            Expect(View.Paused,"keyboard pause");
            ArenaButton("choose");yield return Frames(3);
            Expect(!View.Running,"exit to selection");
            ArenaButton("few");ArenaButton("pick-Pachamama");ArenaButton("enter");
            yield return Frames(4);
            Expect(View.Session.Player.Name=="Pachamama"&&View.Session.Population==4,"Practice selection");
            yield return Shot("Practice-small");
            Expect(View.hud.Root.Q("exit-practice").GetFirstAncestorOfType<VisualElement>()!=null,"no practice exit");
            ArenaButton("pause");yield return Frames(3);
            ArenaButton("exit-practice");yield return Frames(7);
            ExpectPage(Page.Home);
            Expect(App.Account.balance==0&&App.Account.activity.Count==0,"Practice touched wallet");
            Log($"Practice 16 champions. D-pad and submit selected {who}. Keyboard W moved {travelled:F2} m. Pause, resume, skip and 3 rivals verified. No ledger activity.");
            CleanInputs();
        }
        IEnumerator ControlPass()
        {
            // Use the adapter delay to sample transient states via the real
            // button path. No disk save, no player settings change.
            host.StartSession(new MockBackend(new TempWallet(),()=>wall,130),true,true);
            UI.Wallet="northstar";
            yield return Await(App.Boot(false),"startup");
            ExpectPage(Page.Title);
            Submit("title.action");yield return Frames(3);
            Submit("go.back");yield return Frames(3);
            ExpectPage(Page.Title);Expect(!App.Consent,"premature terms");
            Submit("title.action");yield return Frames(3);
            Submit("notice.action");yield return Frames(3);
            Submit("signin.sdk");yield return Shot("SignIn-walletPreview");Submit("go.ok");yield return Frames(2);
            UI.Root.Q<TextField>("signin.wallet").value="northstar";
            Submit("signin.go");yield return Shot("SignIn-submitted");
            yield return WaitFor(()=>App.Flow.Here==Page.Setup,"sign in");
            yield return Frames(2);
            UI.Root.Q<TextField>("setup.name").value="X";
            Submit("setup.start");yield return WaitFor(()=>!App.Locked,"check name");
            Expect(App.Flow.Message=="BAD_NICKNAME","profile error "+App.Flow.Message);
            yield return Shot("Setup-invalidName");
            UI.Root.Q<TextField>("setup.name").value="Northstar";
            Submit("portrait-Athena");yield return Shot("Setup-portrait");
            Submit("setup.start");
            yield return WaitFor(()=>App.Flow.Here==Page.Tutorial,"start training");
            yield return WaitFor(()=>host.Course!=null,"training scene",4000);
            yield return Shot("Tutorial-ready");
            var queue=((IGameBackend)App.Controls).Queue(0,true);
            yield return WaitFor(()=>queue.IsCompleted,"gated request");
            Expect(queue.IsFaulted&&queue.Exception.GetBaseException().Message=="TUTORIAL_REQUIRED","direct queue bypass");
            UI.Back();yield return Shot("Tutorial-quitPrompt");
            Submit("decline");
            // The separate recorded course verifies every action. Here the
            // temporary account exercises the replay and gate controls.
            yield return Await(App.CompleteTutorial(),"end training fixture");
            yield return Frames(6);
            Submit("go.settings");yield return Shot("Settings-member");
            string original=host.Options.quality;
            int fpsBefore=host.Options.fps;
            var oldPipeline=QualitySettings.renderPipeline;
            restoreQuality=()=>{
                QualitySettings.SetQualityLevel(startQuality);
                QualitySettings.renderPipeline=oldPipeline;
                host.Options.quality=original;host.Options.fps=fpsBefore;
                QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
            };
            foreach(string tier in new[]{"Mobile","Web","Desktop"})
            {
                Submit("settings."+tier);
                yield return Frames(3);
                Expect(QualitySettings.renderPipeline.name==tier+"_RPAsset","quality "+tier);
            }
            Submit("fps-30");yield return Frames(3);
            Expect(Application.targetFrameRate==30,"fps 30");
            Submit("fps-60");yield return Frames(3);
            Expect(Application.targetFrameRate==60,"fps 60");
            Submit("subtitles");yield return Frames(3);
            Expect(!host.Options.subtitles,"subtitles off");
            foreach(string key in new[]{"music","sfx","voice"})
                UI.Root.Q<Slider>(key).value=.25f;
            Expect(host.Options.music==.25f&&host.Options.sfx==.25f&&host.Options.voice==.25f,"audio sliders");
            yield return Shot("Settings-changed");
            Submit("subtitles");yield return Frames(3);
            restoreQuality();restoreQuality=null;
            Submit("go.signout");yield return Shot("Settings-signout");
            Submit("decline");yield return Frames(2);
            Submit("go.credits");yield return Frames(3);
            foreach(var name in new[]{"font1","font2","voice","game"})
            {
                Submit("credits."+name);yield return Shot("Credits-"+name);
                Submit("modal-close");yield return Frames(2);
            }
            Submit("go.back");yield return Frames(3);ExpectPage(Page.Settings);
            Submit("go.retrain");yield return WaitFor(()=>host.Course!=null,"training replay");
            yield return Shot("Tutorial-replay");Expect(App.Replay,"replay flag");
            UI.Back();yield return Shot("Tutorial-exitReplay");
            Submit("approve");yield return Frames(6);
            ExpectPage(Page.Settings);
            Submit("go.back");yield return Frames(4);ExpectPage(Page.Home);
            Log("Consent and tutorial gates, profile correction, 3 URP presets, both frame caps, subtitles, 3 volume channels, 4 license panels and tutorial replay passed.");
            yield return PlayPractice();
            yield return PlayFunding();
        }
        IEnumerator PlayFunding()
        {
            Submit("go.play");yield return Shot("Stake-noFunds");
            Expect(!UI.Root.Q<Button>("go.match").enabledSelf,"unfunded queue");
            Submit("go.wallet");yield return Shot("Wallet-checking");
            yield return WaitFor(()=>!App.Locked,"wallet");
            Submit("wallet-grant");yield return Shot("Wallet-granting");
            yield return WaitFor(()=>!App.Locked,"grant");yield return Shot("Wallet-cap");
            Expect(!UI.Root.Q<Button>("wallet-grant").enabledSelf,"repeat grant");
            Submit("wallet.begin");yield return Frames(3);
            var field=UI.Root.Q<TextField>("stake.amount");
            field.value="15.000001";yield return Shot("Stake-overCap");
            Expect(!UI.Root.Q<Button>("go.match").enabledSelf,"over cap");
            Submit("stake-15000000");yield return Shot("Stake-max");
            field.value="4.000001";yield return Shot("Stake-fraction");
            Expect(App.Stake==4000001,"decimal stake");
            Submit("go.match");yield return Shot("Stake-quoting");
            yield return WaitFor(()=>App.Flow.Here==Page.Queue,"queue");
            yield return Shot("Queue-finding");
            Submit("queue.cancel");yield return WaitFor(()=>!App.Locked,"cancel search");
            ExpectPage(Page.Home);
            App.Force(Scenario.ChampionTaken);
            Submit("go.play");yield return Frames(3);Submit("stake-6000000");Submit("go.match");
            yield return WaitFor(()=>App.Flow.Here==Page.Queue,"requeue");
            wall+=1000L*(App.Rules.botFillSeconds-2);
            yield return Shot("Queue-countdown");wall+=2000;
            yield return Shot("Queue-full");
            Expect(App.Found,"missing room");
            yield return WaitFor(()=>App.Flow.Here==Page.Draft&&!App.Locked,"draft");
            long end=App.Match.EndsAt;
            string locked=App.Match.Draft.champions.First(c=>!string.IsNullOrEmpty(c.takenBy)).champion;
            Expect(!UI.Root.Q<Button>("choose-"+locked).enabledSelf,"reserved choice");
            yield return Shot("Draft-locked");
            App.Force(Scenario.Normal);
            string assigned=App.Champion;
            Submit("choose-"+assigned);Submit("draft-confirm");yield return WaitFor(()=>App.Flow.Here==Page.Payment,"lock in");
            App.Flow.Go(Page.Draft);
            // A stale second pick must be rejected on the service as well as in the UI.
            var duplicate=App.Choose(assigned);yield return WaitFor(()=>duplicate.IsCompleted,"duplicate pick");duplicate.GetAwaiter().GetResult();
            Expect(App.Flow.Message=="ALREADY_PICKED","already locked");
            yield return Shot("Draft-alreadyPicked");
            Submit("draft-skip");
            yield return WaitFor(()=>App.Flow.Here==Page.Payment,"keep pick");
            Expect(assigned==App.Champion&&App.Match.EndsAt==end,"draft changed the deadline");
            wall+=(App.Rules.fundingSeconds-8)*1000L;
            yield return Shot("Payment-warning");
            Submit("pay.cancel");yield return Shot("Payment-leavePrompt");Submit("decline");
            App.Force(Scenario.PaymentRejected);Submit("pay-authorize");
            yield return Shot("Payment-pending");
            Expect(App.Locked&&App.Account.balance==App.Rules.faucet,"pending charge");
            yield return WaitFor(()=>!App.Locked,"reject");
            Expect(App.Flow.Message=="PAYMENT_REJECTED","decline");
            yield return Shot("Payment-declined");
            App.Force(Scenario.Normal);
            Submit("pay-authorize");yield return WaitFor(()=>App.Paid&&!App.Locked,"confirm");
            yield return Shot("Payment-accepted");
            Expect(App.Account.balance==App.Rules.faucet-App.Due,"wrong debit");
            yield return WaitFor(()=>App.Flow.Here==Page.Match,"enter arena",5000);
            Expect(App.Account.activity.Count(a=>a.type=="ticket")==1,"duplicate ticket");
            yield return Shot("Match-funded",6,100);
            long price=App.Due;
            App.Force(Scenario.Cancelled);
            yield return WaitFor(()=>App.Flow.Here==Page.Cancelled,"cancel");
            Expect(App.Selected.refund==price,"test refund");
            yield return Shot("Cancelled-refund");
            Submit("ending.settle");yield return WaitFor(()=>!App.Locked,"refund receipt");
            yield return Shot("Settlement-refund");
            Submit("go.home");yield return WaitFor(()=>App.Flow.Here==Page.Home&&!App.Locked,"post refund");
            Expect(App.Account.balance==App.Rules.faucet,"balance after refund");
            Submit("go.history");yield return WaitFor(()=>!App.Locked,"refund history");
            Submit("open-"+App.Account.history[0].id);yield return WaitFor(()=>!App.Locked,"refund detail");
            yield return Shot("Detail-refund");
            Submit("go.activity");yield return WaitFor(()=>!App.Locked,"refund transfers");
            yield return Shot("Activity-refund");
            Log("Short balance, faucet cap, decimal stake, queue cancel and rejoin, reserved and already-picked states, deadline, payment retry, one debit, cancellation, full refund and activity verified.");
        }
    }
}

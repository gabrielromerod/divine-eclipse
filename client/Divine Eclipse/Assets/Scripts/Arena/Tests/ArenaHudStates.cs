#if UNITY_EDITOR
using System.Collections;
using System.IO;
using DivineEclipse.Arena.UI;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityEngine.UIElements.TestFramework;
using NUnit.Framework;
using static UnityEditor.AssetDatabase;

namespace DivineEclipse.Arena.Tests
{
    public class ArenaHudStates : RuntimeUITestFixture
    {
        sealed class AimSurface : IArenaSurface
        {
            public bool blocked;
            public float Height(GroundPoint p)=>0;
            public GroundPoint Move(GroundPoint from,GroundPoint delta)=>from+delta;
            public bool Clear(GroundPoint from,GroundPoint to)=>!blocked;
            public bool Path(GroundPoint from,GroundPoint to,System.Collections.Generic.List<GroundPoint> corners)=>false;
        }

        [Test]
        public void KeyboardTapFindsNearestRivalWhileHoldPreservesCursor()
        {
            var options=LoadAssetAtPath<PracticeCatalog>("Assets/Art/Environment/Arena/DE_PracticeCatalog.asset").settings;
            var map=JsonUtility.FromJson<ArenaMap>(LoadAssetAtPath<TextAsset>("Assets/Art/Environment/Arena/DE_Eclipse_Layout.json").text);
            var surface=new AimSurface();
            var game=new PracticeSession(map,surface,options.climate,options.progression,options.combat,"Zeus",3);
            game.Skip();
            var hero=game.Player;
            hero.position=new GroundPoint(0,0);
            foreach(var unit in game.Units)if(unit!=hero)unit.position=new GroundPoint(50,50);
            Assert.IsNull(PracticeHud.QuickTarget(game,1,0,.2f));
            game.Units[1].position=new GroundPoint(4,0);
            game.Units[2].position=new GroundPoint(2,0);
            Assert.AreSame(game.Units[2],PracticeHud.QuickTarget(game,1,.1,.2f));
            Assert.IsNull(PracticeHud.QuickTarget(game,1,.3,.2f));
            surface.blocked=true;
            Assert.IsNull(PracticeHud.QuickTarget(game,1,.1,.2f));
            surface.blocked=false;
            Assert.IsTrue(game.Cast(hero,1,game.Units[2].position,true));
            Assert.AreEqual(game.Units[2].Id,hero.locked);
        }

        Camera backgroundCamera;
        PracticeHud hud;
        GameObject instance;
        PracticeSession session;
        [UnityTest]
        public IEnumerator ArenaPractice()
        {
            backgroundCamera=new GameObject("Background").AddComponent<Camera>();
            backgroundCamera.clearFlags=CameraClearFlags.SolidColor;
            instance=new GameObject("Test HUD");
            instance.SetActive(false);
            var panel=instance.AddComponent<PanelRenderer>();
            panel.panelSettings=LoadAssetAtPath<PanelSettings>("Assets/Settings/TrainingPanel.asset");
            panel.visualTreeAsset=LoadAssetAtPath<VisualTreeAsset>("Assets/Scripts/Arena/UI/Practice.uxml");
            hud=instance.AddComponent<PracticeHud>();
            hud.catalog=LoadAssetAtPath<PracticeCatalog>("Assets/Art/Environment/Arena/DE_PracticeCatalog.asset");
            var layout=LoadAssetAtPath<TextAsset>("Assets/Art/Environment/Arena/DE_Eclipse_Layout.json");
            var map=JsonUtility.FromJson<ArenaMap>(layout.text);
            var options=hud.catalog.settings;
            hud.Enter+=(id,n)=>{
                session=new PracticeSession(map,new UnitySurface(),options.climate,options.progression,options.combat,id,n);
                hud.Show(session);
            };
            hud.Skip+=()=>{session.Skip();hud.Refresh();};
            hud.Pause+=()=>hud.Show(session,true);
            hud.Resume+=()=>hud.Show(session);
            hud.Exit+=()=>hud.Show(null);
            instance.SetActive(true);
            yield return null;
            SetPanelRenderer(panel);
            simulate.FrameUpdate();
            void Click(string id)
            {
                var button=rootVisualElement.Q<Button>(id);
                var target=button.panel.Pick(button.worldBound.center);
                Assert.That(target==button||button.Contains(target),
                    $"Hit test {id} at {button.worldBound} picked {target?.name} in {hud.Root.worldBound} inside {rootVisualElement.worldBound}");
                simulate.Click(button);
                simulate.FrameUpdate();
            }
            yield return Capture("initial","selection","grid","few");
            Assert.That(hud.Count,Is.EqualTo(11));
            Assert.That(hud.Selection,Is.EqualTo("Zeus"));
            var reached=new System.Collections.Generic.HashSet<string>();
            for(int column=0;column<4;column++)
            {
                for(int row=0;row<4;row++){reached.Add(hud.Selection);hud.StepChoice(0,1);}
                hud.StepChoice(1,0);
            }
            Assert.That(reached.Count,Is.EqualTo(16),"D-pad portrait traversal");
            Assert.That(hud.Selection,Is.EqualTo("Zeus"));
            Click("few");Click("pick-Amaterasu");
            Assert.That(hud.Count,Is.EqualTo(3));
            Assert.That(hud.Selection,Is.EqualTo("Amaterasu"));
            yield return Capture("choose","pick-Amaterasu","champion","enter");
            Click("enter");
            Assert.That(session.Population,Is.EqualTo(4));
            Assert.That(session.Player.Name,Is.EqualTo("Amaterasu"));
            yield return Capture("prepare","skip","health","cast-3");
            Click("map");
            Assert.That(rootVisualElement.Q("map").ClassListContains("expanded"));
            yield return Capture("navigation","map","radar");
            var area=rootVisualElement.Q("practice-legend").worldBound;
            Assert.That(area.xMin>=0&&area.xMax<=hud.Root.worldBound.xMax,"Legend fits the safe width");
            Click("map");
            var stick=rootVisualElement.Q("stick").worldBound.center;
            simulate.MouseDown(stick);
            simulate.MouseMove(stick+Vector2.right*60);
            simulate.FrameUpdate();
            Assert.That(hud.Stick.x,Is.GreaterThan(.95f));
            simulate.MouseUp(stick+Vector2.right*60);
            Assert.That(hud.Stick,Is.EqualTo(Vector2.zero));
            var cast=rootVisualElement.Q("cast-1").worldBound.center;
            int skill=-1;
            Vector2 direction=default;
            hud.ActionReleased+=(i,d)=>{skill=i;direction=d;};
            simulate.DragAndDrop(cast,cast+Vector2.up*80);
            simulate.FrameUpdate();
            Assert.That(skill,Is.EqualTo(1));
            Assert.That(direction.y,Is.LessThan(-.7f));
            simulate.MouseDown(rootVisualElement.Q("cast-0"));
            Assert.That(hud.Attacking);
            simulate.MouseUp(rootVisualElement.Q("cast-0"));
            Assert.That(!hud.Attacking);
            Click("skip");
            Assert.That(session.Clock.Combat,Is.True);
            Assert.That(rootVisualElement.Q("skip").resolvedStyle.display,Is.EqualTo(DisplayStyle.None));
            session.Player.Xp.Grant("test",450);
            session.Player.hp=29;
            session.Player.buffEnd=31;
            session.Player.blessing[3]=48;
            session.Player.ready[3]=7.2;
            session.Player.ground=new Footing{region=2,high=true,speed=1};
            hud.Refresh();
            yield return Capture("combat","hp","time","effects");
            Click("pause");
            Assert.That(hud.Active,Is.False);
            Click("resume");
            Assert.That(hud.Active,Is.True);
            session.Player.hp=0;
            hud.Show(session);
            yield return Capture("defeat","restart","choose","totals");
            Click("restart");
            Assert.That(session.Player.Xp.Experience,Is.Zero);
            Assert.That(session.Clock.Combat,Is.False);
            Click("pause");Click("choose");Click("many");Click("enter");
            Assert.That(session.Population,Is.EqualTo(12));
        }
        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            if(instance)Object.Destroy(instance);
            if(backgroundCamera)Object.Destroy(backgroundCamera.gameObject);
            yield return null;
        }

        IEnumerator Capture(string state, params string[] sized)
        {
            foreach (var (background, color) in new[] { ("dark", new Color(0.06f, 0.06f, 0.06f)), ("light", new Color(0.96f, 0.96f, 0.96f)) })
            {
                backgroundCamera.backgroundColor = color;
                for (var frame = 0; frame < 5; frame++)
                    simulate.FrameUpdate(); // 200 ms each, so USS transitions finish before the capture
                yield return new WaitForEndOfFrame();
                var log = $"[UI check] {state}:";
                foreach (var name in sized)
                {
                    var element = rootVisualElement.Q(name);
                    Assert.That(element, Is.Not.Null, name);
                    Assert.That(element.layout.width > 0 && element.layout.height > 0, $"{name} has no size");
                    log += $" {name} {element.layout.width:0}x{element.layout.height:0}";
                }
                Debug.Log(log);
                var shot = ScreenCapture.CaptureScreenshotAsTexture();
                // 1024 px wide shows layout and color at about half the tokens to review.
                var width = Mathf.Min(1024, shot.width);
                var height = shot.height * width / shot.width;
                var target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
                Graphics.Blit(shot, target);
                RenderTexture.active = target;
                var small = new Texture2D(width, height, TextureFormat.RGB24, false);
                small.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                RenderTexture.active = null;
                RenderTexture.ReleaseTemporary(target);
                Directory.CreateDirectory("Temp/UIStates");
                File.WriteAllBytes($"Temp/UIStates/{state}-{background}.png", small.EncodeToPNG());
                Object.Destroy(shot);
                Object.Destroy(small);
            }
        }
    }
}
#endif

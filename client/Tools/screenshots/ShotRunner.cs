using System.Collections.Generic;
using System.IO;
using DivineEclipse.Menu;
using DivineEclipse.Net;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class ShotRunner : MonoBehaviour
{
    async void Start()
    {
        string outDir = System.Environment.GetEnvironmentVariable("SHOT_DIR");
        Directory.CreateDirectory(outDir);
        try
        {
            var mc = FindFirstObjectByType<MenuController>(); if (mc) mc.enabled = false;
            var doc = FindFirstObjectByType<UIDocument>();
            var rt = new RenderTexture(1600, 720, 24);
            doc.panelSettings.targetTexture = rt;
            await Awaitable.NextFrameAsync();
            for (int i = 0; i < 400; i++) await Awaitable.NextFrameAsync();
            var flow = new Flow(doc.rootVisualElement);
            ServerAddress.Http = "http://localhost:5290";
            await Session.Login("alice");
            var screens = new List<(string, System.Func<MenuScreen>)>
            {
                ("01_splash", () => new SplashScreen()), ("02_server", () => new ServerScreen()), ("03_home", () => new HomeScreen()),
                ("04_stats", () => new StatsScreen()), ("05_rankings", () => new RankingScreen()), ("06_funds", () => new FundsScreen()),
                ("07_shop", () => new ShopScreen()), ("08_settings", () => new SettingsScreen()), ("09_guide", () => new GuideScreen()),
                ("10_armor", () => new LoadoutScreen("m1")), ("11_result", () => new ResultScreen("m1")),
                ("12_nickname", () => new NicknameScreen()), ("13_stake", () => new StakeScreen(false)),
            };
            foreach (var (shotName, make) in screens)
            {
                string name = shotName;
                flow.Go(make());
                if (name == "03_home") { for (int i = 0; i < 30; i++) await Awaitable.NextFrameAsync(); Debug.Log("HOMECHECK " + doc.rootVisualElement.Query<Label>().ToList().Count + " " + string.Join("|", doc.rootVisualElement.Query<Label>().ToList().ConvertAll(l => l.text))); }
                for (int i = 0; i < 90; i++) await Awaitable.NextFrameAsync();
                if (name == "10_armor") { await Save(rt, outDir, name); var btn = doc.rootVisualElement.Query<Button>().Where(b => b.text.StartsWith("Ver")).First(); using (var e = NavigationSubmitEvent.GetPooled()) { e.target = btn; btn.SendEvent(e); } for (int i = 0; i < 30; i++) await Awaitable.NextFrameAsync(); name = "10b_armor_broken"; }
                RenderTexture.active = rt;
                var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tex.Apply();
                File.WriteAllBytes(Path.Combine(outDir, name + ".png"), tex.EncodeToPNG());
                Debug.Log("SHOT " + name);
            }
        }
        catch (System.Exception e) { Debug.LogError("SHOT FAIL " + e); }
        UnityEditor.EditorApplication.Exit(0);
    }

    static async Awaitable Save(RenderTexture rt, string dir, string name)
    {
        RenderTexture.active = rt;
        var t = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); t.Apply();
        File.WriteAllBytes(Path.Combine(dir, name + ".png"), t.EncodeToPNG());
        await Awaitable.NextFrameAsync();
    }
}

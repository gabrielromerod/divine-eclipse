// Compiled only in the disposable StandaloneOSX copy made by probe_player.py.
#if UNITY_STANDALONE_OSX && !UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using DivineEclipse.Experience;
using DivineEclipse.Menu;
using UnityEngine;
using UnityEngine.Rendering;

namespace DivineEclipse.Tools
{
    internal sealed class PlayerProbe : IJournalStore
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            MenuController.BeforeBoot = player =>
            {
                var probe = new PlayerProbe();
                Application.runInBackground = true;
                Application.logMessageReceived += probe.Report;
                player.Options.temporary = true;
                // Use an actual saved quality switch before entering the match.
                player.Options.quality = "Mobile";
                player.Options.Apply();
                Application.targetFrameRate = -1;
                player.StartSession(new MockBackend(probe, latency: 0), true, true);
                player.StartCoroutine(probe.Measure(player));
                return true;
            };
        }

        public Account Read(string wallet) => new Account {
            wallet = wallet, name = "Aster", avatar = "Zeus", country = "PE", tutorial = true
        };
        public void Save(Account account) { }

        readonly List<string> frames = new List<string>(512) {
            "stage,frame,elapsedMs,frameMs,progress,placed,total,ready"
        };
        int errors;
        void Report(string text, string trace, LogType type)
        {
            if (type == LogType.Exception || type == LogType.Error || type == LogType.Assert)
            {
                errors++;
                Application.Quit(2);
            }
        }
        static void Done(Task task)
        {
            if (!task.IsCompleted) throw new InvalidOperationException("Expected a zero-latency test response");
            task.GetAwaiter().GetResult();
        }
        static double Now => Time.realtimeSinceStartupAsDouble;
        IEnumerator Measure(MenuController host)
        {
            var app = host.App;
            var ui = host.ScreenUI;
            var eof = new WaitForEndOfFrame();
            string output = Environment.GetEnvironmentVariable("JOURNEY_PROBE");
            if (string.IsNullOrEmpty(output)) { Application.Quit(1); yield break; }
            Done(app.Boot(false));
            app.Play();
            app.Accept();
            Done(app.SignIn("aster"));
            Done(app.OpenWallet());
            Done(app.Grant());
            for (int i = 0; i < 12; i++) yield return eof;
            var pipeline = GraphicsSettings.currentRenderPipeline;
            if (!pipeline || pipeline.name != "Mobile_RPAsset" || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
                throw new InvalidOperationException("The Mobile preset and a real graphics device are required");
            string details = Application.unityVersion+" | "+pipeline.name+" | "+SystemInfo.graphicsDeviceType+
                " | "+SystemInfo.graphicsDeviceName+" | "+Screen.width+"x"+Screen.height;
            double start = Now, previous = start;
            void Record(string phase, int index)
            {
                double t = Now;
                frames.Add(FormattableString.Invariant(
                    $"{phase},{index},{(t-start)*1000:F3},{(t-previous)*1000:F3},{ui.LoadPortion:F4},{ui.Placed},{ui.FieldTotal},{ui.ArenaReady}"));
                previous = t;
            }
            Debug.Log($"Probe | {details} | {app.Flow.Here} {app.Flow.State} | {app.Flow.Message}");
            void Check(bool passed, string step)
            {
                if (passed) return;
                File.WriteAllLines(output+".partial.csv", frames);
                var screen = ScreenCapture.CaptureScreenshotAsTexture();
                if (screen) File.WriteAllBytes(output+".partial.jpg", screen.EncodeToJPG(92));
                throw new InvalidOperationException(
                    $"Probe {step}: {app.Flow.Here}, {app.Flow.State}, {app.Flow.Message}, {ui.LoadPortion}, {Now-start:F2}s");
            }
            Check(app.Flow.Here==Page.Wallet && app.Account.balance>=app.Rules.ticket, "wallet");
            start = previous = Now;
            app.OpenStake();
            for (int i = 0; !host.Staged && Now-start < 30; i++) { yield return eof; Record("preload", i); }
            Check(host.Staged, "stage arena");
            app.PreviewStake(3000000);
            Done(app.Join(true));
            Done(app.OpenDraft());
            Done(app.Choose("Zeus"));
            Done(app.Pay());
            if (!app.Paid) throw new InvalidOperationException("No mock payment");
            for (int i = 0; i < 5; i++) yield return eof;
            start = previous = Now;
            app.EnterArena();
            for (int i = 0; app.Flow.Here == Page.Loading && Now-start < 30; i++) { yield return eof; Record("handoff", i); }
            Check(app.Flow.Here == Page.Match && host.ArenaView && host.ArenaView.Running, "enter field");
            start = previous = Now;
            for (int i = 0; i < 300; i++) { yield return eof; Record("field", i); }
            File.WriteAllLines(output+".csv", frames);
            int capture = 0;
            foreach (string tier in new[] { "Mobile", "Web", "Desktop", "Mobile" })
            {
                host.Options.quality = tier;
                host.Options.Apply();
                for (int i = 0; i < 12; i++) yield return eof;
                if (!GraphicsSettings.currentRenderPipeline || GraphicsSettings.currentRenderPipeline.name != tier + "_RPAsset")
                    throw new InvalidOperationException("Preset did not activate: " + tier);
                var still = ScreenCapture.CaptureScreenshotAsTexture();
                if (!still) throw new InvalidOperationException("A drawable player window is required");
                var filename = output+"-"+(capture++ == 3 ? "return" : tier)+".jpg";
                File.WriteAllBytes(filename, still.EncodeToJPG(92));
                UnityEngine.Object.Destroy(still);
            }
            bool ok = errors == 0 && app.Flow.Here == Page.Match && host.ArenaView.Running;
            File.WriteAllText(output+".txt", details+"\nErrors "+errors+"\n"+(ok?"PASS":"FAIL")+"\n");
            Application.Quit(ok ? 0 : 1);
        }
    }
}
#endif

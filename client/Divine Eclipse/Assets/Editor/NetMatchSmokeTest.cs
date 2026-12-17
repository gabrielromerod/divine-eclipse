using DivineEclipse.Arena;
using DivineEclipse.Match;
using DivineEclipse.Net;
using DivineEclipse.Visuals;
using UnityEditor;
using UnityEngine;

namespace DivineEclipse.Tools
{
    /// <summary>Plays a bot match through the real arena scene and checks the mirror follows the server.</summary>
    public static class NetMatchSmokeTest
    {
        static double startedAt;
        static GroundPoint before, botBefore;
        static bool moved;
        static int lastTick = -1;

        public static async void Run()
        {
            ServerAddress.Http = "localhost:5199";
            await Session.Login("play" + System.DateTime.Now.Ticks % 100000);
            await Calls.Faucet();
            var queued = await Calls.Queue(3 * Usdc.PerUsdc, true);
            var intent = await Calls.PaymentIntent(queued.matchId);
            await Calls.PaymentConfirm(queued.matchId, intent.reference);
            var match = await Calls.Match(queued.matchId);
            EditorSettings.enterPlayModeOptionsEnabled = true;
            EditorSettings.enterPlayModeOptions = EnterPlayModeOptions.DisableDomainReload | EnterPlayModeOptions.DisableSceneReload;
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.EnteredPlayMode) return;
                startedAt = EditorApplication.timeSinceStartup;
                MatchHandoff.Enter(queued.matchId, match.players);
                EditorApplication.update += Watch;
            };
            EditorApplication.EnterPlaymode();
        }

        static void Watch()
        {
            var view = Object.FindFirstObjectByType<PracticeView>();
            double t = EditorApplication.timeSinceStartup - startedAt;
            if (view == null || view.Link == null || view.Session == null) { if (t > 40) Finish("FAIL no link after 40s"); return; }
            var units = view.Session.Units;
            if ((int)(t * 2) != lastTick) { lastTick = (int)(t * 2); var lk = (DivineEclipse.Match.MatchLink)view.Link; Debug.Log("SMOKE tick t=" + t.ToString("0.0") + " frames=" + lk.Frames + " " + lk.Problem + " fps=" + (1f / Time.unscaledDeltaTime).ToString("0")); }
            if (!moved && t > 8)
            {
                before = units[0].position; botBefore = units[1].position;
                // Stop the view's own per-frame input so the test alone drives the champion.
                view.enabled = false;
                moved = true;
                startedAt = EditorApplication.timeSinceStartup;
                Debug.Log("SMOKE steering from " + before.x + "," + before.z);
                return;
            }
            if (moved) { view.Link.Steer(new GroundPoint(1, 0)); view.Link.Advance(Time.unscaledDeltaTime); }
            if (moved && t > 6)
            {
                float mine = before.Distance(units[0].position), bot = botBefore.Distance(units[1].position);
                var l = (DivineEclipse.Match.MatchLink)view.Link; Debug.Log("SMOKE problem=" + l.Problem + " serverSeconds=" + l.ServerSeconds + " fps=" + 1f / Time.unscaledDeltaTime);
                Debug.Log("SMOKE frames " + l.Frames + " goalpos " + units[0].position.x);
                Debug.Log("SMOKE markers " + view.Session.Markers.Count);
                Debug.Log($"SMOKE moved me={mine:0.0} bot={bot:0.0} hp={units[0].hp} champion={units[0].Name} clock={view.Session.Clock.MatchSeconds:0}");
                Finish(mine > 3 ? "OK" : "FAIL player did not move");
            }
        }

        static void Finish(string result)
        {
            EditorApplication.update -= Watch;
            Debug.Log("SMOKE RESULT " + result);
            EditorApplication.Exit(result == "OK" ? 0 : 1);
        }
    }
}

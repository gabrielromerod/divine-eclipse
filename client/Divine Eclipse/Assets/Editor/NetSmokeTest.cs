using DivineEclipse.Net;
using UnityEditor;
using UnityEngine;

namespace DivineEclipse.Tools
{
    /// <summary>Runs the menu's whole server flow headless: login, test USDC, bot match, payment.</summary>
    public static class NetSmokeTest
    {
        public static async void Run()
        {
            int code = 0;
            try
            {
                ServerAddress.Http = "localhost:5199";
                Debug.Log("SMOKE config " + (await Calls.Config()).rulesVersion);
                await Session.Login("smoke" + System.DateTime.Now.Ticks % 100000);
                await Calls.Faucet();
                Debug.Log("SMOKE me " + (await Calls.Me()).balance);
                var queued = await Calls.Queue(3 * Usdc.PerUsdc, true);
                Debug.Log("SMOKE queue " + queued.status + " " + queued.matchId);
                var intent = await Calls.PaymentIntent(queued.matchId);
                Debug.Log("SMOKE intent " + intent.amount);
                Debug.Log("SMOKE pay " + (await Calls.PaymentConfirm(queued.matchId, intent.reference)).state);
                var match = await Calls.Match(queued.matchId);
                Debug.Log("SMOKE match " + match.state + " players=" + match.players.Length + " " + match.players[0].champion);
            }
            catch (System.Exception error) { Debug.Log("SMOKE FAIL " + error); code = 1; }
            EditorApplication.Exit(code);
        }
    }
}

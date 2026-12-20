using System;
using System.Collections.Generic;
using System.Text;
using Solana.Unity.SDK;
using Solana.Unity.Wallet;
using UnityEngine;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Chain.Diagnostics
{
    /// <summary>
    /// TEST TOOL, not part of the game. A bare screen that connects Phantom, signs a text and disconnects,
    /// showing every result so a failure can be traced. It is only built into the separate Phantom Check APK
    /// (Editor menu: Divine Eclipse > Build Phantom Check APK). It uses the game's own WalletHost.Create() adapter.
    /// Never logs signatures or any secret; public addresses are fine.
    /// </summary>
    public sealed class PhantomCheck : MonoBehaviour
    {
        const string Tag = "[PhantomCheck] ";
        readonly List<string> lines = new List<string>();
        Vector2 scroll;
        bool busy;
#if !UNITY_IOS || UNITY_EDITOR
        SolanaWalletAdapter adapter;
#endif

        void Start()
        {
            Log("app " + Application.version + " | " + SystemInfo.operatingSystem + " | " + SystemInfo.deviceModel);
            Log("platform " + Application.platform + (Application.platform == RuntimePlatform.Android ? "" : " (Phantom needs a phone)"));
        }

        void Log(string text)
        {
            lines.Add(DateTime.UtcNow.ToString("HH:mm:ss") + "  " + text);
            Debug.Log(Tag + text);
            scroll.y = float.MaxValue;
        }

        async void Connect()
        {
            if (busy) return;
            busy = true;
            try
            {
                Log("Connect: starting");
#if !UNITY_IOS || UNITY_EDITOR
                adapter = WalletHost.Create();
                Log("cluster " + Web3.Instance.rpcCluster + (Web3.Instance.rpcCluster == RpcCluster.DevNet ? "" : "  <-- NOT Devnet"));
                if (adapter.RpcCluster != RpcCluster.DevNet) { Log("Wrong network"); busy = false; return; }
                var account = await adapter.Login();
#else
                Account account = null;
                Log("iOS uses deep links; this check covers Android only");
#endif
                Log(account == null ? "Connect: returned no account" : "Connected to test account");
            }
            catch (Exception e) { Log("Connect FAILED: " + e.GetType().Name); }
            busy = false;
        }

        async void Sign()
        {
            if (busy) return;
            busy = true;
            try
            {
#if !UNITY_IOS || UNITY_EDITOR
                if (adapter == null || adapter.Account == null) { Log("Sign: connect first"); busy = false; return; }
                byte[] message = Encoding.UTF8.GetBytes("Divine Eclipse Phantom check " + DateTime.UtcNow.ToString("o"));
                Log("Sign: asking Phantom to sign " + message.Length + " bytes");
                byte[] result = await adapter.SignMessage(message);
                Log("Sign: " + result.Length + " bytes returned (a bare signature is 64)");
                if (result.Length < 64) { Log("Verify: too short to hold a signature"); busy = false; return; }
                byte[] signature = new byte[64];
                Array.Copy(result, result.Length - 64, signature, 0, 64);
                bool ok = adapter.Account.PublicKey.Verify(message, signature);
                Log("Verify last 64 bytes: " + (ok ? "PASSED" : "FAILED"));
#endif
            }
            catch (Exception e) { Log("Sign FAILED: " + e.GetType().Name); }
            busy = false;
        }

        void Disconnect()
        {
            try
            {
#if !UNITY_IOS || UNITY_EDITOR
                adapter?.Logout();
                adapter = null;
#endif
                Log("Disconnect: done");
            }
            catch (Exception e) { Log("Disconnect FAILED: " + e.GetType().Name); }
        }

        void OnGUI()
        {
            float s = Screen.width / 540f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1));
            float w = Screen.width / s, h = Screen.height / s;
            var button = new GUIStyle(GUI.skin.button) { fontSize = 28 };
            var label = new GUIStyle(GUI.skin.label) { fontSize = 20, wordWrap = true };
            GUILayout.BeginArea(new Rect(16, 48, w - 32, h - 64));
            GUILayout.Label(busy ? T("diagnostic.wait") : T("diagnostic.title"), new GUIStyle(label) { fontSize = 30 });
            if (GUILayout.Button(T("diagnostic.connect"), button, GUILayout.Height(90))) Connect();
            if (GUILayout.Button(T("diagnostic.sign"), button, GUILayout.Height(90))) Sign();
            if (GUILayout.Button(T("diagnostic.disconnect"), button, GUILayout.Height(90))) Disconnect();
            scroll = GUILayout.BeginScrollView(scroll);
            foreach (var line in lines) GUILayout.Label(line, label);
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}

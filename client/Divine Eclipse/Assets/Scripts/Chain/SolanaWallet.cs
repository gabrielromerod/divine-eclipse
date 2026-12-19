using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Solana.Unity.SDK;
using Solana.Unity.Wallet;
using Solana.Unity.Wallet.Utilities;
using UnityEngine;

namespace DivineEclipse.Chain
{
    /// <summary>
    /// The player's own Solana wallet, held by a wallet app such as Phantom. The private key never
    /// reaches this game: it only receives the public address and asks the app to sign. Devnet only.
    /// </summary>
    public static class SolanaWallet
    {
        const int ConnectSeconds = 90;

        public static bool Connected => Web3.Account != null;
        public static string Address => Web3.Account?.PublicKey.Key;
        /// <summary>True when the wallet is a phone app such as Phantom: the app holds the key and asks the player to approve every signature.</summary>
        public static bool External => Web3.Wallet is SolanaWalletAdapter;

        /// <summary>Phantom connects through Android's Mobile Wallet Adapter or iOS deep links, so it needs a phone.</summary>
        public static bool PhoneAppsAvailable =>
            Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer;

        /// <summary>Connects the player's own wallet app (Phantom, Solflare). The game only gets the public address.</summary>
        public static async Awaitable ConnectPhoneApp()
        {
            if (!PhoneAppsAvailable)
                throw new InvalidOperationException("PHONE_REQUIRED");
            WalletHost.Ensure();
            Debug.Log("[Wallet] asking the wallet app to connect");
            var login = Web3.Instance.LoginWalletAdapter();
            if (await Task.WhenAny(login, Task.Delay(ConnectSeconds * 1000)) != login)
                throw new InvalidOperationException("WALLET_TIMEOUT");
            if (login.IsFaulted) throw new InvalidOperationException("WALLET_CONNECT", login.Exception);
            if (login.Result == null)
                throw new InvalidOperationException("WALLET_CONNECT");
            Debug.Log("[Wallet] connected " + login.Result.PublicKey.Key);
            ReturnToGame();
        }

        /// <summary>
        /// Brings the game back in front of the wallet app after it answers. Phantom normally closes itself
        /// when the approval is done; this covers the case where it stays on top. On Android 10 and later the
        /// system can refuse to start an activity from the background, so this is a best effort and never throws.
        /// iOS returns through the URL scheme in <see cref="WalletHost.ReturnScheme"/>, which the SDK handles.
        /// </summary>
        public static void ReturnToGame()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                const int NewTask = 0x10000000, ReorderToFront = 0x00020000, SingleTop = 0x20000000;
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var packages = activity.Call<AndroidJavaObject>("getPackageManager");
                using var intent = packages.Call<AndroidJavaObject>("getLaunchIntentForPackage", activity.Call<string>("getPackageName"));
                if (intent == null) return;
                intent.Call<AndroidJavaObject>("addFlags", NewTask | ReorderToFront | SingleTop);
                activity.Call("startActivity", intent);
                Debug.Log("[Wallet] asked Android to bring the game to the front");
            }
            catch (Exception e)
            {
                Debug.LogWarning("[Wallet] could not bring the game to the front: " + e.Message);
            }
#endif
        }

        public static void Disconnect() => Web3.Instance?.Logout();

        /// <summary>Signs the exact text with the wallet's key and returns the signature in base58.</summary>
        public static async Awaitable<string> Sign(string message)
        {
            byte[] signature = await Web3.Wallet.SignMessage(Encoding.UTF8.GetBytes(message));
            ReturnToGame();
            return Encoders.Base58.EncodeData(signature);
        }
    }
}

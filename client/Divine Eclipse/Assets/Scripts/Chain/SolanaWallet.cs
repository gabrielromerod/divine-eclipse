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
                throw new Exception("Phantom se conecta desde el celular (Android o iOS).");
            WalletHost.Ensure();
            Debug.Log("[Wallet] asking the wallet app to connect");
            var login = Web3.Instance.LoginWalletAdapter();
            if (await Task.WhenAny(login, Task.Delay(ConnectSeconds * 1000)) != login)
                throw new Exception("Phantom no respondió. Ábrela, activa Devnet y vuelve a intentarlo.");
            if (login.IsFaulted) { Debug.LogError("[Wallet] connect failed: " + login.Exception); throw new Exception("No se pudo abrir la billetera: " + login.Exception?.GetBaseException().Message); }
            if (login.Result == null)
                throw new Exception("No se pudo conectar con tu billetera. Abre Phantom, ponla en modo Devnet y vuelve a intentarlo.");
            Debug.Log("[Wallet] connected " + login.Result.PublicKey.Key);
        }

        public static void Disconnect() => Web3.Instance?.Logout();

        /// <summary>Signs the exact text with the wallet's key and returns the signature in base58.</summary>
        public static async Awaitable<string> Sign(string message)
        {
            byte[] signature = await Web3.Wallet.SignMessage(Encoding.UTF8.GetBytes(message));
            return Encoders.Base58.EncodeData(signature);
        }
    }
}

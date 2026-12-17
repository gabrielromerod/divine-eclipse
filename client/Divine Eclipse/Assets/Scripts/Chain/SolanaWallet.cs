using System;
using System.Linq;
using System.Text;
using Solana.Unity.SDK;
using Solana.Unity.Wallet;
using Solana.Unity.Wallet.Utilities;
using UnityEngine;

namespace DivineEclipse.Chain
{
    /// <summary>
    /// The player's own Solana wallet, kept on this device and encrypted with a local password. The
    /// private key never leaves it: the game only asks it to sign. Everything here runs on Devnet.
    /// A saved wallet is never replaced by accident: create and import refuse while one exists.
    /// </summary>
    public static class SolanaWallet
    {
        const string KeystoreKey = "EncryptedKeystore";

        public static bool Connected => Web3.Account != null;
        public static string Address => Web3.Account?.PublicKey.Key;
        /// <summary>True when the wallet is a phone app such as Phantom: the app holds the key and asks the player to approve every signature.</summary>
        public static bool External => Web3.Wallet is SolanaWalletAdapter;

        /// <summary>Phantom connects through Android's Mobile Wallet Adapter or iOS deep links, so it needs a phone.</summary>
        public static bool PhoneAppsAvailable =>
            Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer;

        public static bool HasSavedWallet => PlayerPrefs.HasKey(KeystoreKey);

        /// <summary>The 12-word recovery phrase of the connected wallet. Show it only when the player asks or right after creating it.</summary>
        public static string RecoveryPhrase => Web3.Wallet?.Mnemonic?.ToString() ?? "";

        public static async Awaitable Unlock(string password)
        {
            Check(password);
            if (!HasSavedWallet) throw new Exception("No hay una billetera guardada en este equipo.");
            WalletHost.Ensure();
            if (await Web3.Instance.LoginInGameWallet(password) == null)
                throw new Exception("Contraseña incorrecta para la billetera guardada en este equipo.");
        }

        /// <summary>Connects the player's own wallet app (Phantom, Solflare). The game only gets the public address.</summary>
        public static async Awaitable ConnectPhoneApp()
        {
            if (!PhoneAppsAvailable)
                throw new Exception("Phantom se conecta desde el celular (Android o iOS). En la computadora usa la billetera de pruebas.");
            WalletHost.Ensure();
            if (await Web3.Instance.LoginWalletAdapter() == null)
                throw new Exception("No se pudo conectar con tu billetera. Abre Phantom, ponla en modo Devnet y vuelve a intentarlo.");
        }

        /// <summary>Creates a new wallet and returns its recovery phrase.</summary>
        public static async Awaitable<string> Create(string password)
        {
            Check(password);
            NoSavedWallet();
            WalletHost.Ensure();
            if (await Web3.Instance.CreateAccount(null, password) == null) throw new Exception("No se pudo crear la billetera.");
            return RecoveryPhrase;
        }

        /// <summary>Restores a wallet from its 12-word phrase, for example to use the same wallet on another computer.</summary>
        public static async Awaitable Import(string phrase, string password)
        {
            Check(password);
            NoSavedWallet();
            string clean = string.Join(" ", (phrase ?? "").Split((char[])null, StringSplitOptions.RemoveEmptyEntries)).ToLowerInvariant();
            if (clean.Split(' ').Length != 12) throw new Exception("La frase de recuperación tiene 12 palabras.");
            WalletHost.Ensure();
            Account account;
            try { account = await Web3.Instance.CreateAccount(clean, password); }
            catch (Exception) { throw new Exception("Esa frase de recuperación no es válida."); }
            if (account == null) throw new Exception("No se pudo restaurar la billetera.");
        }

        public static void Disconnect() => Web3.Instance?.Logout();

        /// <summary>Removes the saved wallet from this computer. Only the recovery phrase can bring it back.</summary>
        public static void Forget()
        {
            Disconnect();
            PlayerPrefs.DeleteKey(KeystoreKey);
            PlayerPrefs.Save();
        }

        /// <summary>Signs the exact text with the wallet's key and returns the signature in base58.</summary>
        public static async Awaitable<string> Sign(string message)
        {
            byte[] signature = await Web3.Wallet.SignMessage(Encoding.UTF8.GetBytes(message));
            return Encoders.Base58.EncodeData(signature);
        }

        static void Check(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 6)
                throw new Exception("La contraseña local necesita al menos 6 caracteres.");
        }

        static void NoSavedWallet()
        {
            if (HasSavedWallet) throw new Exception("Ya hay una billetera guardada en este equipo. Desbloquéala, o elige usar otra billetera.");
        }
    }
}

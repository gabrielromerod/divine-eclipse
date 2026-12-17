using UnityEngine;

namespace DivineEclipse.Net
{
    /// <summary>
    /// The signed-in player. Only simulated identities are saved as development names.
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public static partial class Session
    {
        const string WalletKey = "divine.wallet";
        public static string Wallet { get; private set; }
        /// <summary>True when the player signed in with a real Solana wallet instead of the simulated one.</summary>
        public static bool RealWallet { get; private set; }
        /// <summary>The match the player just left the arena from; the menu shows its result once.</summary>
        public static string PendingResult;
        public static bool SignedIn => !string.IsNullOrEmpty(Api.Token);
        public static string LastWallet => PlayerPrefs.GetString(WalletKey, "");

        public static async Awaitable Login(string wallet)
        {
            wallet = wallet.Trim().ToLowerInvariant();
            if (wallet.Length < 3) throw new ApiException("BAD_REQUEST", "BAD_REQUEST");
            Api.Token = null;
            RealWallet = false;
            var challenge = await Api.Post<ChallengeReply>("/auth/challenge", "{\"wallet\":\"" + wallet + "\"}");
            string json = "{\"wallet\":\"" + wallet + "\",\"challenge\":\"" + challenge.challenge +
                          "\",\"signature\":\"" + Sign(wallet, challenge.challenge) + "\"}";
            Accept(wallet,(await Api.Post<TokenReply>("/auth/verify", json)).token);
        }

        internal static void Accept(string wallet,string token,bool external=false)
        {
            Api.Token = token;
            Wallet = wallet;
            RealWallet = external;
            if(!external)PlayerPrefs.SetString(WalletKey, wallet);
        }

        public static void Logout()
        {
            Api.Token = null;
            Wallet = null;
            PendingResult = null;
            if (RealWallet) Chain.SolanaWallet.Disconnect();
            RealWallet = false;
        }

        static string Sign(string wallet, string message) => "dev:" + wallet + ":" + message;
    }
}

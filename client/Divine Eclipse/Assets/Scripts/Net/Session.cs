using UnityEngine;

namespace DivineEclipse.Net
{
    /// <summary>
    /// The signed-in player. With the simulated wallet the signature is a development string; the
    /// real wallet will replace only <see cref="Sign"/>.
    /// </summary>
    public static class Session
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
            if (wallet.Length < 3) throw new ApiException("BAD_REQUEST", "El nombre necesita al menos 3 letras.");
            Api.Token = null;
            RealWallet = false;
            var challenge = await Api.Post<ChallengeReply>("/auth/challenge", "{\"wallet\":\"" + wallet + "\"}");
            string json = "{\"wallet\":\"" + wallet + "\",\"challenge\":\"" + challenge.challenge +
                          "\",\"signature\":\"" + Sign(wallet, challenge.challenge) + "\"}";
            Api.Token = (await Api.Post<TokenReply>("/auth/verify", json)).token;
            Wallet = wallet;
            PlayerPrefs.SetString(WalletKey, wallet);
        }

        /// <summary>Signs in with the Solana wallet that is already unlocked: the server's challenge is signed with its key.</summary>
        public static async Awaitable LoginWithSolana()
        {
            if (!Chain.SolanaWallet.Connected) throw new ApiException("UNAUTHORIZED", "Conecta tu billetera primero.");
            string wallet = Chain.SolanaWallet.Address;
            Api.Token = null;
            var challenge = await Api.Post<ChallengeReply>("/auth/challenge", "{\"wallet\":\"" + wallet + "\"}");
            string signature = await Chain.SolanaWallet.Sign(challenge.challenge);
            string json = "{\"wallet\":\"" + wallet + "\",\"challenge\":\"" + challenge.challenge + "\",\"signature\":\"" + signature + "\"}";
            Api.Token = (await Api.Post<TokenReply>("/auth/verify", json)).token;
            Wallet = wallet;
            RealWallet = true;
        }

        public static void Logout()
        {
            Api.Token = null;
            Wallet = null;
            if (RealWallet) Chain.SolanaWallet.Disconnect();
            RealWallet = false;
        }

        static string Sign(string wallet, string message) => "dev:" + wallet + ":" + message;
    }
}

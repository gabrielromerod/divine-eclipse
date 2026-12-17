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
        public static bool SignedIn => !string.IsNullOrEmpty(Api.Token);
        public static string LastWallet => PlayerPrefs.GetString(WalletKey, "");

        public static async Awaitable Login(string wallet)
        {
            wallet = wallet.Trim().ToLowerInvariant();
            if (wallet.Length < 3) throw new ApiException("BAD_REQUEST", "El nombre necesita al menos 3 letras.");
            Api.Token = null;
            var challenge = await Api.Post<ChallengeReply>("/auth/challenge", "{\"wallet\":\"" + wallet + "\"}");
            string json = "{\"wallet\":\"" + wallet + "\",\"challenge\":\"" + challenge.challenge +
                          "\",\"signature\":\"" + Sign(wallet, challenge.challenge) + "\"}";
            Api.Token = (await Api.Post<TokenReply>("/auth/verify", json)).token;
            Wallet = wallet;
            PlayerPrefs.SetString(WalletKey, wallet);
        }

        public static void Logout()
        {
            Api.Token = null;
            Wallet = null;
        }

        static string Sign(string wallet, string message) => "dev:" + wallet + ":" + message;
    }
}

using UnityEngine;

namespace DivineEclipse.Net
{
    /// <summary>One method per server endpoint the menus use.</summary>
    public static class Calls
    {
        public static Awaitable<ConfigReply> Config() => Api.Get<ConfigReply>("/config");

        /// <summary>The server sends a bare list, which Unity's parser cannot read, so it is wrapped first.</summary>
        public static async Awaitable<PantheonRow[]> Rankings() =>
            JsonUtility.FromJson<PantheonList>("{\"rows\":" + await Api.Get<string>("/rankings/pantheons") + "}").rows;

        public static Awaitable<ChampionsReply> Champions(string id) => Api.Get<ChampionsReply>("/matches/" + id + "/champions");

        public static Awaitable<ChampionsReply> Pick(string id, string champion) =>
            Api.Post<ChampionsReply>("/matches/" + id + "/pick", "{\"champion\":\"" + champion + "\"}");

        public static async Awaitable<CountryRow[]> Countries() =>
            JsonUtility.FromJson<CountryList>("{\"rows\":" + await Api.Get<string>("/countries") + "}").rows;

        public static Awaitable<ProfileReply> SaveProfile(string name, string country) =>
            Api.Put<ProfileReply>("/me/profile", "{\"name\":\"" + name.Replace("\"", "") + "\",\"country\":\"" + country + "\"}");

        public static async Awaitable<ShopRow[]> Shop() =>
            JsonUtility.FromJson<ShopList>("{\"rows\":" + await Api.Get<string>("/shop") + "}").rows;

        public static Awaitable<MeReply> Me() => Api.Get<MeReply>("/me");

        public static Awaitable<FaucetReply> Faucet() => Api.Post<FaucetReply>("/me/faucet");

        public static Awaitable<QuoteReply> Quote(long stake) => Api.Get<QuoteReply>("/stake-quote?amount=" + stake);

        public static Awaitable<QueueReply> Queue(long stake, bool fillBots) =>
            Api.Post<QueueReply>("/queue", "{\"stake\":" + stake + ",\"fillBots\":" + (fillBots ? "true" : "false") + "}");

        public static Awaitable<QueueReply> LeaveQueue() => Api.Delete<QueueReply>("/queue");

        public static Awaitable<QueueReply> Leave(string id) => Api.Post<QueueReply>("/matches/" + id + "/leave");

        public static Awaitable<MatchReply> Match(string id) => Api.Get<MatchReply>("/matches/" + id);

        public static Awaitable<IntentReply> PaymentIntent(string id) =>
            Api.Post<IntentReply>("/matches/" + id + "/payment-intent");

        /// <summary>Confirms the payment. The simulated wallet signs the reference with a fixed prefix.</summary>
        public static Awaitable<PayReply> PaymentConfirm(string id, string reference) => ConfirmWith(id, "sim:" + reference);

        /// <summary>Confirms a payment with the signature of a real Solana transaction.</summary>
        public static Awaitable<PayReply> ConfirmWith(string id, string signature) =>
            Api.Post<PayReply>("/matches/" + id + "/payment-confirm", "{\"signature\":\"" + signature + "\"}");
    }
}

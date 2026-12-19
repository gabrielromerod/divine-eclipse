using UnityEngine;
using Newtonsoft.Json.Linq;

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

        public static Awaitable<ArmorReply> Armor(string id) => Api.Get<ArmorReply>("/matches/" + id + "/armor");

        public static Awaitable<ArmorReply> SetLoadout(string id, long[] pieces) =>
            Api.Post<ArmorReply>("/matches/" + id + "/loadout", "{\"pieces\":[" + string.Join(",", pieces) + "]}");

        public static Awaitable<ChampionsReply> Pick(string id, string champion) =>
            Api.Post<ChampionsReply>("/matches/" + id + "/pick", "{\"champion\":\"" + champion + "\"}");

        public static async Awaitable<CountryRow[]> Countries() =>
            JsonUtility.FromJson<CountryList>("{\"rows\":" + await Api.Get<string>("/countries") + "}").rows;

        public static Awaitable<ProfileReply> SaveProfile(string name, string country) =>
            Api.Put<ProfileReply>("/me/profile",new JObject { ["name"]=name,["country"]=country }.ToString());

        public static async Awaitable<ShopRow[]> Shop() =>
            JsonUtility.FromJson<ShopList>("{\"rows\":" + await Api.Get<string>("/shop") + "}").rows;

        public static Awaitable<ResultReply> Result(string id) => Api.Get<ResultReply>("/matches/" + id + "/result");

        public static Awaitable<StatsReply> Stats() => Api.Get<StatsReply>("/me/stats");

        public static async Awaitable<LeaderRow[]> Leaders() =>
            JsonUtility.FromJson<LeaderList>("{\"rows\":" + await Api.Get<string>("/rankings/players") + "}").rows;

        public static async Awaitable<CountryTop[]> CountryTops() =>
            JsonUtility.FromJson<CountryTopList>("{\"rows\":" + await Api.Get<string>("/rankings/countries") + "}").rows;

        public static async Awaitable<PlateList> Plates() =>
            JsonUtility.FromJson<PlateList>("{\"rows\":" + await Api.Get<string>("/catalog/plates") + "}");

        public static Awaitable<MeReply> Me() => Api.Get<MeReply>("/me");

        public static Awaitable<FaucetReply> Faucet() => Api.Post<FaucetReply>("/me/faucet");

        public static Awaitable<QuoteReply> Quote(long stake) => Api.Get<QuoteReply>("/stake-quote?amount=" + stake);

        public static Awaitable<QueueReply> Queue(long stake,bool fillBots,string mode="simulated",string difficulty="normal",long[] pieces=null) =>
            Api.Post<QueueReply>("/queue",new JObject{["stake"]=stake,["fillBots"]=fillBots,
                ["mode"]=mode,["difficulty"]=difficulty,["pieces"]=pieces==null?null:JArray.FromObject(pieces)}.ToString());

        public static Awaitable<ProofReply> Proof(string id) =>
            Api.Get<ProofReply>("/matches/"+System.Uri.EscapeDataString(id)+"/proof");

        public static Awaitable<QueueReply> LeaveQueue() => Api.Delete<QueueReply>("/queue");

        public static Awaitable<QueueReply> Leave(string id, DepartureReview review) =>
            Api.Post<QueueReply>("/matches/" + System.Uri.EscapeDataString(id) + "/leave-reviewed", JsonUtility.ToJson(review));

        public static Awaitable<MatchReply> Match(string id) => Api.Get<MatchReply>("/matches/" + id);

        // JsonUtility materializes an empty ChainInfo even for JSON null.
        // Preserve the wire distinction between simulated and wallet payments.
        public static IntentReply ParseIntent(string json) =>
            Newtonsoft.Json.JsonConvert.DeserializeObject<IntentReply>(json);

        public static async Awaitable<IntentReply> PaymentIntent(string id) =>
            ParseIntent(await Api.Post<string>("/matches/" + id + "/payment-intent"));

        /// <summary>Confirms the payment. The simulated wallet signs the reference with a fixed prefix.</summary>
        public static Awaitable<PayReply> PaymentConfirm(string id, string reference) => ConfirmWith(id, "sim:" + reference);

        /// <summary>Confirms a payment with the signature of a real Solana transaction.</summary>
        public static Awaitable<PayReply> ConfirmWith(string id, string signature) =>
            Api.Post<PayReply>("/matches/" + id + "/payment-confirm", new JObject { ["signature"]=signature }.ToString());
    }
}

using System.Linq;
using System.Text.Json;
using Divine.Core;

namespace Divine.Solana
{
    /// <summary>
    /// Confirms a ticket payment in SOL by reading the transaction's own balance changes: the treasury's
    /// balance must rise by exactly the amount (in lamports) and the payer's must fall by that amount, plus
    /// the network fee when the payer also paid it. Nothing the client says is trusted except the signature
    /// that names the transaction.
    /// </summary>
    public sealed class SolanaChainPayments : IChainPayments
    {
        private readonly ISolanaRpc _rpc;

        public SolanaChainPayments(ISolanaRpc rpc, string treasury, string cluster)
        {
            _rpc = rpc; Treasury = treasury; Cluster = cluster;
        }

        public string Treasury { get; }
        public string Cluster { get; }

        public ChainCheck Verify(string signature, string payer, long amount)
        {
            if (string.IsNullOrWhiteSpace(signature)) return ChainCheck.NotFound;
            JsonElement? tx = _rpc.Call("getTransaction", signature,
                new { encoding = "jsonParsed", commitment = "confirmed", maxSupportedTransactionVersion = 0 });
            if (tx == null || !tx.Value.TryGetProperty("meta", out JsonElement meta) || meta.ValueKind != JsonValueKind.Object)
                return ChainCheck.NotFound;
            if (meta.TryGetProperty("err", out JsonElement err) && err.ValueKind != JsonValueKind.Null) return ChainCheck.Mismatch;
            if (!tx.Value.TryGetProperty("transaction", out JsonElement body) || !body.TryGetProperty("message", out JsonElement message)
                || !message.TryGetProperty("accountKeys", out JsonElement keys)) return ChainCheck.Mismatch;

            string[] accounts = keys.EnumerateArray()
                .Select(k => k.ValueKind == JsonValueKind.Object ? k.GetProperty("pubkey").GetString() ?? "" : k.GetString() ?? "").ToArray();
            long fee = meta.TryGetProperty("fee", out JsonElement f) ? f.GetInt64() : 0;
            long paid = -Change(meta, accounts, payer), received = Change(meta, accounts, Treasury);
            bool payerCovers = paid == amount || paid == amount + fee; // the fee comes from the fee payer, usually the payer
            return amount > 0 && received == amount && payerCovers ? ChainCheck.Confirmed : ChainCheck.Mismatch;
        }

        public long Balance(string wallet)
        {
            JsonElement? answer = _rpc.Call("getBalance", wallet, new { commitment = "confirmed" });
            return answer != null && answer.Value.TryGetProperty("value", out JsonElement lamports) ? lamports.GetInt64() : 0;
        }

        /// <summary>How many lamports this account gained (negative when it lost) in the transaction.</summary>
        private static long Change(JsonElement meta, string[] accounts, string owner)
        {
            int at = System.Array.IndexOf(accounts, owner);
            if (at < 0 || !meta.TryGetProperty("preBalances", out JsonElement pre) || !meta.TryGetProperty("postBalances", out JsonElement post)) return 0;
            return post[at].GetInt64() - pre[at].GetInt64();
        }
    }
}

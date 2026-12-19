using System.Linq;
using System.Text.Json;
using Divine.Core;

namespace Divine.Solana
{
    /// <summary>
    /// Confirms a ticket payment on Solana by reading the transaction's own token balance changes:
    /// the payer's balance of the mint must fall by the amount and the treasury's must rise by it.
    /// Nothing the client says is trusted except the signature that names the transaction.
    /// </summary>
    public sealed class SolanaChainPayments : IChainPayments
    {
        private readonly ISolanaRpc _rpc;

        public SolanaChainPayments(ISolanaRpc rpc, string treasury, string mint, string cluster)
        {
            _rpc = rpc; Treasury = treasury; Mint = mint; Cluster = cluster;
        }

        public string Treasury { get; }
        public string Mint { get; }
        public string Cluster { get; }

        public ChainCheck Verify(string signature, string payer, long amount)
        {
            if (string.IsNullOrWhiteSpace(signature)) return ChainCheck.NotFound;
            JsonElement? tx = _rpc.Call("getTransaction", signature,
                new { encoding = "jsonParsed", commitment = "confirmed", maxSupportedTransactionVersion = 0 });
            if (tx == null || !tx.Value.TryGetProperty("meta", out JsonElement meta) || meta.ValueKind != JsonValueKind.Object)
                return ChainCheck.NotFound;
            if (meta.TryGetProperty("err", out JsonElement err) && err.ValueKind != JsonValueKind.Null) return ChainCheck.Mismatch;

            long paid = Change(meta, payer), received = Change(meta, Treasury);
            return amount > 0 && paid == -amount && received == amount ? ChainCheck.Confirmed : ChainCheck.Mismatch;
        }

        public long Balance(string wallet)
        {
            JsonElement? list = _rpc.Call("getTokenAccountsByOwner", wallet, new { mint = Mint }, new { encoding = "jsonParsed" });
            if (list == null || !list.Value.TryGetProperty("value", out JsonElement accounts)) return 0;
            long total = 0;
            foreach (JsonElement account in accounts.EnumerateArray())
                total += long.Parse(account.GetProperty("account").GetProperty("data").GetProperty("parsed")
                    .GetProperty("info").GetProperty("tokenAmount").GetProperty("amount").GetString() ?? "0");
            return total;
        }

        /// <summary>How much this owner's balance of the mint moved in the transaction.</summary>
        private long Change(JsonElement meta, string owner) => Sum(meta, "postTokenBalances", owner) - Sum(meta, "preTokenBalances", owner);

        private long Sum(JsonElement meta, string field, string owner)
        {
            if (!meta.TryGetProperty(field, out JsonElement rows) || rows.ValueKind != JsonValueKind.Array) return 0;
            return rows.EnumerateArray()
                .Where(r => r.TryGetProperty("mint", out JsonElement m) && m.GetString() == Mint
                         && r.TryGetProperty("owner", out JsonElement o) && o.GetString() == owner)
                .Sum(r => long.Parse(r.GetProperty("uiTokenAmount").GetProperty("amount").GetString() ?? "0"));
        }
    }
}

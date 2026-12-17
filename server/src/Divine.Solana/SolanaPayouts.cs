using System;
using System.Text.Json;
using Divine.Core;

namespace Divine.Solana
{
    /// <summary>Sends test USDC from the custody key to a player's wallet on a Solana cluster.</summary>
    public sealed class SolanaPayouts : IChainPayouts
    {
        private const int UsdcDecimals = 6;
        private readonly ISolanaRpc _rpc;
        private readonly PayoutKey _key;
        private readonly byte[] _mint;

        public SolanaPayouts(ISolanaRpc rpc, PayoutKey key, string mint)
        {
            _rpc = rpc; _key = key;
            _mint = Base58.Decode(mint) ?? throw new ArgumentException("The mint is not a Solana address.");
        }

        public string Address => _key.Address;

        public PreparedTransfer Prepare(string wallet, long amount)
        {
            byte[] receiver = Base58.Decode(wallet) ?? throw new ArgumentException("The receiver is not a Solana address.");
            JsonElement? latest = _rpc.Call("getLatestBlockhash", new { commitment = "finalized" });
            string? hash = latest?.GetProperty("value").GetProperty("blockhash").GetString();
            if (hash == null) throw new InvalidOperationException("The node gave no recent blockhash.");
            var built = TransferTransaction.Build(_key, receiver, _mint, amount, UsdcDecimals, Base58.Decode(hash)!);
            return new PreparedTransfer(Base58.Encode(built.Signature), Convert.ToBase64String(built.Wire));
        }

        public bool Submit(PreparedTransfer transfer, out string error)
        {
            error = "";
            JsonElement? sent = _rpc.Call("sendTransaction", transfer.Raw,
                new { encoding = "base64", preflightCommitment = "confirmed" });
            if (sent != null && sent.Value.GetString() == transfer.Signature) return true;
            error = _rpc.LastError ?? "The node did not accept the transfer.";
            return false;
        }

        public TransferState Status(string signature)
        {
            JsonElement? answer = _rpc.Call("getSignatureStatuses", new[] { signature }, new { searchTransactionHistory = true });
            if (answer == null) return TransferState.Unknown;
            JsonElement first = answer.Value.GetProperty("value")[0];
            if (first.ValueKind == JsonValueKind.Null) return TransferState.Unknown;
            if (first.GetProperty("err").ValueKind != JsonValueKind.Null) return TransferState.Failed;
            string? level = first.GetProperty("confirmationStatus").GetString();
            return level == "confirmed" || level == "finalized" ? TransferState.Confirmed : TransferState.Unknown;
        }
    }
}

using System;
using Solana.Unity.SDK;
using Solana.Unity.Wallet;
using UnityEngine;

namespace DivineEclipse.Chain
{
    /// <summary>Sends the ticket as a USDC transfer to the treasury the server named, and returns the transaction signature for server confirmation.</summary>
    public static class TicketPayment
    {
        public static async Awaitable<string> Send(string treasury, string mint, long amount)
        {
            if (!SolanaWallet.Connected || !SolanaWallet.External || mint != ChainBalances.DevnetUsdc ||
                string.IsNullOrWhiteSpace(treasury) || amount <= 0)
                throw new InvalidOperationException("PAYMENT_MISMATCH");
            var sent = await Web3.Wallet.Transfer(new PublicKey(treasury), new PublicKey(mint), (ulong)amount);
            SolanaWallet.ReturnToGame();
            if (!sent.WasSuccessful || string.IsNullOrEmpty(sent.Result))
                throw new InvalidOperationException("PAYMENT_REJECTED");
            // The server verifies this signature. Preserve it even if the first
            // confirmation request times out so a retry never sends a second transfer.
            return sent.Result;
        }
    }
}

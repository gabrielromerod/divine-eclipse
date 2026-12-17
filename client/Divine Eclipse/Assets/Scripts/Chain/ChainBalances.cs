using System;
using System.Linq;
using Solana.Unity.Rpc.Types;
using Solana.Unity.SDK;
using Solana.Unity.Wallet;
using UnityEngine;

namespace DivineEclipse.Chain
{
    /// <summary>What the connected wallet holds on Devnet, and the free test SOL it needs for fees.</summary>
    public static class ChainBalances
    {
        public const string DevnetUsdc = "4zMMC9srt5Ri5X14GAgXhaHii3GnPAEERYPJgZJDncDU";

        public static async Awaitable<double> Sol() => await Web3.Wallet.GetBalance(Commitment.Confirmed);

        /// <summary>USDC in base units (1,000,000 per USDC), summed over the wallet's token accounts.</summary>
        public static async Awaitable<long> Usdc(string mint = DevnetUsdc)
        {
            var accounts = await Web3.Rpc.GetTokenAccountsByOwnerAsync(Web3.Account.PublicKey, mint, null);
            if (!accounts.WasSuccessful || accounts.Result?.Value == null) return 0;
            return accounts.Result.Value.Sum(a => (long)ulong.Parse(a.Account.Data.Parsed.Info.TokenAmount.Amount));
        }
    }
}

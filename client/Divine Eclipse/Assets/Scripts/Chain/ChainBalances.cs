using System;
using Solana.Unity.Rpc.Types;
using Solana.Unity.SDK;
using Solana.Unity.Wallet;
using UnityEngine;

namespace DivineEclipse.Chain
{
    /// <summary>What a wallet holds on Devnet. SOL is the game's only money; the game's base unit is the lamport.</summary>
    public static class ChainBalances
    {
        public const long LamportsPerSol = 1_000_000_000;

        /// <summary>
        /// Reads use only the public address, so they work before the wallet app is connected again.
        /// Phantom is needed only to approve a payment. Returns lamports.
        /// </summary>
        public static async Awaitable<long> Lamports(string address)
        {
            WalletHost.Ensure();
            var balance = await Web3.Rpc.GetBalanceAsync(new PublicKey(address), Commitment.Confirmed);
            return balance.WasSuccessful ? (long)balance.Result.Value : 0;
        }
    }
}

using System;
using Solana.Unity.Rpc.Types;
using Solana.Unity.SDK;
using Solana.Unity.Wallet;
using UnityEngine;

namespace DivineEclipse.Chain
{
    /// <summary>Sends the ticket as a USDC transfer to the treasury the server named, and waits until Devnet confirms it.</summary>
    public static class TicketPayment
    {
        public static async Awaitable<string> Send(string treasury, string mint, long amount)
        {
            if (!SolanaWallet.Connected) throw new Exception("Conecta tu billetera de Solana primero.");
            var sent = await Web3.Wallet.Transfer(new PublicKey(treasury), new PublicKey(mint), (ulong)amount);
            if (!sent.WasSuccessful || string.IsNullOrEmpty(sent.Result))
                throw new Exception("Devnet rechazó el pago: " + (sent.Reason ?? "sin detalle") + ". Revisa que tengas USDC y SOL de prueba.");
            bool confirmed = await Web3.Rpc.ConfirmTransaction(sent.Result, Commitment.Confirmed);
            if (!confirmed) throw new Exception("El pago no se confirmó a tiempo. Firma: " + sent.Result);
            return sent.Result;
        }
    }
}

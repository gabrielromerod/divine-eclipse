using System;

namespace Divine.Fakes
{
    /// <summary>
    /// The simulated signed payment. The payment intent hands out a reference, and the wallet
    /// "signs" it as <c>sim:{reference}</c>. The real adapter will verify a Solana transaction instead.
    /// </summary>
    public static class SimulatedPayment
    {
        public static string Reference(string matchId, string wallet, long amount) =>
            $"pay:{matchId}:{wallet}:{amount}";

        public static string Sign(string reference) => "sim:" + reference;

        /// <summary>Throws PAYMENT_NOT_FOUND for a blank signature and PAYMENT_MISMATCH for a wrong one.</summary>
        public static void Verify(string reference, string? signature)
        {
            if (string.IsNullOrWhiteSpace(signature)) throw new InvalidOperationException("PAYMENT_NOT_FOUND");
            if (signature != Sign(reference)) throw new InvalidOperationException("PAYMENT_MISMATCH");
        }
    }
}

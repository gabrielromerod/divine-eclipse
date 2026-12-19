namespace Divine.Core
{
    public enum TransferState { Confirmed, Failed, Unknown }

    /// <summary>A transfer that is signed but may not be sent yet. Its signature is known before it is sent.</summary>
    public sealed class PreparedTransfer
    {
        public string Signature { get; }
        public string Raw { get; }
        public PreparedTransfer(string signature, string raw) { Signature = signature; Raw = raw; }
    }

    /// <summary>
    /// Port that sends tokens from custody to a player: match winnings and refunds. Preparing signs the
    /// transfer and fixes its signature, so a crash between sending and recording can be settled by asking
    /// the chain about that signature instead of paying twice.
    /// </summary>
    public interface IChainPayouts
    {
        /// <summary>The custody address the tokens leave from.</summary>
        string Address { get; }

        PreparedTransfer Prepare(string wallet, long amount);

        /// <summary>Sends it. False when the node refused it, so nothing can have landed.</summary>
        bool Submit(PreparedTransfer transfer, out string error);

        TransferState Status(string signature);
    }
}

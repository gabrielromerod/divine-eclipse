using Divine.Core;

namespace Divine.Fakes
{
    /// <summary>
    /// The simulated wallet signature. A signature is valid only when it equals
    /// <c>dev:{wallet}:{message}</c>. The real adapter will check an ed25519 signature instead.
    /// </summary>
    public sealed class DevSignatureVerifier : ISignatureVerifier
    {
        public static string Sign(string wallet, string message) => "dev:" + wallet + ":" + message;

        public bool Verify(string wallet, string message, string signature) =>
            signature == Sign(wallet, message);
    }
}

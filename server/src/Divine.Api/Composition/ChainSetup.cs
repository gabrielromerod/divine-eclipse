using Divine.Solana;

namespace Divine.Api.Composition
{
    /// <summary>
    /// Reads the Solana settings. The chain is off unless Wallet=solana. With PayoutKeyFile the server
    /// also holds the custody key: tickets then go to that key's address and winnings are sent from it.
    /// </summary>
    public static class ChainSetup
    {
        public const string DevnetUsdc = "4zMMC9srt5Ri5X14GAgXhaHii3GnPAEERYPJgZJDncDU";

        public static ChainGate Build(IConfiguration config)
        {
            if (config["Wallet"] != "solana") return new ChainGate(null);
            string cluster = config["SolanaCluster"] ?? "devnet";
            string endpoint = config["SolanaRpc"] ?? "https://api.devnet.solana.com";
            string mint = config["UsdcMint"] ?? DevnetUsdc;
            if (cluster != "devnet" || mint != DevnetUsdc || endpoint.TrimEnd('/') != "https://api.devnet.solana.com")
                throw new InvalidOperationException("DEVNET_ONLY");
            var rpc = new HttpSolanaRpc(endpoint);

            PayoutKey? key = null;
            string keyFile = config["PayoutKeyFile"] ?? "";
            if (keyFile.Length > 0) key = PayoutKey.Load(keyFile);

            // Players can sign in and fund their wallets before a treasury exists; paying is refused until it is set.
            string treasury = key?.Address ?? config["Treasury"] ?? "";
            if (treasury.Length > 0 && !SolanaSignatureVerifier.IsAddress(treasury))
                throw new InvalidOperationException("Treasury must be a Solana address (the wallet that receives tickets).");
            if (key != null && (config["Treasury"] ?? "").Length > 0 && config["Treasury"] != key.Address)
                throw new InvalidOperationException("Treasury does not match PayoutKeyFile. Remove Treasury: the key's address is used.");
            return new ChainGate(new SolanaChainPayments(rpc, treasury, mint, cluster), key == null ? null : new SolanaPayouts(rpc, key, mint));
        }
    }
}

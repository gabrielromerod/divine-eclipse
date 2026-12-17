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

            if(config["Ledger"]!="magicblock")throw new InvalidOperationException("VERIFIED_LEDGER_REQUIRED");
            string treasury=string.IsNullOrWhiteSpace(config["Treasury"])?Chain.DevnetBridge.Authority:config["Treasury"]!;
            if(treasury!=Chain.DevnetBridge.Authority)throw new InvalidOperationException("TREASURY_MISMATCH");
            if(!string.IsNullOrEmpty(config["PayoutKeyFile"]) && PayoutKey.Load(config["PayoutKeyFile"]!).Address!=treasury)
                throw new InvalidOperationException("TREASURY_MISMATCH");
            // Only the serialized journal worker may submit. Never activate the legacy individual payer here.
            return new ChainGate(new SolanaChainPayments(rpc,treasury,mint,cluster),receipts:true);
        }
    }
}

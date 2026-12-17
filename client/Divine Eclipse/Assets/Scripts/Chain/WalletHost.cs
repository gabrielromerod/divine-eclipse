using Solana.Unity.SDK;
using UnityEngine;

namespace DivineEclipse.Chain
{
    /// <summary>
    /// Creates the one SDK object the Solana wallet needs, pointed at Devnet, and keeps it between scenes.
    /// The SDK normally gets its wallet options from the editor; here they are set in code, or the login fails
    /// with a null reference.
    /// </summary>
    static class WalletHost
    {
        public static void Ensure()
        {
            if (Web3.Instance != null) return;
            var host = new GameObject("Solana Web3");
            Object.DontDestroyOnLoad(host);
            var web3 = host.AddComponent<Web3>();
            web3.rpcCluster = RpcCluster.DevNet;
            web3.solanaWalletAdapterOptions = new SolanaWalletAdapterOptions
            {
                solanaMobileWalletAdapterOptions = new SolanaMobileWalletAdapterOptions { name = "Divine Eclipse" },
                solanaWalletAdapterWebGLOptions = new SolanaWalletAdapterWebGLOptions(),
                phantomWalletOptions = new PhantomWalletOptions(),
            };
        }
    }
}

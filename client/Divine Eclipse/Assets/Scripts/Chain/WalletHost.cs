using Solana.Unity.SDK;
using UnityEngine;

namespace DivineEclipse.Chain
{
    /// <summary>Creates the one SDK object the Solana wallet needs, pointed at Devnet, and keeps it between scenes.</summary>
    static class WalletHost
    {
        public static void Ensure()
        {
            if (Web3.Instance != null) return;
            var host = new GameObject("Solana Web3");
            Object.DontDestroyOnLoad(host);
            host.AddComponent<Web3>().rpcCluster = RpcCluster.DevNet;
        }
    }
}

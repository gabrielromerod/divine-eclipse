using System;
using System.Threading.Tasks;
using Solana.Unity.SDK;
using UnityEngine;

namespace DivineEclipse.Chain
{
    static class WalletHost
    {
        // Android sessions live in memory only. A cold launch needs a new wallet connection.
        sealed class MemoryCache : IMwaAuthCache
        {
            string token;
            public Task<string> Get()=>Task.FromResult(token);
            public Task Set(string value){if(!string.IsNullOrEmpty(value))token=value;return Task.CompletedTask;}
            public Task Clear(){token=null;return Task.CompletedTask;}
        }
        // The system chooser must not substitute another installed wallet.
        sealed class PhantomPackage : IMwaWalletSelectionCache
        {
            public Task<string> GetSelectedWalletPackage()=>Task.FromResult("app.phantom");
            public Task SetSelectedWalletPackage(string packageName)=>Task.CompletedTask;
            public Task ClearSelectedWalletPackage()=>Task.CompletedTask;
        }
        const string Site="https://github.com/gabrielromerod/divine-eclipse";
        public static SolanaWalletAdapter Create()
        {
            if(Web3.Instance==null)
            {
                var host=new GameObject("Solana Web3");
                UnityEngine.Object.DontDestroyOnLoad(host);
                host.AddComponent<Web3>();
            }
            var web3=Web3.Instance;
            web3.rpcCluster=RpcCluster.DevNet;
            web3.autoConnectOnStartup=false;
            var options=web3.solanaWalletAdapterOptions=new SolanaWalletAdapterOptions
            {
                solanaMobileWalletAdapterOptions=new SolanaMobileWalletAdapterOptions
                    { name="Divine Eclipse",identityUri=Site,iconUri="/favicon.ico",keepConnectionAlive=false },
                solanaWalletAdapterWebGLOptions=new SolanaWalletAdapterWebGLOptions(),
                phantomWalletOptions=new PhantomWalletOptions
                {
                    DeeplinkUrlScheme="divineeclipse",AppMetaDataUrl=Site,
                    SessionEncryptionPassword=Guid.NewGuid().ToString("N")+Guid.NewGuid().ToString("N")
                }
            };
            return new SolanaWalletAdapter(options,RpcCluster.DevNet,authCache:new MemoryCache(),walletSelectionCache:new PhantomPackage());
        }
    }
}

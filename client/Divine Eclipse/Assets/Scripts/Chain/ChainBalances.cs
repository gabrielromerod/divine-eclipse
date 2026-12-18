using System;
using System.Text;
using Newtonsoft.Json.Linq;
using Solana.Unity.Programs;
using Solana.Unity.Wallet;
using UnityEngine;
using UnityEngine.Networking;

namespace DivineEclipse.Chain
{
    // Same transport on WebGL and native. Only this wallet's canonical USDC account funds the deposit.
    public static class ChainBalances
    {
        public const string DevnetUsdc="4zMMC9srt5Ri5X14GAgXhaHii3GnPAEERYPJgZJDncDU";
        const string Rpc="https://api.devnet.solana.com";
        const string Genesis="EtWTRABZaYq6iMfeYKouRu166VU2xqa1wcaWoxPkrZBG";
        static async Awaitable<JToken> Read(string method,JArray args)
        {
            using var req=new UnityWebRequest(Rpc,"POST");
            var body=new JObject{["jsonrpc"]="2.0",["id"]=1,["method"]=method,["params"]=args};
            req.uploadHandler=new UploadHandlerRaw(Encoding.UTF8.GetBytes(body.ToString()));
            req.downloadHandler=new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type","application/json");
            req.timeout=12;req.redirectLimit=0;
            try
            {
                await req.SendWebRequest();
                var reply=JObject.Parse(req.downloadHandler.text);
                if(req.result==UnityWebRequest.Result.Success&&reply["error"]==null&&reply["result"]!=null)
                    return reply["result"];
            }
            catch(Exception){ }
            throw new InvalidOperationException("DEVNET_UNAVAILABLE");
        }
        public static async Awaitable CheckNetwork()
        {
            if((string)await Read("getGenesisHash",new JArray())!=Genesis)
                throw new InvalidOperationException("RULES_MISMATCH");
        }
        public static async Awaitable<(long balance,long lamports)> ReadWallet(string wallet,string mint)
        {
            if(mint!=DevnetUsdc)throw new InvalidOperationException("RULES_MISMATCH");
            var ata=AssociatedTokenAccountProgram.DeriveAssociatedTokenAccount(new PublicKey(wallet),new PublicKey(mint));
            var args=new JArray{new JArray(wallet,ata.Key),new JObject{["encoding"]="jsonParsed",["commitment"]="confirmed"}};
            var result=await Read("getMultipleAccounts",args);
            var accounts=(JArray)result["value"];
            if(accounts?.Count!=2)throw new InvalidOperationException("BAD_RESPONSE");
            long lamports=accounts[0].Type==JTokenType.Null?0:(long)accounts[0]["lamports"];
            if(accounts[1].Type==JTokenType.Null)return(0,lamports);
            var parsed=accounts[1]["data"]?["parsed"]?["info"];
            if((string)accounts[1]["owner"]!="TokenkegQfeZyiNwAJbNbGKPFXCWuBvf9Ss623VQ5DA"||
               (string)parsed?["mint"]!=mint||(string)parsed?["owner"]!=wallet||(string)parsed?["state"]!="initialized"||
               (int?)parsed?["tokenAmount"]?["decimals"]!=6||
               !long.TryParse((string)parsed?["tokenAmount"]?["amount"],out long units)||units<0||lamports<0)
                throw new InvalidOperationException("BAD_RESPONSE");
            return (units,lamports);
        }
    }
}

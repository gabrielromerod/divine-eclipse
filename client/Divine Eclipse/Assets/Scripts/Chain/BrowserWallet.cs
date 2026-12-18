#if UNITY_WEBGL && !UNITY_EDITOR
using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace DivineEclipse.Chain
{
    public static partial class SolanaWallet
    {
        [DllImport("__Internal")] static extern int DEPhantomAvailable();
        [DllImport("__Internal")] static extern int DEPhantomBegin(int kind,string account,string payload);
        [DllImport("__Internal")] static extern string DEPhantomRead(int id);
        [DllImport("__Internal")] static extern void DEPhantomClose();
        static bool hasBrowserSession;
        [Serializable] sealed class Response { public bool ok; public string value; }

        // Wait on browser frames. A late extension callback cannot revive a retired prompt.
        static async Awaitable<string> Browser(int op,string who,byte[] bytes,string code)
        {
            if(busy)throw new InvalidOperationException("WALLET_BUSY");
            int handle=generation;
            busy=true;
            try
            {
                int id=DEPhantomBegin(op,who??"",bytes==null?"":Convert.ToBase64String(bytes));
                if(id<=0)throw new InvalidOperationException(code);
                double end=Time.realtimeSinceStartupAsDouble+90;
                while(handle==generation)
                {
                    if(Time.realtimeSinceStartupAsDouble>=end)
                    {
                        Disconnect();
                        throw new InvalidOperationException("WALLET_TIMEOUT");
                    }
                    string json=DEPhantomRead(id);
                    if(!string.IsNullOrEmpty(json))
                    {
                        var reply=JsonUtility.FromJson<Response>(json);
                        if(reply?.ok!=true||string.IsNullOrEmpty(reply.value)||reply.value.Length>640)
                            throw new InvalidOperationException(code);
                        return reply.value;
                    }
                    await Awaitable.NextFrameAsync();
                }
                throw new OperationCanceledException();
            }
            finally{busy=false;}
        }
    }
}
#endif

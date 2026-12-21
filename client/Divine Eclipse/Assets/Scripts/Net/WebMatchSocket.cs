#if UNITY_WEBGL && !UNITY_EDITOR
using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace DivineEclipse.Net
{
    // Browsers provide WebSocket rather than System.Net.WebSockets.
    public sealed class MatchSocket : IDisposable
    {
        [DllImport("__Internal")] static extern int JourneyOpen(string url);
        [DllImport("__Internal")] static extern int JourneyState(int id);
        [DllImport("__Internal")] static extern void JourneyClose(int id);
        [DllImport("__Internal")] static extern void JourneySend(int id,string payload);
        [DllImport("__Internal")] static extern string JourneyRead(int id);
        int id;
        public int Received {get;private set;}
        public string Failure=>id!=0&&JourneyState(id)>1?"NO_CONNECTION":null;
        public bool Connected=>id!=0&&JourneyState(id)==1;
        public string State=>JourneyState(id).ToString();
        public async Task Open(string matchId,string token,int lastSeq=0,bool compact=false,int net=0)
        {
            id=JourneyOpen(ServerAddress.Socket(matchId));
            double timeout=Time.realtimeSinceStartupAsDouble+15;
            while(id!=0&&JourneyState(id)==0&&Time.realtimeSinceStartupAsDouble<timeout)await Awaitable.NextFrameAsync();
            if(!Connected)throw new ApiException("NO_CONNECTION",null);
            var resume=new JObject{["type"]="Resume",["token"]=token,["lastSeq"]=lastSeq,["compact"]=compact};
            if(net>0)resume["net"]=net;
            Send(resume.ToString(Newtonsoft.Json.Formatting.None));
        }
        public void Send(string payload){if(Connected)JourneySend(id,payload);}
        public bool TryRead(out string message)
        {
            message=id==0?null:JourneyRead(id);
            if(string.IsNullOrEmpty(message))return false;
            Received++;return true;
        }
        public void Dispose(){if(id!=0)JourneyClose(id);id=0;}
    }
}
#endif

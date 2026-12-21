using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DivineEclipse.Arena;
using DivineEclipse.Net;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace DivineEclipse.Experience
{
    public sealed partial class LiveBackend : DivineEclipse.Match.INetFeed
    {
        MatchSocket socket;
        double lastFrameAt;
        float moveAt,attackAt;
        long lastEvent;
        double pingSent, snapshotAt, lastInterval;
        int probe;
        public float BrowserMs { get; private set; }
        public float PingMs { get; private set; }
        public float JitterMs { get; private set; }
        /// <summary>Smoothed round trip and its mean deviation, from one probe a second.</summary>
        public float RttMs { get; private set; }
        public float RttJitterMs { get; private set; }
        /// <summary>The latency features this server offers. All false on an older server.</summary>
        public NetRow Net { get; private set; } = new NetRow();
        // Client switches from GameSettings. A feature runs only when the server offers it too.
        public bool PredictMovement { get; set; } = true;
        public bool PredictAbilities { get; set; } = true;
        public bool AdaptiveInterpolation { get; set; } = true;
        public bool Protocol2 { get; set; } = true;
        /// <summary>Sequence and direction of the last Input sent.</summary>
        public int MoveSeq { get; private set; }
        public GroundPoint MoveAxis=>lastMove;
        GroundPoint lastMove;
        void StartRoom(string id)
        {
            Detach();Current=new MatchModel{Id=id};lastEvent=0;
        }
        void ApplyRoom(MatchReply info)
        {
            if(info?.players!=null && info.mode=="simulated" && Current.Phase==Phase.Funding &&
                !info.players.Any(p=>p.wallet==User.wallet))
            {
                User.openMatchId=null;
                throw new InvalidOperationException("FUNDING_CLOSED");
            }
            if(info?.players==null||info.mode!=PaymentMode||info.players.Length!=Rules.roomSize||!info.players.Any(p=>p.wallet==User.wallet))
                throw new InvalidOperationException("BAD_RESPONSE");
            clockOffset=info.now-DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            Current.Roster=info.players;Current.EndsAt=info.phaseEndsAt;
            Current.Abandoned=info.players.Any(p=>p.wallet==User.wallet&&p.abandoned);
            Current.Transition(Enum.Parse<Phase>(info.state),true);
            if(Current.Playing&&info.players.Any(p=>p.wallet==User.wallet&&!p.alive))Current.Eliminated=true;
        }
        public async Task Resume(string id,int lastSeq)
        {
            Detach();
            await Match(id);
            if(Current.Terminal){await Result(id);return;}
            if(Current.Abandoned){await Ledger(id,Current.Sequence);return;}
            if(Current.Phase==Phase.Funding||Current.Phase==Phase.Ending||Current.Phase==Phase.Settling)return;
            Current.Snapshot=null;
            var channel=socket=new MatchSocket();
            lastFrameAt=Time.realtimeSinceStartupAsDouble;
            try
            {
                await channel.Open(id,Api.Token,Math.Min(View(id).Seq,lastSeq),true);
                if(channel!=socket)throw new OperationCanceledException();
                // A connected transport alone cannot renew a lease. Wait for Welcome.
                lastFrameAt=Time.realtimeSinceStartupAsDouble;
            }
            catch(Exception) when(channel==socket)
            {
                Detach();Current.Disconnected=true;throw new ApiException("NO_CONNECTION",null);
            }
        }
        public void Detach()
        {
            socket?.Dispose();socket=null;lastMove=default;attackAt=moveAt=0;
            pingSent=snapshotAt=lastInterval=0;BrowserMs=PingMs=JitterMs=RttMs=RttJitterMs=0;
            Current?.Frames.Clear();
        }
        public void Step(float seconds)
        {
            if(socket==null)return;
            try
            {
                while(socket!=null&&socket.TryRead(out string raw))
                {
                    lastFrameAt=Time.realtimeSinceStartupAsDouble;
                    Handle(raw);
                }
                double now=Time.realtimeSinceStartupAsDouble;
                if(socket!=null&&socket.Connected&&Current.Snapshot!=null&&now-pingSent>=1)
                {
                    pingSent=now;
                    socket.Send("{\"type\":\"Ack\",\"seq\":"+ (++probe) +"}");
                }
                // A half-open TCP connection can outlive a lost radio link.
                if(socket!=null&&!Current.Terminal&&(socket.Failure!=null||
                    socket.Connected&&Time.realtimeSinceStartupAsDouble-lastFrameAt>5))Lost("NO_CONNECTION");
            }
            catch(Exception e)
            {
#if UNITY_EDITOR || DEBUG
                // Log the failing parser location only. Never log packets or credentials.
                Debug.LogWarning("Match stream "+e.GetType().Name+" "+e.StackTrace);
#endif
                Lost(e.Message=="SEQUENCE_GAP"?e.Message:"BAD_RESPONSE");
            }
        }
        void Lost(string why)
        {
            Detach();Current.Disconnected=true;
            Error?.Invoke(why);Changed?.Invoke();
        }
        void Handle(string raw)
        {
            var message=JsonUtility.FromJson<Typed>(raw);
            if(message.type=="Acked")
            {
                if(message.seq==probe)
                {
                    PingMs=(float)((lastFrameAt-pingSent)*1000);
                    RttJitterMs=RttMs<=0?0:Mathf.Lerp(RttJitterMs,Mathf.Abs(PingMs-RttMs),.25f);
                    RttMs=RttMs<=0?PingMs:Mathf.Lerp(RttMs,PingMs,.25f);
                    BrowserMs=message.browserMs;
                }
                return;
            }
            if(message.type=="Snapshot")
            {
                var frame=JsonUtility.FromJson<SnapshotMessage>(raw);
                if(snapshotAt>0)
                {
                    double interval=lastFrameAt-snapshotAt;
                    if(lastInterval>0)JitterMs=Mathf.Lerp(JitterMs,(float)Math.Abs(interval-lastInterval)*1000,.1f);
                    lastInterval=interval;
                }
                snapshotAt=lastFrameAt;
                if(frame.delta)
                {
                    var rows=(UnitRow[])Current.Snapshot.units.Clone();
                    foreach(var row in frame.units)rows[row.id]=row;
                    frame.units=rows;
                    if(frame.reuseWorld)frame.world=Current.World;
                }
                Current.Snapshot=frame;Current.World=frame.world;
                Current.Frames.Enqueue(frame);
                while(Current.Frames.Count>16)Current.Frames.Dequeue();
                if(frame.you!=null&&frame.you.armorLeft!=null)Current.Pieces=frame.you.armorLeft;
                if(frame.events!=null)foreach(var item in frame.events)
                    if(item.n>lastEvent){Current.Notice(item);lastEvent=item.n;}
                var me=frame.you==null?null:frame.units?.FirstOrDefault(u=>u.id==frame.you.unit);
                if(me!=null&&!me.alive&&!Current.Eliminated){Current.Eliminated=true;Changed?.Invoke();}
                return;
            }
            var j=JObject.Parse(raw);
            switch(message.type)
            {
                case "Welcome":
                    Net=j["net"] is JObject offered?JsonUtility.FromJson<NetRow>(offered.ToString()):new NetRow();
                    ApplyRoom(JsonUtility.FromJson<MatchReply>(j["match"].ToString()));
                    Current.Disconnected=false;goto case "BalanceChanged";
                case "BalanceChanged":
                    Current.Armor=(long)j["armor"];Current.Earnings=(long)j["earnings"];break;
                case "LedgerEvent":AddEntry(Current.Id,j,true);break;
                case "PhaseChanged":
                    Current.Transition(Enum.Parse<Phase>((string)j["state"]),true);
                    Current.EndsAt=(long)j["endsAt"];break;
                case "MatchEnded":
                    RecordResult(Current.Id,j["result"],Current.Roster);
                    User.pendingResult=Current.Id;Detach();break;
                case "Error":
                    if(message.code is "RESUME_EXPIRED" or "SESSION_REPLACED"){Lost(message.code);return;}
                    Error?.Invoke(message.code);return;
                case "ForgeResult":Current.Notice(new EventRow{kind="Forge"+(string)j["status"]});break;
                default:
                    if(j["contract"] is JObject contract)
                    {
                        var item=JsonUtility.FromJson<Objective>(contract.ToString());
                        item.proposal=Shares(contract["proposal"]);item.lockedSplit=Shares(contract["lockedSplit"]);
                        var old=Current.Contracts.Find(c=>c.id==item.id);
                        if(item.proposal.Count>0)item.proposalUntil=old?.proposalUntil>0?old.proposalUntil:Now+Rules.negotiationSeconds;
                        Current.Contracts.Remove(old);Current.Contracts.Add(item);
                    }
                    else if(j["loot"]!=null||j["relic"]!=null)Current.Notice(new EventRow{kind=message.type});
                    else return;
                    break;
            }
            Changed?.Invoke();
        }
        static Dictionary<string,int> Shares(JToken o)=>o is JObject shares?
            shares.Properties().ToDictionary(p=>p.Name,p=>(int)p.Value):new Dictionary<string,int>();
        void Post(JObject packet)
        {
            if(socket==null||!socket.Connected||!Current.Playing||Current.Eliminated||Current.Abandoned)return;
            socket.Send(packet.ToString(Newtonsoft.Json.Formatting.None));
        }
        public void Input(GroundPoint axis)
        {
            float now=Time.unscaledTime;
            float change=(axis-lastMove).Norm2;
            if(change<.0004f)return;
            // Starting, stopping and sharp turns leave on the next frame. Small stick changes keep the 30 Hz slot.
            if(axis.Norm2>0&&lastMove.Norm2>0&&now<moveAt-(change>.09f?.017f:0))return;
            moveAt=now+.033f;lastMove=axis;
            Post(new JObject{["type"]="Input",["mx"]=axis.x,["mz"]=axis.z,["seq"]=++MoveSeq});
        }
        public void Attack(GroundPoint aim)
        {
            if(Time.unscaledTime<attackAt)return;
            attackAt=Time.unscaledTime+.12f;
            Cast(0,aim,true,Current.Snapshot?.step??-1);
        }
        public void Ability(int slot,GroundPoint aim,bool assist)=>Cast(slot,aim,assist,Current.Snapshot?.step??-1);
        /// <summary>
        /// A cast request. tick and fraction name the server step the player was shown, target the unit
        /// they picked and id the request, so its answer cannot be mistaken for a movement acknowledgment.
        /// The server checks all of them again.
        /// </summary>
        public void Cast(int slot,GroundPoint aim,bool assist,long tick,int fraction=0,int target=-1,int id=0)
        {
            var packet=new JObject{["type"]=slot==0?"Attack":"Ability",["tick"]=tick,["x"]=aim.x,["z"]=aim.z};
            if(slot!=0){packet["slot"]=slot;packet["assist"]=assist;}
            if(fraction>0)packet["tf"]=fraction;
            if(target>=0)packet["target"]=target;
            if(id>0)packet["c"]=id;
            Post(packet);
        }
        public void ContractAccept(string id)=>Post(new JObject{["type"]="ContractAccept",["contractId"]=id});
        public void CoopPropose(string id,Dictionary<string,int> shares)
        {
            var rows=new JObject();foreach(var pair in shares)rows[pair.Key]=pair.Value;
            Post(new JObject{["type"]="CoopPropose",["contractId"]=id,["shares"]=rows});
        }
        public void CoopRespond(string id,bool agree)=>Post(new JObject{["type"]="CoopRespond",["contractId"]=id,["agree"]=agree});
        public void ForgeStart(string id,long amount)=>Post(new JObject{["type"]="ForgeStart",["purchaseId"]=id,["amount"]=amount});
        public void ForgeCancel()=>Post(new JObject{["type"]="ForgeCancel"});
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Divine.Combat;
using DivineEclipse.Arena;
using DivineEclipse.Match;
using DivineEclipse.Net;
using UnityEngine;

namespace DivineEclipse.Experience.Tests
{
    // One client and one authoritative session joined by a delayed, jittered, stalling link on a
    // virtual clock. The server side runs the shared combat rules at 30 Hz and sends 20 frames a
    // second, as the API does. The client side is the same PredictedLink the game uses.
    public sealed class LinkSimulator : INetFeed
    {
        public sealed class Options
        {
            public int rtt=150,seed=7,buffer=3;
            public float jitter,loss,replayLimit=.2f,ceiling=.1f;
            // All false reproduces the client and server before the latency work.
            public bool movement=true,abilities=true,interpolation=true;
            // Stage 2: steps run on time and a frame leaves right behind two of every three of them,
            // instead of a 33 ms loop timer and a separate 50 ms frame timer.
            public bool aligned;
            public bool Legacy=>!movement&&!abilities&&!interpolation;
        }

        public sealed class Result
        {
            public float moveResponseMs,moveResponseMaxMs,castResponseMs,startConfirmMs,correctionP95Cm,correctionMaxCm;
            public float remoteSpeedCv,viewAgeMs,delayMs,underrunPercent,upPerSecond,rttMs;
            public int attacks,predicted,rejected,expired,duplicates,missing,stalls;
        }

        // The server's loop wakes every 33 ms and runs the steps the wall clock owes, so a step runs up to
        // 33 ms after its time. Both pumps are modeled on top of that, as the real server behaves.
        const double Step=1.0/30,Pass=.033,Pump=.05,FrameTime=1.0/60;
        readonly Options opt;
        readonly PracticeSession server,client;
        readonly PredictedLink link;
        // Stall times per direction, fixed by the seed alone so every mode meets the same network.
        readonly Queue<double>[] losses={new Queue<double>(),new Queue<double>()};
        readonly List<(double due,Action<double> act)> up=new List<(double,Action<double>)>(),down=new List<(double,Action<double>)>();
        readonly List<EventRow> events=new List<EventRow>();
        readonly List<SnapshotMessage> arrived=new List<SnapshotMessage>();
        readonly HashSet<int> started=new HashSet<int>(),predictedIds=new HashSet<int>();
        double now,upDue,downDue,moveAt,probeAt,probeSent;
        long steps,moveStep,sentEvent,seenEvent;
        int moveSeq,probe,stalls,sent,absorbed,castsStarted;
        GroundPoint lastMove;

        public PracticeSession Server=>server;
        public PracticeSession Client=>client;
        public PredictedLink Link=>link;

        // INetFeed, as LiveBackend provides it.
        public float PingMs{get;private set;}
        public float RttMs{get;private set;}
        public float RttJitterMs{get;private set;}
        public NetRow Net{get;}
        public bool PredictMovement=>opt.movement;
        public bool PredictAbilities=>opt.abilities;
        public bool AdaptiveInterpolation=>opt.interpolation;
        public int MoveSeq{get;private set;}
        public GroundPoint MoveAxis=>lastMove;

        public LinkSimulator(ArenaData data,Options options)
        {
            opt=options;
            var random=new System.Random(options.seed);
            // A stall is a lost segment: about 20 frames a second travel down and 3 messages up.
            for(int way=0;way<2;way++)
                for(double at=0;opt.loss>0&&at<60;)
                {
                    at-=Math.Log(1-random.NextDouble())/(opt.loss*(way==0?3:20));
                    losses[way].Enqueue(at);
                }
            Net=new NetRow{ack=opt.movement,casts=opt.abilities,target=!opt.Legacy,buffer=opt.Legacy?0:opt.buffer};
            server=Arena(data);client=Arena(data);
            foreach(var game in new[]{server,client})
            {
                game.Units[0].position=new GroundPoint(-3,0);
                game.Units[1].position=new GroundPoint(3,-3.3f);
            }
            server.Player.Xp.Grant("sim",data.Progression.thresholds[3]);
            server.OnNotice+=n=>events.Add(new EventRow{n=events.Count+1,kind=n.kind.ToString(),unit=n.subject,other=n.other,
                slot=n.slot,amount=n.amount,x=n.point.x,z=n.point.z});
            var mirror=new SnapshotMirror(client,new[]{0,1});
            mirror.History.Limit=opt.replayLimit;mirror.Net.Ceiling=opt.ceiling;
            link=new PredictedLink(client,mirror,this);
        }

        static PracticeSession Arena(ArenaData data)
        {
            var climate=JsonUtility.FromJson<Climate>(JsonUtility.ToJson(data.Climate));
            climate.preparation=0;climate.duration=7200;climate.eventInterval=7200;
            climate.radius=new[]{data.Climate.radius[0]};climate.minutes=new[]{0f};
            climate.eclipseDamage=new[]{data.Climate.eclipseDamage[0]};
            var map=new ArenaMap{sites=data.Map.sites.Where(s=>s.kind=="Spawn").ToArray(),center=data.Map.center,
                halfSize=data.Map.halfSize,roads=Array.Empty<Trail>()};
            return PracticeSession.ForMatch(map,new FlatSurface(80),climate,data.Progression,data.Tuning,new[]{"Zeus","Ra"});
        }

        // One direction of the link. TCP keeps order, so a lost segment holds back everything behind it.
        double Schedule(ref double last,int way)
        {
            // Jitter depends only on the direction and the millisecond of sending.
            uint mix=(uint)(now*1000)*2654435761u+(uint)(way*40503+opt.seed*7919);
            mix^=mix>>15;mix*=2246822519u;mix^=mix>>13;
            double roll=(mix&0xFFFFFF)/(double)0x1000000;
            double at=now+opt.rtt/2000.0*(1+(roll*2-1)*opt.jitter);
            if(losses[way].Count>0&&now>=losses[way].Peek())
            {
                while(losses[way].Count>0&&now>=losses[way].Peek())losses[way].Dequeue();
                at+=Math.Max(.2,(opt.rtt+100)/1000.0);stalls++;
            }
            return last=Math.Max(last,at);
        }
        void Up(Action<double> act){sent++;up.Add((Schedule(ref upDue,0),act));}
        void Down(Action<double> act)=>down.Add((Schedule(ref downDue,1),act));
        static void Deliver(List<(double due,Action<double> act)> queue,double time)
        {
            while(queue.Count>0&&queue[0].due<=time){var item=queue[0];queue.RemoveAt(0);item.act(item.due);}
        }

        public void Input(GroundPoint axis)
        {
            float change=(axis-lastMove).Norm2;
            if(change<.0004f)return;
            bool turning=axis.Norm2>0&&lastMove.Norm2>0;
            if(turning&&now<moveAt-(!opt.Legacy&&change>.09f?.017:0))return;
            moveAt=now+.033;lastMove=axis;
            int seq=++MoveSeq;
            Up(_=>{server.Steer(0,axis);moveSeq=seq;moveStep=steps;});
        }

        // The newest cast request as it left the client.
        public (int slot,GroundPoint aim,bool assist,int target,int id) Sent{get;private set;}
        public void Cast(int slot,GroundPoint aim,bool assist,long tick,int fraction=0,int target=-1,int id=0)
        {
            Sent=(slot,aim,assist,target,id);
            Up(_=>server.Order(0,slot,aim,assist||slot==0,target,id,Net.buffer));
        }

        static float R(float value)=>Mathf.Round(value*100)/100;

        public SnapshotMessage Frame()
        {
            var me=server.Player;
            var cast=opt.abilities?server.CastOf(0):(0,CastState.None);
            float normal=me.Stats.speed*me.ground.speed;
            var frame=new SnapshotMessage
            {
                step=steps,seconds=Math.Round(server.Clock.MatchSeconds,2),
                units=server.Units.Select(u=>new UnitRow{id=u.Id,name=u.Name,hero=u.Hero,alive=u.Alive,x=R(u.position.x),z=R(u.position.z),
                    dx=R(u.direction.x),dz=R(u.direction.z),hp=R(u.hp),max=R(u.MaxHp),shield=R(u.shield),slot=u.slot,
                    level=u.Xp.Level,hidden=u.Hidden,moving=u.moving}).ToArray(),
                you=new YouRow{unit=0,xp=me.Xp.Experience,cooldowns=Enumerable.Range(0,4).Select(i=>R(me.Remaining(i))).ToArray(),
                    ack=opt.movement?moveSeq:-1,held=steps-moveStep,castId=cast.Item1,castState=(int)cast.Item2,
                    pace=normal>0?R(me.Speed/normal):1},
                events=events.Skip((int)sentEvent).ToArray(),
            };
            sentEvent=events.Count;
            return frame;
        }

        void ServerStep(GroundPoint rival)
        {
            server.Steer(1,rival);
            server.Tick(default);steps++;
            foreach(var unit in server.Units)unit.hp=unit.MaxHp;
            var cast=server.CastOf(0);
            if(cast.state==CastState.Started)started.Add(cast.id);
        }

        void Probe()
        {
            if(now<probeAt)return;
            probeAt=now+(opt.Legacy?2:1);
            int n=++probe;double at=now;
            Up(_=>Down(arrival=>
            {
                // The reply is read on the next client frame, as in the game.
                double seen=Math.Ceiling(arrival/FrameTime)*FrameTime;
                PingMs=(float)((seen-at)*1000);
                RttJitterMs=RttMs<=0?0:Mathf.Lerp(RttJitterMs,Mathf.Abs(PingMs-RttMs),.25f);
                RttMs=RttMs<=0?PingMs:Mathf.Lerp(RttMs,PingMs,.25f);
            }));
        }

        static readonly GroundPoint[] Route=
        {
            new GroundPoint(1,0),new GroundPoint(0,1),default,new GroundPoint(-1,0),new GroundPoint(0,-1),default,
            new GroundPoint(.7071f,.7071f),new GroundPoint(-.7071f,-.7071f),
        };

        /// <summary>Thirty-six seconds: run a route with turns and stops, hold the basic attack on a strafing rival, then cast while moving.</summary>
        public Result Run()
        {
            var result=new Result();
            var corrections=new List<float>();
            var speeds=new List<float>();
            var responses=new List<float>();
            var castResponse=new List<float>();
            var confirm=new List<float>();
            // Presses made with the cooldown ready: the first attack and two of the three ability casts.
            var fresh=new List<(int slot,double at,bool predicted)>();
            double nextStep=0,nextPump=.01,nextFrame=0,viewAge=0,delay=0,attackFrom=14,attackTo=26;
            int frames=0,viewed=0,sentBefore=-1,pendingTurn=-1;
            long sentStep=-1;
            double turnAt=0;
            GroundPoint axis=default,rival=new GroundPoint(0,1),priorRival=client.Units[1].position;
            double[] abilityAt={27,29,34.2};
            int ability=0;
            while(now<36)
            {
                double t=Math.Min(nextStep,Math.Min(nextPump,nextFrame));
                now=t;
                Deliver(up,now);
                if(t==nextStep)
                {
                    // The rival strafes across the player's line of fire and turns every 1.2 s.
                    rival=new GroundPoint(0,(int)(t/1.2)%2==0?1:-1);
                    long before=steps;
                    while(steps<(long)Math.Floor(t/Step+1e-9))ServerStep(rival);
                    if(opt.aligned&&steps>before&&(steps%3!=2||steps-sentStep>=2)){sentStep=steps;var behind=Frame();Down(_=>arrived.Add(behind));}
                    // Stage 2 also wakes the loop on the fight's own clock, about 2 ms behind each step.
                    nextStep=opt.aligned?(steps+1)*Step+.002:nextStep+Pass;continue;
                }
                if(t==nextPump){if(!opt.aligned){var frame=Frame();Down(_=>arrived.Add(frame));}nextPump+=Pump;continue;}
                nextFrame+=FrameTime;frames++;
                Deliver(down,now);
                Probe();
                // Input, as PracticeView does it: steer, attack, then advance the link.
                bool moving=now>=1&&now<13.8||now>=27;
                var wanted=moving?Route[(int)((now-1)/.8)%Route.Length]:default;
                if((wanted-axis).Norm2>.0004f){axis=wanted;pendingTurn=frames;turnAt=now;}
                link.Steer(axis);
                var me=client.Player;
                if(now>=attackFrom&&now<attackTo)
                {
                    bool first=sentBefore<0;
                    if(first)sentBefore=sent;
                    var target=client.Assisted(me,client.Reach(me,0));
                    int before=link.Casts.Predicted;
                    link.Attack(target?.position??me.position,target?.Id??-1,now);
                    bool predicted=link.Casts.Predicted>before;
                    if(predicted)predictedIds.Add(link.Casts.LastId);
                    if(first)fresh.Add((0,now,predicted));
                }
                else if(sentBefore>=0&&result.upPerSecond==0)result.upPerSecond=(float)((sent-sentBefore)/(attackTo-attackFrom));
                if(ability<abilityAt.Length&&now>=abilityAt[ability])
                {
                    ability++;
                    var target=client.Assisted(me,client.Reach(me,1));
                    int before=link.Casts.Predicted;
                    link.Ability(1,target?.position??me.position+me.direction*client.Reach(me,1),true,now);
                    bool predicted=link.Casts.Predicted>before;
                    if(predicted)predictedIds.Add(link.Casts.LastId);
                    if(ability!=2)fresh.Add((1,now,predicted));
                }
                if(arrived.Count>0)
                {
                    // Only the newest frame of a burst sets the state. Older ones feed interpolation when it is on.
                    for(int i=0;i<arrived.Count-1;i++)link.Sample(arrived[i],now);
                    link.Take(arrived[arrived.Count-1],now);
                    // The correction the player can see is the one left after the last frame of this batch.
                    if(moving||now<15)corrections.Add(link.Mirror.Correction*100);
                }
                link.Smooth((float)FrameTime,now);
                foreach(var frame in arrived)foreach(var item in frame.events)
                {
                    if(item.n<=seenEvent)continue;
                    seenEvent=item.n;
                    bool mine=item.unit==0&&item.kind=="Start";
                    if(mine)
                    {
                        castsStarted++;
                        if(now>=attackFrom&&now<attackTo+1&&item.slot==0)result.attacks++;
                        int press=fresh.FindIndex(p=>p.slot==item.slot);
                        if(press>=0)
                        {
                            // The pose shows on the frame of the press when predicted, else when this Start arrives.
                            float waited=(float)((now-fresh[press].at)*1000);
                            confirm.Add(waited);
                            castResponse.Add((float)(FrameTime*1000)+(fresh[press].predicted?0:waited));
                            fresh.RemoveAt(press);
                        }
                    }
                    if(link.Shown(item,now)){if(mine)absorbed++;}
                    else link.Mirror.Replay(item);
                }
                arrived.Clear();
                link.Settle(now);
                // Measurements on what this frame displays.
                if(pendingTurn>=0)
                {
                    var moved=link.Mirror.Moved;
                    bool answered=axis.Norm2<.01f?moved.Norm2<.000001f:moved.Norm2>.000001f&&moved.Unit.Dot(axis.Unit)>.7f;
                    if(answered){responses.Add((float)((now-turnAt+FrameTime)*1000));pendingTurn=-1;}
                }
                var shown=client.Units[1].position;
                double sinceTurn=(now-opt.rtt/2000.0-.15)%1.2;
                if(now>3&&sinceTurn>.25&&sinceTurn<.85)
                {
                    speeds.Add(shown.Distance(priorRival)/(float)FrameTime);
                    var truth=server.Units[1];
                    viewAge+=Math.Abs(truth.position.z-shown.z)/truth.Speed;viewed++;
                }
                priorRival=shown;
                delay+=link.Mirror.Net.Delay;
            }
            float mean=speeds.Count>0?speeds.Average():0;
            result.remoteSpeedCv=mean>0?Mathf.Sqrt(speeds.Sum(v=>(v-mean)*(v-mean))/speeds.Count)/mean:0;
            result.viewAgeMs=viewed>0?(float)(viewAge/viewed*1000):0;
            result.delayMs=opt.interpolation?(float)(delay/frames*1000):0;
            result.underrunPercent=100f*link.Mirror.Net.Underruns/frames;
            corrections.Sort();
            result.correctionP95Cm=corrections.Count>0?corrections[(int)(corrections.Count*.95f)]:0;
            result.correctionMaxCm=corrections.Count>0?corrections[corrections.Count-1]:0;
            responses.Sort();
            result.moveResponseMs=responses.Count>0?responses[responses.Count/2]:0;
            result.moveResponseMaxMs=responses.Count>0?responses[responses.Count-1]:0;
            result.castResponseMs=castResponse.Count>0?castResponse.Average():0;
            result.startConfirmMs=confirm.Count>0?confirm.Average():0;
            result.predicted=link.Casts.Predicted;result.rejected=link.Casts.Rejected;result.expired=link.Casts.Expired;
            int both=predictedIds.Count(started.Contains);
            // A predicted cast the server started must be absorbed exactly once: no second animation, none missing.
            result.duplicates=Math.Max(0,both-absorbed);
            result.missing=Math.Max(0,absorbed-both);
            result.stalls=stalls;result.rttMs=RttMs;
            return result;
        }
    }
}

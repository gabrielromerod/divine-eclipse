using System;

namespace DivineEclipse.Arena
{
    // What the local player is shown for a cast the server has not answered yet. Presentation
    // only: it holds its own times and facing and never writes to a mirrored Fighter. Damage,
    // hits, cooldowns, targets and concealment stay with the server.
    public sealed class CastPrediction
    {
        public enum Outcome { Pending, Confirmed, Rejected, Expired }

        public sealed class Shown
        {
            public int id,slot,target=-1;
            public GroundPoint aim,facing;
            public double start,deadline;
            public float windup;
            public bool released,serverStart,serverRelease,buffered;
            public Outcome outcome;
        }

        readonly PracticeSession game;
        readonly Shown[] recent=new Shown[6];
        readonly double[] cooling=new double[4];
        int next,ids;
        double busyUntil;
        Shown live;

        // Off, nothing is predicted and every reader gets the server's own values.
        public bool Enabled;
        public double Now{get;private set;}
        // Seconds this client runs ahead of the server's view of it: one round trip.
        public float Lead;
        public float Jitter;
        // Steps the server lets an early request wait. Zero when it drops early requests.
        public int BufferSteps;
        // Root, slow and haste as reported by the server.
        public float Pace=1;
        public GroundPoint Heading{get;private set;}
        public int Predicted{get;private set;}
        public int Rejected{get;private set;}
        public int Expired{get;private set;}
        // Windup, release and cancel cues for the local champion only. Never an outcome.
        public event Action<Notice> OnCue;
        public event Action Cancelled;

        public CastPrediction(PracticeSession game){this.game=game;Heading=game.Player.direction;}

        Fighter Me=>game.Player;
        // How early a request may leave and still be held by the server instead of dropped.
        float Early=>BufferSteps*NetClock.StepSeconds-(NetClock.StepSeconds+Math.Min(Jitter,.05f));
        // The local windup is on screen.
        public bool Posing=>Enabled&&live!=null&&live.outcome!=Outcome.Rejected&&Now<live.start+live.windup;
        public int Slot=>live?.slot??-1;
        // Busy pose for the local champion. A server cast that was already shown here is not shown again.
        public bool Busy(Fighter unit)=>Posing||unit.Busy&&!(Enabled&&Shows(unit.slot,Now));
        public bool Unanswered=>live!=null&&live.outcome==Outcome.Pending;

        // Local time at which a request for this slot would find the server ready.
        double Opens(int slot,double now)
        {
            double open=Math.Max(busyUntil,cooling[slot]);
            // A confirmed cooldown comes from the server, which sees this client one round trip late.
            return cooling[slot]>0?open:Math.Max(open,now+Me.Remaining(slot)-Lead);
        }

        // Cooldown shown on the button: the larger of the server's and the predicted one.
        public float Remaining(int slot)=>
            Enabled?Math.Max(Me.Remaining(slot),(float)Math.Max(0,cooling[slot]-Now)):Me.Remaining(slot);

        // True when a request sent now would start on arrival or be held, never dropped for timing.
        public bool Timely(int slot,double now)=>!Enabled||Me.Alive&&Me.Xp.Unlocked(slot)&&now>=Opens(slot,now)-Early;

        // An id for a request that is sent without a prediction, so its answer can still replace an older one.
        public int Unpredicted()=>++ids;
        public int LastId=>ids;

        // Starts the windup at once when the same rules the server applies accept the cast on what
        // the player sees. Returns the id to send with the request, or 0 when nothing was predicted.
        public int Begin(int slot,ref GroundPoint aim,bool assist,int preferred,double now,out int target)
        {
            target=-1;
            if(!Enabled||!Timely(slot,now))return 0;
            var spec=Me.Kit.actions[slot];
            if(spec.shape==Shape.Dash&&Pace<=0)return 0;
            var point=aim;
            if(!game.Preview(Me,slot,ref point,assist||slot==0,preferred,out var locked,false))return 0;
            aim=point;target=locked?.Id??-1;
            var cast=new Shown{id=++ids,slot=slot,aim=point,target=target,start=now,windup=spec.release,
                facing=Me.position.Distance(point)>.001f?(point-Me.position).Unit:Heading};
            // Without an answer the picture is given back after a round trip, its jitter and the hold.
            cast.deadline=now+Lead+2*Jitter+BufferSteps*NetClock.StepSeconds+.15;
            live=recent[next]=cast;next=(next+1)%recent.Length;
            float cooldown=slot==0?1/Me.Stats.frequency:spec.cooldown*Me.CooldownScale;
            cooling[slot]=now+cooldown;
            busyUntil=now+spec.release+game.Combat.castRecovery;
            Heading=cast.facing;Predicted++;
            OnCue?.Invoke(new Notice(Signal.Start,Me,point,slot,spec.release,locked));
            return cast.id;
        }

        // Called every frame with local time. Plays the release when the windup ends.
        public void Advance(double now,GroundPoint moved)
        {
            Now=now;
            if(live!=null&&!live.released&&live.outcome!=Outcome.Rejected&&now>=live.start+live.windup)
            {
                live.released=true;
                OnCue?.Invoke(new Notice(Signal.Release,Me,live.aim,live.slot));
            }
            if(live!=null&&live.outcome==Outcome.Pending&&now>=live.deadline)
            {
                // No answer in time. The animation is over, so only the predicted cooldown is returned.
                live.outcome=Outcome.Expired;Expired++;
                cooling[live.slot]=0;busyUntil=Math.Min(busyUntil,now);
            }
            if(Posing)return;
            if(moved.Norm2>.000001f)Heading=moved.Unit;
            else if(!Enabled||Me.Busy&&!Shows(Me.slot,now))Heading=Me.direction;
        }

        bool Shows(int slot,double now)=>live!=null&&live.slot==slot&&live.outcome!=Outcome.Rejected&&now<live.start+live.windup+Lead+1;

        // The server's own status for the newest request. A movement acknowledgment never reaches here.
        public void Status(int id,CastState state,double now)
        {
            if(id<=0)return;
            foreach(var cast in recent)
            {
                if(cast==null||cast.outcome!=Outcome.Pending)continue;
                if(cast.id==id&&state==CastState.Buffered){cast.buffered=true;continue;}
                if(cast.id==id&&state==CastState.Started){Confirm(cast,now);continue;}
                // Rejected outright, or replaced by a newer request before it could start.
                if(cast.id==id&&state==CastState.Rejected||cast.id<id&&!cast.serverStart)Reject(cast,now);
            }
        }

        void Confirm(Shown cast,double now)
        {
            cast.outcome=Outcome.Confirmed;
            // From here the server's cooldown is the only one shown.
            cooling[cast.slot]=0;
            if(cast.buffered)busyUntil=Math.Max(busyUntil,now-Lead+cast.windup+game.Combat.castRecovery);
        }

        void Reject(Shown cast,double now)
        {
            cast.outcome=Outcome.Rejected;Rejected++;
            cooling[cast.slot]=0;
            if(cast!=live)return;
            busyUntil=now;
            if(!cast.released)Cancelled?.Invoke();
        }

        // True when a server Start or Release for the local champion was already shown by a
        // prediction, so the caller must not play it again.
        public bool Absorb(Signal kind,int slot,double now)
        {
            if(kind!=Signal.Start&&kind!=Signal.Release)return false;
            Shown match=null;
            foreach(var cast in recent)
            {
                if(cast==null||cast.slot!=slot||cast.outcome==Outcome.Rejected||now-cast.start>cast.windup+3)continue;
                if(kind==Signal.Start?cast.serverStart:cast.serverRelease)continue;
                if(match==null||cast.id<match.id)match=cast;
            }
            if(match==null)
            {
                // A cast that was not predicted here: the server began it about one round trip ago.
                if(kind==Signal.Start)
                    busyUntil=Math.Max(busyUntil,now-Lead+Me.Kit.actions[slot].release+game.Combat.castRecovery);
                return false;
            }
            if(kind==Signal.Start){match.serverStart=true;if(match.outcome==Outcome.Pending)Confirm(match,now);}
            else
            {
                match.serverRelease=true;
                // The server released before the local windup finished: show it now, once.
                if(!match.released){match.released=true;return false;}
            }
            return true;
        }
    }
}

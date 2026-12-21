using System;

namespace DivineEclipse.Arena
{
    // Maps server steps to local time for a snapshot stream and chooses how far behind to draw
    // other units. The delay follows measured arrival jitter and stays between Floor and Ceiling.
    public sealed class NetClock
    {
        public const float StepSeconds=1f/30;
        // The stream sends 20 frames a second from a 30 Hz simulation, so frames alternate one and
        // two steps of motion. 67 ms is the largest gap between two samples on a perfect link.
        public float Floor=.067f,Ceiling=.1f;
        // The delay has to span that gap before any jitter is added.
        const float SampleGap=2*StepSeconds,Margin=.004f;
        readonly float[] late=new float[40];
        readonly float[] sorted=new float[40];
        int count,next;
        double offset,render;
        bool started;

        public float Delay{get;private set;}=.067f;
        // 95th percentile of how late a frame arrives against the fastest recent one.
        public float Jitter{get;private set;}
        public long Newest{get;private set;}=-1;
        public int Underruns{get;private set;}
        // Server time being drawn, in seconds of simulation steps.
        public double Render=>render;
        public long Step=>(long)Math.Floor(render/StepSeconds);
        public int Fraction=>(int)Math.Clamp((render/StepSeconds-Math.Floor(render/StepSeconds))*1000,0,999);

        public void Reset(){started=false;count=next=0;Newest=-1;Delay=Floor;Jitter=0;}

        public void Observe(long step,double now)
        {
            if(step<=Newest&&started)return;
            Newest=step;
            double sample=now-step*StepSeconds;
            if(!started||Math.Abs(sample-offset)>.5)
            {
                started=true;offset=sample;count=next=0;Jitter=0;Delay=Floor;
                render=step*StepSeconds-Delay;
                return;
            }
            // Follow the fastest path at once and drift toward slower ones, so a route change is absorbed.
            offset=sample<offset?sample:offset+(sample-offset)*.01;
            late[next]=(float)Math.Max(0,sample-offset);
            next=(next+1)%late.Length;count=Math.Min(count+1,late.Length);
            Array.Copy(late,sorted,count);Array.Sort(sorted,0,count);
            Jitter=sorted[Math.Min(count-1,(int)(count*.95f))];
            float wanted=Math.Clamp(SampleGap+Jitter+Margin,Floor,Ceiling);
            // Grow at once when frames arrive late. Shrink slowly so the picture never jumps forward.
            Delay=wanted>Delay?wanted:Delay+(wanted-Delay)*.02f;
        }

        // Advance the drawn time. Playback speed changes by at most 5% to absorb a new delay.
        public void Advance(float dt,double now)
        {
            if(!started)return;
            double target=now-offset-Delay;
            double error=target-render;
            if(Math.Abs(error)>.25){render=target;return;}
            render+=dt*(1+Math.Clamp(error*4,-.05,.05));
        }

        // True when the drawn time has passed the newest sample and positions must be extrapolated.
        public bool Starved(){bool dry=started&&render>Newest*StepSeconds+.0005;if(dry)Underruns++;return dry;}
    }
}

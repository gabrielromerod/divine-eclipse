using System;

namespace DivineEclipse.Arena
{
    // Step-stamped positions of one remote unit. Reading between two samples by server time gives
    // even motion whatever the arrival rhythm was. Display only: it never feeds a combat rule.
    public sealed class InterpolationBuffer
    {
        const int Size=8;
        public const float MaxExtrapolation=.1f,Jump=2f;
        readonly long[] steps=new long[Size];
        readonly GroundPoint[] points=new GroundPoint[Size];
        int end,count;

        public bool Empty=>count==0;
        public void Reset(){end=count=0;}

        public void Add(long step,GroundPoint point)
        {
            if(count>0)
            {
                int last=(end+Size-1)%Size;
                if(step<=steps[last])return;
                // A respawn or dash is shown at once, never as a slide across the arena.
                if(point.Distance(points[last])>Jump)Reset();
            }
            steps[end]=step;points[end]=point;
            end=(end+1)%Size;count=Math.Min(count+1,Size);
        }

        // Position at a server time in seconds. Past the newest sample it continues the last
        // movement for at most MaxExtrapolation, through the surface so it cannot enter a wall.
        public GroundPoint At(double time,IArenaSurface surface,bool moving)
        {
            int newest=(end+Size-1)%Size;
            double head=steps[newest]*(double)NetClock.StepSeconds;
            if(count==1)return points[newest];
            if(time>=head)
            {
                int before=(newest+Size-1)%Size;
                double span=(steps[newest]-steps[before])*(double)NetClock.StepSeconds;
                float ahead=(float)Math.Min(time-head,MaxExtrapolation);
                if(!moving||span<=0||ahead<=0)return points[newest];
                var velocity=(points[newest]-points[before])*(float)(1/span);
                return surface.Move(points[newest],velocity*ahead);
            }
            for(int i=1;i<count;i++)
            {
                int b=(end+Size-i)%Size,a=(b+Size-1)%Size;
                double from=steps[a]*(double)NetClock.StepSeconds,to=steps[b]*(double)NetClock.StepSeconds;
                if(time<from)continue;
                float t=(float)((time-from)/(to-from));
                return points[a]+(points[b]-points[a])*t;
            }
            return points[(end+Size-count)%Size];
        }
    }
}

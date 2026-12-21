using UnityEngine;

namespace DivineEclipse.Arena
{
    // Visual history only. Store actual displacement after local collision checks.
    public sealed class MotionWindow
    {
        readonly GroundPoint[] distances=new GroundPoint[64];
        readonly float[] spans=new float[64];
        int end,count;
        // Longest stretch of own movement replayed on top of a server position.
        public float Limit=.20f;
        public void Clear(){end=count=0;}
        public void Record(GroundPoint distance,float seconds)
        {
            if(seconds<=0)return;
            distances[end]=distance;spans[end]=seconds;
            end=(end+1)%64;count=Mathf.Min(count+1,64);
        }
        public GroundPoint Recent(float seconds)
        {
            float left=Mathf.Clamp(seconds,0,Limit);
            GroundPoint moved=default;
            for(int i=1;i<=count && left>0;i++)
            {
                int n=(end+64-i)%64;
                moved+=distances[n]*Mathf.Min(1,left/spans[n]);
                left-=spans[n];
            }
            return moved;
        }
        public static GroundPoint Correction(GroundPoint error,float dt)
        {
            float gap=error.Length;
            if(gap<=.025f)return default;
            return error*((1-Mathf.Exp(-(gap>.65f?18:9)*dt))*(gap-.025f)/gap);
        }
    }

    public sealed class FrameBudget
    {
        float elapsed;
        int frames,slow,fast;
        public int Tier {get;private set;}
        public void Reset(){elapsed=0;frames=slow=fast=Tier=0;}
        public bool Sample(float dt,int target)
        {
            if(dt<=0||dt>.25f)return false;
            elapsed+=dt;frames++;
            if(elapsed<1)return false;
            float fps=frames/elapsed;
            elapsed=0;frames=0;
            slow=fps<target*.86f?slow+1:0;
            fast=fps>=target*.96f?fast+1:0;
            if(slow>=2&&Tier<2)Tier++;
            else if(fast>=10&&Tier>0)Tier--;
            else return false;
            slow=fast=0;
            return true;
        }
    }
}

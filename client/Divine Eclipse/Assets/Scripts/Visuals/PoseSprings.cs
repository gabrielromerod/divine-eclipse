using UnityEngine;

namespace DivineEclipse.Visuals
{
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public static partial class MotionQuality
    {
        static UnityEngine.Rendering.RenderPipelineAsset previous;
        static int level=-1;
        static bool detailed;
        public static bool Detailed
        {
            get
            {
                int current=QualitySettings.GetQualityLevel();
                var pipeline=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline;
                if(current!=level || !ReferenceEquals(pipeline,previous))
                {
                    level=current;
                    previous=pipeline;
                    // Standalone Play Mode can remove the Mobile/Web names.
                    // Respect the applied asset when previewing a budget profile.
                    var key=pipeline?pipeline.name:QualitySettings.names[level];
                    detailed=key=="Desktop_RPAsset" || key=="PC_RPAsset" || key=="Desktop" || key=="PC";
                }
                return detailed;
            }
        }
        public static float Step(bool full)=>full?1f/60:1f/24;
    }

    // Implicit spring with angular frequency in radians/s. Sample between two
    // fixed integration steps so low quality cloth doesn't jump at display rate.
    internal struct AngularSpring
    {
        Vector2 last,position,velocity;
        public Vector2 Sample(float t)=>Vector2.LerpUnclamped(last,position,t);
        public void Impulse(float amount)=>velocity.x+=amount;
        public void Advance(Vector2 target,float frequency,float damping,float dt)
        {
            last=position;
            float f=frequency*dt;
            velocity=(velocity+frequency*f*(target-position))/(1+2*damping*f+f*f);
            position+=dt*velocity;
        }
    }

    // Simulate in the character frame, after the Humanoid and foot corrections.
    // All offsets are relative to this frame's animation and are undone before
    // the next Animator tick. Accessories never touch the hand or IK chains.
    public sealed class PoseSprings
    {
        struct Attachment
        {
            public Transform joint;
            public Quaternion local;
            public AngularSpring spring;
        }
        readonly Attachment[] parts=new Attachment[8];
        readonly Transform root,thread;
        Vector3 lastPosition,forward,stringHome;
        float time,phase,remaining,speed,turn,acceleration,drive;
        bool restored=true,started,full;
        AngularSpring slack;
        public int SolvedBones=>(full?8:4)+(thread?1:0);
        public int Steps { get; private set; }
        public float SlackMetres { get; private set; }

        public PoseSprings(Transform model,int seed,bool bow)
        {
            root=model;
            phase=seed*1.781f;
            foreach(var joint in root.GetComponentsInChildren<Transform>(true))
            {
                int i=joint.name switch
                {
                    "CapeL"=>0, "CapeR"=>1, "CordL"=>2, "CordR"=>3,
                    "LockL"=>4, "LockR"=>5, "StripL"=>6, "StripR"=>7, _=>-1
                };
                if(i>=0)parts[i].joint=joint;
                if(bow && joint.name=="Thread")thread=joint;
            }
        }

        public void Restore()
        {
            if(restored)return;
            for(int i=0;i<parts.Length;i++)
                if(parts[i].joint)parts[i].joint.localRotation=parts[i].local;
            if(thread)thread.localPosition=stringHome;
            restored=true;
        }

        public void Release(int slot)
        {
            drive=1;
            if(thread && (slot==0 || slot==2))slack.Impulse(-3.6f);
        }

        public void Advance(float dt,bool snap,bool detailed)
        {
            Restore();
            if(!started || full!=detailed || snap)
            {
                started=true;full=detailed;time=remaining=speed=turn=drive=0;
                lastPosition=root.position;forward=root.forward;
                for(int i=0;i<parts.Length;i++)parts[i].spring=default;
                slack=default;
            }
            dt=Mathf.Clamp(dt,0,.1f);
            if(dt>.00001f)
            {
                var delta=root.position-lastPosition;
                delta.y=0;
                float next=Mathf.Clamp01(delta.magnitude/(dt*5.8f));
                acceleration=Mathf.Clamp((next-speed)/dt,-5,5);
                speed=Mathf.Lerp(speed,next,1-Mathf.Exp(-10*dt));
                float yaw=Vector3.Cross(forward,root.forward).y/dt;
                turn=Mathf.Lerp(turn,Mathf.Clamp(yaw*.25f,-1,1),1-Mathf.Exp(-12*dt));
            }
            lastPosition=root.position;forward=root.forward;
            float h=MotionQuality.Step(full);
            remaining+=dt;
            while(remaining>=h)
            {
                remaining-=h;
                time+=h;
                Steps++;
                float gust=Mathf.Sin(time*3.9f+phase)+.27f*Mathf.Sin(time*7.4f+phase);
                float lean=turn*7+gust*1.17f;
                float flare=drive*8+acceleration*.44f;
                for(int side=0;side<(full?2:1);side++)
                {
                    float ripple=Mathf.Sin(time*12.4f+phase+side*1.15f);
                    float step=Mathf.Sin(phase+time*10.47f+side*Mathf.PI);
                    float sweep=gust+.68f*ripple*speed;
                    // Positive pitch swings the mantle backward. The front tabs
                    // lift away from the thigh. Each range leaves its seam anchored.
                    parts[side].spring.Advance(new Vector2(1.7f+speed*14+flare+sweep*1.6f,lean),16,.62f,h);
                    parts[2+side].spring.Advance(new Vector2(2.4f+sweep*2+flare*.35f+speed*4,lean*.8f),23,.44f,h);
                    parts[4+side].spring.Advance(new Vector2(2+speed*6+flare*.43f+sweep,lean*.52f),19,.54f,h);
                    parts[6+side].spring.Advance(new Vector2(-1-speed*(4+4*step)-flare*.4f,-lean*.35f),29,.57f,h);
                }
                if(thread)slack.Advance(Vector2.zero,full?54:36,.19f,h);
                drive*=Mathf.Exp(-10*h);
            }
        }

        public void Apply()
        {
            if(!restored || !started)return;
            restored=false;
            float alpha=remaining/MotionQuality.Step(full);
            var pitch=root.right;var side=root.forward;
            for(int i=0;i<parts.Length;i++)
            {
                ref var item=ref parts[i];
                if(!item.joint)continue;
                item.local=item.joint.localRotation;
                Vector2 bend=parts[full?i:i&~1].spring.Sample(alpha);
                float angle=i>=6?Mathf.Clamp(bend.x,-11,0):Mathf.Clamp(bend.x,0,i<2?24:12);
                item.joint.rotation=Quaternion.AngleAxis(Mathf.Clamp(bend.y,-8,8),side)
                    *Quaternion.AngleAxis(angle,pitch)*item.joint.rotation;
            }
            if(thread)
            {
                stringHome=thread.localPosition;
                SlackMetres=Mathf.Clamp(slack.Sample(alpha).x,-.033f,.033f);
                thread.position+=thread.up*SlackMetres;
            }
        }
    }
}

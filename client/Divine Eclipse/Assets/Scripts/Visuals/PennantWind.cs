using UnityEngine;

namespace DivineEclipse.Visuals
{
    // Three short links below a fixed crossbar. Skinned folds deform the lit
    // textile and its caster together. The pole is static and keeps its bake.
    [DisallowMultipleComponent]
    public sealed class PennantWind : MonoBehaviour
    {
        public Transform[] warp;
        public SkinnedMeshRenderer cloth;
        readonly AngularSpring[] motion=new AngularSpring[3];
        readonly Quaternion[] rest=new Quaternion[3];
        float phase,residual;
        bool ready;
        void OnEnable()
        {
            if(!cloth)return;
            Initialize();
        }
        void Initialize()
        {
            for(int j=0;j<3;j++)rest[j]=warp[j].rotation;
            phase=transform.position.x*.42f+transform.position.z*.33f;
            ready=true;
        }
        void LateUpdate()
        {
            if(cloth.isVisible)Sample(Time.time,Time.deltaTime,MotionQuality.Detailed);
        }
        public void Sample(float time,float dt,bool full)
        {
            if(!ready)Initialize();
            float step=MotionQuality.Step(full);
            residual+=Mathf.Clamp(dt,0,.1f);
            while(residual>=step)
            {
                residual-=step;
                for(int j=0;j<(full?3:2);j++)
                {
                    float a=phase+(time-residual)*4.2f-j*.88f;
                    var gust=new Vector2(4+3.2f*Mathf.Sin(a)+1.2f*Mathf.Cos(2.4f*a),Mathf.Sin(a*.71f)*3.6f);
                    motion[j].Advance(gust,15+j*5,.53f,step);
                }
            }
            Quaternion total=Quaternion.identity;
            for(int j=0;j<3;j++)
            {
                var angle=motion[!full&&j==2?1:j].Sample(residual/step);
                total*=Quaternion.AngleAxis(angle.x,transform.right)*Quaternion.AngleAxis(angle.y,transform.forward);
                warp[j].rotation=total*rest[j];
            }
        }
    }
}

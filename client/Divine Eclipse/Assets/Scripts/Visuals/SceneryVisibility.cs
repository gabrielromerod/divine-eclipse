using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace DivineEclipse.Visuals
{
    // A single long river or triangular floor can pass ordinary frustum
    // culling even when every triangle is in another region. Keep conservative
    // spans for large surfaces, including the motion envelope. Leave every
    // shadow caster in Unity's normal list for stable cascade precision.
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class SceneryVisibility : MonoBehaviour
    {
        [Serializable]
        public struct Strip
        {
            public MeshRenderer part;
            public float left;
            public Vector2[] spans;
            public const float Width=5;
            public bool Overlaps(Vector3 at,float w,float h)
            {
                int first=Mathf.Max(0,Mathf.FloorToInt((at.x-w-left)/Width));
                int end=Mathf.Min(spans.Length,Mathf.FloorToInt((at.x+w-left)/Width)+1);
                for(int i=first;i<end;i++)
                    if(spans[i].x<=at.y+h && spans[i].y>=at.y-h)return true;
                return false;
            }
        }

        public Quaternion view;
        public Strip[] entries=Array.Empty<Strip>();
        MeshRenderer[] hidden;
        Camera current;
        int count;
        public int LastCulled { get; private set; }

        void OnEnable()
        {
            RenderPipelineManager.beginCameraRendering+=Begin;
            RenderPipelineManager.endCameraRendering+=End;
        }
        void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering-=Begin;
            RenderPipelineManager.endCameraRendering-=End;
            Restore();
        }
        void Restore()
        {
            while(count>0)
            {
                var part=hidden[--count];
                if(part)part.forceRenderingOff=false;
            }
            current=null;
        }
        void Begin(ScriptableRenderContext context,Camera lens)
        {
            if(!lens || !lens.orthographic || lens.cameraType!=CameraType.Game || current ||
                lens.stereoEnabled || entries.Length==0 ||
                Mathf.Abs(Quaternion.Dot(lens.transform.rotation,view))<.9999999f)return;
            var m=lens.projectionMatrix;
            // Preview cameras with a shifted or oblique projection use native bounds.
            if(Mathf.Abs(m.m03)+Mathf.Abs(m.m13)+Mathf.Abs(m.m01)+Mathf.Abs(m.m10)>.0001f)return;
            if(hidden==null || hidden.Length<entries.Length)hidden=new MeshRenderer[entries.Length];
            current=lens;
            var center=Quaternion.Inverse(view)*lens.transform.position;
            float w=1/Mathf.Abs(m.m00)+.25f,h=1/Mathf.Abs(m.m11)+.25f;
            foreach(ref readonly var section in entries.AsSpan())
            {
                if(section.Overlaps(center,w,h))continue;
                var r=section.part;
                if(!r || r.forceRenderingOff || r.shadowCastingMode!=ShadowCastingMode.Off)continue;
                hidden[count++]=r;
                r.forceRenderingOff=true;
            }
            LastCulled=count;
        }
        void End(ScriptableRenderContext context,Camera lens)
        {
            if(lens==current)Restore();
        }
    }
}

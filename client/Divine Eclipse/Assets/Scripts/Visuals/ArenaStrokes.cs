using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DivineEclipse.Visuals
{
    // One transient, vertex-coloured mesh for near-surface contact and ribbons.
    // Only the animated skins cast a character silhouette into the shadow map.
    public sealed class ArenaStrokes : System.IDisposable
    {
        readonly GameObject host;
        readonly Mesh mesh;
        readonly List<Vector3> points=new List<Vector3>(1024);
        readonly List<Color32> colors=new List<Color32>(1024);
        readonly List<int> indices=new List<int>(3072);
        public int Triangles=>indices.Count/3;
        public ArenaStrokes(Transform parent,Material material)
        {
            host=new GameObject("Pose contacts and ribbons");
            host.transform.SetParent(parent,true);
            mesh=new Mesh{name="Moving surface details"};
            mesh.MarkDynamic();
            host.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=host.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            renderer.lightProbeUsage=LightProbeUsage.Off;
            renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
            renderer.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
            renderer.sharedMaterial=material;
        }
        int Add(Vector3 p,Color32 c)
        {
            points.Add(p);colors.Add(c);return points.Count-1;
        }
        void Tri(int a,int b,int c)
        {
            indices.Add(a);indices.Add(b);indices.Add(c);
        }
        public void Quad(Vector3 p,Vector3 q,Vector3 r,Vector3 s,Color a,Color b)
        {
            var start=Add(p,a);Add(q,a);Add(r,b);Add(s,b);
            Tri(start,start+1,start+2);Tri(start,start+2,start+3);
        }
        public Vector3 View { get; set; }=Quaternion.Euler(40,-45,0)*Vector3.forward;
        public static Color Opacity(Color c,float alpha)
        {
            c.a*=Mathf.Clamp01(alpha);
            return c;
        }
        public Vector3 Across(Vector3 axis)
        {
            var n=Vector3.Cross(axis,View);
            return n.sqrMagnitude>.0000001f?n.normalized:Vector3.right;
        }
        public void Beam(Vector3 a,Vector3 b,float start,float end,Color c,Color d)
        {
            var n=Across(b-a)*.5f;
            Quad(a-n*start,a+n*start,b+n*end,b-n*end,c,d);
        }
        public void Core(Vector3 a,Vector3 b,float size,Color tint,float fade)
        {
            var halo=Opacity(tint,fade*.34f);
            Beam(a,b,size*2.7f,size*1.96f,halo,halo);
            Beam(a,b,size,size*.53f,Opacity(tint,fade),Opacity(Color.white,fade));
        }
        // Deterministic bends, with the endpoints on the supplied sockets.
        public void Fork(Vector3 a,Vector3 b,float width,float scatter,float phase,Color tint,float fade,int steps)
        {
            var previous=a;
            var side=Across(b-a);
            var other=Vector3.Cross(side,(b-a).normalized);
            for(int j=1;j<=steps;j++)
            {
                float t=j/(float)steps;
                float k=phase+j*15.17f;
                Vector3 p=j==steps?b:Vector3.Lerp(a,b,t)+scatter*(
                    side*(Mathf.Sin(k)+.42f*Mathf.Cos(k*2.11f))+other*.63f*Mathf.Cos(k*1.73f));
                Core(previous,p,width*(1.07f-t*.33f),tint,fade);
                previous=p;
            }
        }
        public void Flash(Vector3 p,Color tint,float size,float strength)
        {
            var right=Across(Vector3.up);
            var up=Vector3.Cross(right,View);
            for(int i=0;i<4;i++)
            {
                var line=(i%2==0?up:right)*(i<2?1:-1);
                Beam(p,p+line*size,size*.39f,0,Opacity(tint,.54f*strength),Opacity(tint,0));
                Beam(p,p+line*size*.73f,size*.17f,0,Opacity(Color.white,strength),Opacity(tint,.24f*strength));
            }
        }
        public void Sparks(Vector3 p,Color c,float t,float size,int count)
        {
            for(int i=0;i<count;i++)
            {
                float angle=i*2.4f;
                var dir=new Vector3(Mathf.Cos(angle),.8f+.5f*Mathf.Sin(i*3.5f),Mathf.Sin(angle));
                Vector3 point=p+size*(dir*(t+.07f)-Vector3.up*t*t*.74f);
                Beam(point,point+dir*(.14f*size*(1-t)),.036f,0,Opacity(Color.white,1-t),Opacity(c,.94f*(1-t)));
            }
        }
        public void Contact(PoseFooting fit)
        {
            for(int k=0;k<fit.ActivePads;k++)
            {
                var pad=fit.pads[k];
                if(pad.lift>.09f || pad.outline.Length<3)continue;
                Vector3 p=pad.contact+Vector3.up*.003f;
                var frame=pad.bone.localToWorldMatrix;
                var mid=Vector3.zero;
                foreach(var v in pad.outline)mid+=frame.MultiplyPoint3x4(v);
                mid=mid/pad.outline.Length;
                // Project the current contour onto its contact plane. Limit
                // the penumbra at a riser rather than bridging two stairs.
                var move=Vector3.ClampMagnitude(Vector3.ProjectOnPlane(mid-p,pad.normal),.19f);
                var shade=new Color32(12,7,26,(byte)(92*Mathf.Clamp01(1-pad.lift/.09f)));
                int pivot=Add(p+move,shade);
                shade.a=0;
                for(int j=0;j<pad.outline.Length;j++)
                {
                    Vector3 offset=Vector3.ProjectOnPlane(frame.MultiplyPoint3x4(pad.outline[j])-mid,pad.normal);
                    var point=p+move+Vector3.ClampMagnitude(offset+offset.normalized*.116f,.37f);
                    float floor;
                    if(fit.tiles==null || !fit.tiles.TryHeight(point,float.MaxValue,out floor))
                        floor=PoseFooting.Surface(point,out var hit)?hit.point.y:float.NegativeInfinity;
                    if(Mathf.Abs(floor-point.y)>.031f)point=Vector3.Lerp(p,point,.36f);
                    Add(point,shade);
                    Tri(pivot,pivot+1+j,pivot+1+(j+1)%pad.outline.Length);
                }
            }
        }
        public void Begin()
        {
            points.Clear();colors.Clear();indices.Clear();
        }
        public void Finish()
        {
            mesh.Clear(false);
            if(indices.Count>0)
            {
                mesh.SetVertices(points);
                mesh.SetColors(colors);
                mesh.SetTriangles(indices,0,true);
            }
        }
        public void Dispose()
        {
            if(Application.isPlaying){Object.Destroy(mesh);Object.Destroy(host);}
            else{Object.DestroyImmediate(mesh);Object.DestroyImmediate(host);}
        }
    }
}

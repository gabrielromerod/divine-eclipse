using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;

namespace DivineEclipse.Menu
{
    // One dynamic, depth-tested mesh for the four colors of light. Each
    // ribbon has a soft falloff across its width. Sparks are camera-facing.
    sealed class Ribbons:IDisposable
    {
        readonly Transform eye;
        readonly Mesh mesh;
        readonly Material material;
        readonly List<Vector3> points=new(5200);
        readonly List<Vector2> tex=new(5200);
        readonly List<Color> colors=new(5200);
        readonly List<int> faces=new(7800);
        Vector3 side,up;
        readonly MeshRenderer renderer;

        public Ribbons(Transform parent,Camera camera)
        {
            eye=camera.transform;
            var item=new GameObject("DE_Corona");
            item.transform.SetParent(parent,true);
            material=new Material(Resources.Load<Shader>("Journey/Firelight"));
            mesh=new Mesh {name="Sparks and inlay"};
            mesh.MarkDynamic();
            item.AddComponent<MeshFilter>().sharedMesh=mesh;
            renderer=item.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;renderer.sharedMaterial=material;
        }
        public void Begin()
        {
            points.Clear();tex.Clear();colors.Clear();faces.Clear();
        }
        public void Orient()
        {
            up=eye.up;side=eye.right;
        }
        public void End()
        {
            renderer.enabled=points.Count>0;
            if(points.Count==0)return;
            mesh.Clear(false);mesh.SetVertices(points);mesh.SetUVs(0,tex);
            mesh.SetColors(colors);mesh.SetTriangles(faces,0);
        }
        void Add(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float v,Color tint,float opacity)
        {
            int i=points.Count;
            points.Add(a);points.Add(b);points.Add(c);points.Add(d);
            tex.Add(new Vector2(-1,-v));tex.Add(new Vector2(1,-v));
            tex.Add(new Vector2(1,v));tex.Add(new Vector2(-1,v));
            tint.a=opacity;
            for(int n=0;n<4;n++)colors.Add(tint);
            faces.Add(i);faces.Add(i+1);faces.Add(i+2);
            faces.Add(i);faces.Add(i+2);faces.Add(i+3);
        }
        public void Flicker(Vector3 p,float r,Color tint,float alpha,float stretch=1)
        {
            var x=side*r;var y=up*r*stretch;
            Add(p-x-y,p+x-y,p+x+y,p-x+y,1,tint,alpha);
        }
        public void Ray(Vector3 a,Vector3 b,float width,Color tint,float strength)
        {
            var n=Vector3.Cross(eye.position-a,b-a).normalized*width;
            Add(a-n,a+n,b+n,b-n,0,tint,strength);
        }
        public void Ring(Vector3 p,float r,Color tint,float alpha,float roll,int style=0)
        {
            Vector3 x=style!=1?Vector3.right:side;
            Vector3 y=style!=1?Vector3.forward:up;
            Vector3 last=p;
            for(int i=0;i<=80;i++)
            {
                float w=2*PI*i/80+roll;
                var axis=x*Cos(w)+y*Sin(w);
                var pt=p+axis*r;
                if(i!=0)Ray(last,pt,r*.031f,tint,alpha*.57f);
                if(style!=2&&i%5==0&&i<80)
                    Ray(pt,pt+axis*r*(i%10==0?.22f:.105f),r*.024f,tint,alpha);
                last=pt;
            }
        }
        public void River(Vector3 a,Vector3 b,float t,Color dye,float w,float energy,int seed)
        {
            Vector3 now=a;
            for(int i=1;i<=35;i++)
            {
                float k=i/35f;
                float angle=k*9+seed+.96f*t;
                float h=Sin(k*PI);
                Vector3 tip=Vector3.Lerp(a,b,k)+
                    (up*(1+.28f*Cos(angle))+.28f*side*Sin(angle))*h*w;
                float beam=Repeat(k-t*.86f+seed*.2f,1);
                float light=Exp(-Abs(beam-.65f)*14);
                Ray(now,tip,w*.088f,dye,energy*(.29f+.53f*light));
                if(light>.45f)Flicker(tip,w*.165f,dye,light*energy);
                now=tip;
            }
        }
        public void Vow(Vector3 at,float t,Color dye,float energy)
        {
            if(energy<.001f)return;
            Ring(at+Vector3.up*.06f,1.40f,dye,energy,t*.46f);
            for(int j=0;j<2;j++)
            {
                var prior=at;
                for(int i=0;i<=56;i++)
                {
                    float f=i/56f;
                    float angle=t*3.62f+j*PI-f*4.7f;
                    float radius=Lerp(1.33f,.80f,f);
                    var p=at+new Vector3(radius*Sin(angle),.18f+f*2.86f,radius*Cos(angle));
                    if(i>0)Ray(prior,p,.035f,dye,energy*.58f*Sin(f*PI));
                    prior=p;
                }
            }
            for(int i=0;i<60;i++)
            {
                float h=Repeat(i*.7321f+t*(.32f+.012f*(i%11)),1);
                float a=i*2.39996f+t*1.42f;
                float r=.77f+.102f*(i%10);
                var center=at+new Vector3(r*Sin(a),.01f+3.5f*h,r*Cos(a));
                Flicker(center,.018f+.01f*(i%5),dye,energy*Sin(h*PI),2.45f);
            }
        }
        public void Dispose()
        {
            if(mesh)Object.Destroy(mesh);
            if(material)Object.Destroy(material);
        }
    }
}

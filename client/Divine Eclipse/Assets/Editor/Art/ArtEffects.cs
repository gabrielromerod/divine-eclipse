using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        const string Config="Assets/Editor/Art/AbilityPreviews.json";
        [Serializable] public class Preview
        {
            public string god,realm,role,slot,ability,shape,accent,light,preview;
            public float meters,warning;
            public string ID => $"DE_VFX_{god}_{slot}";
            public string Folder => $"{Root}/VFX/{realm}/{god}";
            public string Asset => $"{Folder}/{ID}.prefab";
            public string Icon => $"{Root}/UI/AbilityIcons/DE_Icon_{god}_{slot}.png";
            public bool Trace => shape=="Line"||shape=="Sweep";
            public float Distance => Trace?meters:0;
            public Vector3 Center => Vector3.forward*Distance;
            public int Index => Array.IndexOf(new[]{"Basic","H1","H2","Ultimate"},slot);
            public void Check()
            {
                float expected=Index==0?(role=="Mage"?8:role=="Support"?7:2.5f):
                    shape=="Ultimate"?5:shape=="Area"?3:shape=="Line"?12:shape=="Guard"?meters:0;
                Require(Mathf.Approximately(meters,expected)&&meters>0 && Index>=0 && warning>0,ID+" dimensions");
                Require(!string.IsNullOrEmpty(ability) && preview.Contains("provisional"),ID+" provenance");
            }
        }
        [Serializable] public class PreviewList {public Preview[] items;}
        public static Preview[] Abilities(string only=null)
        {
            var all=JsonUtility.FromJson<PreviewList>(File.ReadAllText(Config)).items;
            var rows=all.Where(x=>string.IsNullOrEmpty(only)||x.god==only).ToArray();
            Require(rows.Length>0 && rows.Select(s=>s.ID).Distinct().Count()==rows.Length,"ability IDs");
            foreach(var x in rows)x.Check();
            return rows;
        }
        static Color Tint(string hex)
        {
            Require(ColorUtility.TryParseHtmlString("#"+hex,out var color),hex);
            return color;
        }
        static Material Stamp(string dir,string id,Dictionary<string,Material> cache)
        {
            var file=$"{dir}/{id}.mat";
            if(cache.TryGetValue(file,out var cached))return cached;
            var tex=Texture($"{dir}/{id}.png",false,256);
            var mat=new Material(Load<Shader>($"{Root}/VFX/DE_Additive.shader")){name=id};
            mat.SetTexture("_BaseMap",tex);
            cache[file]=Save(mat,file);
            Record(id+" · Material","Generated",file);
            return cache[file];
        }
        // One burst per emitter. The local +Z axis is the aim direction. No runtime script is needed.
        static ParticleSystem Burst(GameObject owner,string name,Material mat,Vector3 at,Color tint,float delay,
            float duration,float width,float depth,int count=1,float speed=0,float angle=0,bool floor=true,
            float spin=0,float expansion=0,float scatter=0)
        {
            var go=new GameObject(name);
            go.transform.SetParent(owner.transform,false);
            go.transform.localPosition=at;
            var sys=go.AddComponent<ParticleSystem>();
            sys.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            sys.useAutoRandomSeed=false;sys.randomSeed=(uint)(43+owner.transform.childCount*179+Mathf.RoundToInt(delay*100));
            var main=sys.main;
            main.playOnAwake=true;main.loop=false;main.duration=duration+.025f;
            main.simulationSpace=ParticleSystemSimulationSpace.Local;
            main.startDelay=delay;main.startLifetime=duration;main.startColor=tint;
            main.startRotation=angle*Mathf.Deg2Rad;
            main.startSpeed=speed;main.maxParticles=count;
            main.scalingMode=ParticleSystemScalingMode.Hierarchy;
            main.cullingMode=ParticleSystemCullingMode.AlwaysSimulate;
            // Unity's horizontal billboard scales each edge by 1 / sqrt(2). Verify baked
            // world-space edges on the 1 m grid, independent of emitter rotation.
            if(floor){width*=Mathf.Sqrt(2f);depth*=Mathf.Sqrt(2f);}
            main.startSize3D=true;main.startSizeX=width;main.startSizeY=depth;main.startSizeZ=width;
            var shape=sys.shape;shape.enabled=scatter>0;
            if(scatter>0)
            {
                shape.shapeType=ParticleSystemShapeType.Hemisphere;
                shape.rotation=new Vector3(-90,0,0);shape.radius=scatter;
                shape.radiusThickness=.85f;
            }
            var emission=sys.emission;
            emission.enabled=true;emission.rateOverTime=0;
            emission.SetBursts(new[]{new ParticleSystem.Burst(0,(short)count)});
            var fade=sys.colorOverLifetime;
            var grad=new Gradient();
            grad.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
                new[]{new GradientAlphaKey(.55f,0),new GradientAlphaKey(1,.14f),new GradientAlphaKey(.95f,.63f),new GradientAlphaKey(0,1)});
            fade.enabled=true;fade.color=grad;
            if(spin!=0)
            {
                var s=sys.rotationOverLifetime;s.enabled=true;s.z=spin;
            }
            if(expansion!=0)
            {
                var s=sys.sizeOverLifetime;s.enabled=true;
                s.size=new ParticleSystem.MinMaxCurve(1f,AnimationCurve.EaseInOut(0,1-expansion,1,1));
            }
            var ren=sys.GetComponent<ParticleSystemRenderer>();
            ren.sharedMaterial=mat;ren.maxParticleSize=2;
            ren.renderMode=floor?ParticleSystemRenderMode.HorizontalBillboard:ParticleSystemRenderMode.Billboard;
            ren.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            ren.receiveShadows=false;ren.lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.Off;
            ren.reflectionProbeUsage=UnityEngine.Rendering.ReflectionProbeUsage.Off;
            return sys;
        }
        static void Effect(Preview x,Dictionary<string,Material> cache)
        {
            var owner=new GameObject(x.ID);
            try
            {
                Material Part(string n)=>Stamp($"{Root}/VFX/{x.realm}/Marks",$"DE_{x.realm}_{n}",cache);
                var seal=Stamp(x.Folder,$"DE_{x.god}_{x.slot}_Seal",cache);
                string motif=$"DE_{x.god}_Field";
                var field=File.Exists($"{x.Folder}/{motif}.png")?Stamp(x.Folder,motif,cache):Part("Burst");
                float reach=x.meters,t=x.warning;
                int i=x.Index;
                int signature=1+x.god.Select(c=>(int)c).Sum()%7;
                var hot=Tint(x.light);var warm=Tint(x.accent);
                var pale=Color.Lerp(hot,Color.white,.42f);
                var at=x.Center+Vector3.up*.075f;
                var circle=Part("Ring");
                float size=x.Trace?(i==0?1.72f:2.4f):reach*2;
                var dir=i%2==0?1:-1;
                if(x.Trace)
                {
                    float width=x.shape=="Sweep"?3.1f:2.10f+1.3f*i;
                    Burst(owner,"Reach",Part(x.shape=="Sweep"?"Sweep":"Path"),Vector3.forward*(reach*.5f)+Vector3.up*.045f,hot,0,t+.09f,width,reach);
                    Burst(owner,"Destination",circle,at,warm,0,t+.15f,size,size,spin:dir*.77f);
                    if(x.shape!="Sweep")
                    {
                    // A moving spark crosses a ranged trace while the destination is still visible.
                    var bolt=Burst(owner,"Travel",Part("Spark"),Vector3.up*.38f,pale,0,t,.35f,.8f,
                        floor:false,spin:dir*3);
                    var velocity=bolt.velocityOverLifetime;velocity.enabled=true;
                    velocity.space=ParticleSystemSimulationSpace.Local;
                    velocity.z=reach/t;
                    }
                }
                else
                {
                    Burst(owner,"Boundary",circle,at,hot,0,t+.24f,size,size,spin:dir*.38f);
                    Burst(owner,"Charge",field,at,warm,0,t,size*.97f,size*.97f,spin:dir*1.1f,expansion:.84f);
                }
                float sign=x.Trace?size*.81f:Mathf.Min(size*.57f,3.35f);
                Burst(owner,"Emblem",seal,at+Vector3.up*.17f,pale,0,t+.35f,sign,sign,floor:false,expansion:.36f);
                Burst(owner,"Impact",field,at,hot,t,.36f,size,size,angle:signature*14,spin:dir*1.35f,expansion:.74f);
                Burst(owner,"Flare",Part("Halo"),at+Vector3.up*.3f,warm,t,.31f,size*.74f,size*.74f,floor:false);
                Burst(owner,"Fragments",Part("Spark"),at,warm,t,.49f,.126f+i*.053f,.31f+.092f*i,
                    count:5+i*3+signature%3,speed:Mathf.Min(7.8f,size*1.38f),floor:false,spin:dir*4,scatter:sign*.24f);
                if(i==3||x.shape=="Guard")
                    Burst(owner,"Crown",Part("Ring"),at+Vector3.up*.48f,pale,t,.46f,size*.73f,size*.73f,spin:-1,expansion:.49f);
                Require(PrefabUtility.SaveAsPrefabAsset(owner,x.Asset)!=null,x.Asset);
                Record($"{x.god} · {x.slot} · VFX","Built",x.Asset);
            }
            finally {Object.DestroyImmediate(owner);}
        }
        [MenuItem("Divine Eclipse/Art/Build effects")]
        public static void AllEffects()=>BuildEffects();
        public static string BuildEffects(string only=null)
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var rows=Abilities(only);
            var cache=new Dictionary<string,Material>();
            foreach(var row in rows)Effect(row,cache);
            AssetDatabase.SaveAssets();
            return rows.Length+" standalone effects";
        }
        public static string ImportIcons(string only=null)
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var rows=Abilities(only);
            foreach(var row in rows)
            {
                var tex=Texture(row.Icon,true,256);Load<Sprite>(row.Icon);
                Require(tex.width==256 && tex.height==256,row.Icon);
                Record($"{row.god} · {row.slot} · Icon","Sprite 256 px",row.Icon);
            }
            return rows.Length+" sprites";
        }
    }
}

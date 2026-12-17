using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        [Serializable] public class LightSample
        {
            public string region,profile;
            public Vector3 point;
            public Color incident;
            public float temperature,tint,mean8BitDelta;
        }
        [Serializable] public class BakedMap
        {
            public string asset,format;
            public int receivers,width,height;
        }
        [Serializable] public class LightReport
        {
            public string unity,quality,sky,reflection,lightingData,mode,lightmapper;
            public int probeCount,probeReceivers,realtime,mixed,baked,mapped,probeResolution,shadowMasks;
            public float texelsPerMeter;
            public List<LightSample> samples=new List<LightSample>();
            public List<BakedMap> maps=new List<BakedMap>();
        }
        public static LightReport CheckBake(Scene s)
        {
            var lights=InScene<Light>(s);
            var data=Lightmapping.lightingSettings;
            var reflection=InScene<ReflectionProbe>(s).Single();
            var renderers=InScene<MeshRenderer>(s);
            var receivers=renderers.Where(r=>GameObjectUtility.AllStaticEditorFlagsSet(r.gameObject,StaticEditorFlags.ContributeGI)).ToArray();
            Require(reflection.bakedTexture && LightmapSettings.lightProbes && Lightmapping.lightingDataAsset,"missing bake");
            var report=new LightReport{
                unity=Application.unityVersion,quality=QualitySettings.names[QualitySettings.GetQualityLevel()],
                sky=AssetDatabase.GetAssetPath(RenderSettings.skybox),reflection=AssetDatabase.GetAssetPath(reflection.bakedTexture),
                probeResolution=reflection.bakedTexture.width,lightingData=AssetDatabase.GetAssetPath(Lightmapping.lightingDataAsset),
                probeCount=LightmapSettings.lightProbes.count,probeReceivers=renderers.Count(r=>r.lightProbeUsage==LightProbeUsage.BlendProbes),
                mode=LightmapSettings.lightmapsMode.ToString(),lightmapper=data.lightmapper.ToString(),
                realtime=lights.Count(l=>l.lightmapBakeType==LightmapBakeType.Realtime),
                mixed=lights.Count(l=>l.lightmapBakeType==LightmapBakeType.Mixed),
                shadowMasks=LightmapSettings.lightmaps.Count(m=>m.shadowMask),
                baked=lights.Count(l=>l.lightmapBakeType==LightmapBakeType.Baked),
                texelsPerMeter=data.lightmapResolution,mapped=receivers.Length
            };
            Require(report.realtime==0 && report.mixed==1 && report.shadowMasks>0 && report.baked==9 && lights.Length==10 &&
                RenderSettings.sun && RenderSettings.sun.type==LightType.Directional && RenderSettings.sun.shadows!=LightShadows.None && RenderSettings.sun.lightmapBakeType==LightmapBakeType.Mixed,"arena lights");
            Require(report.sky==SkyFile && File.Exists(report.lightingData) && File.Exists(report.reflection),"environment data");
            Require(report.probeCount>400 && InScene<SkinnedMeshRenderer>(s).All(r=>r.lightProbeUsage==LightProbeUsage.BlendProbes),
                "character light probes");
            Require(receivers.All(r=>r.receiveGI==ReceiveGI.Lightmaps &&
                r.GetComponent<MeshFilter>().sharedMesh.HasVertexAttribute(VertexAttribute.TexCoord1)),"missing UV2 or lightmap assignment");
            for(int i=0;i<LightmapSettings.lightmaps.Length;i++)
            {
                var atlas=LightmapSettings.lightmaps[i].lightmapColor;
                Require(atlas,"lightmap "+i);
                report.maps.Add(new BakedMap{asset=AssetDatabase.GetAssetPath(atlas),format=atlas.format.ToString(),
                    width=atlas.width,height=atlas.height,receivers=receivers.Count(r=>r.lightmapIndex==i)});
            }
            Require(report.maps.Sum(m=>m.receivers)==report.mapped && report.mapped>200,"all static surfaces have a map");
            Require(InScene<Volume>(s).Count(v=>v.sharedProfile && !v.isGlobal)==4,"four regional profiles");
            return report;
        }

        internal static Color32[] Pixels(Camera cam,int width=512,int height=288)
        {
            var tex=Read(cam,width,height);
            try{return tex.GetPixels32();}
            finally{Object.DestroyImmediate(tex);}
        }
        internal static float ImageDelta(Color32[] a,Color32[] b)
        {
            Require(a.Length==b.Length,"image sizes");
            long delta=0;
            for(int i=0;i<a.Length;i++)
                delta+=Math.Abs(a[i].r-b[i].r)+Math.Abs(a[i].g-b[i].g)+Math.Abs(a[i].b-b[i].b);
            return (float)delta/(3*a.Length);
        }

        public static string TestLighting()
        {
            EditableArena();
            var s=EditorSceneManager.OpenScene(ArenaPath);
            var report=CheckBake(s);
            var cam=Camera.main;
            var data=cam.GetUniversalAdditionalCameraData();
            Require(data.renderPostProcessing && data.volumeTrigger,"URP follows ground level");
            // Headless Editor sessions initialize URP lazily on their first render.
            Pixels(cam,160,90);
            var manager=VolumeManager.instance;
            var stack=manager.CreateStack();
            try
            {
                cam.farClipPlane=440;
                cam.transform.SetPositionAndRotation(Iso*Vector3.back*169,Iso);
                cam.orthographicSize=84;
                Focus(cam,Vector3.zero);
                Capture(cam,1200,800,"art/.scratch/Framing.png");
                cam.orthographicSize=11.2f;
                for(int i=-1;i<4;i++)
                {
                    var region=i<0?"Eclipse":Compass[i];
                    var at=i<0?Vector3.zero:InScene<DivineEclipse.Visuals.CaptureAreaVisual>(s)
                        .Single(d=>d.name.StartsWith("DE_"+region+"_")).transform.position;
                    var volume=InScene<Volume>(s).Single(v=>v.name=="DE_"+region+"_Dawn");
                    cam.transform.position=at-Iso*Vector3.forward*29.56f;
                    Focus(cam,at);
                    manager.Update(stack,data.volumeTrigger,data.volumeLayerMask);
                    var white=stack.GetComponent<WhiteBalance>();
                    var pt=at+Vector3.up*1.6f;
                    LightProbes.GetInterpolatedProbe(pt,null,out var probe);
                    var colors=new Color[1];
                    probe.Evaluate(new[]{Vector3.up},colors);
                    var original=Pixels(cam);
                    volume.enabled=false;
                    float delta=ImageDelta(original,Pixels(cam));
                    volume.enabled=true;
                    var sample=new LightSample{region=region,point=pt,incident=colors[0],
                        profile=AssetDatabase.GetAssetPath(volume.sharedProfile),
                        temperature=white.temperature.value,tint=white.tint.value,mean8BitDelta=delta};
                    Require(colors[0].maxColorComponent>.02f && delta>.15f,region+" illumination "+colors[0]+" volume change "+delta);
                    report.samples.Add(sample);
                }
                cam.orthographic=false;
                cam.fieldOfView=72;
                cam.transform.SetPositionAndRotation(new Vector3(0,100,0),Quaternion.Euler(-24,206,0));
                cam.cullingMask=0;
                Focus(cam,Vector3.zero);
                const string sky="art/renders/Practice/Map/EclipseSky.png";
                Capture(cam,1920,1080,sky);
                Record("Arena · Sky review","Rendered",sky);
                const string proof=ProofFolder+"Lighting.json";
                File.WriteAllText(Output(proof),JsonUtility.ToJson(report,true)+"\n");
                Record("Arena · Baked lighting and profiles","Reloaded and tested",proof);
                foreach(var atlas in report.maps)
                    Record("Arena · "+Path.GetFileNameWithoutExtension(atlas.asset),atlas.receivers+" receivers",atlas.asset);
                Record("Arena · Baked reflection","Reloaded",report.reflection);
                return $"{report.maps.Count} maps over {report.mapped} surfaces · {report.probeCount} probes · "+
                    string.Join(", ",report.samples.Select(t=>$"{t.region} {t.mean8BitDelta:F2}"));
            }
            finally
            {
                manager.DestroyStack(stack);
                EditorSceneManager.OpenScene(ArenaPath);
            }
        }
    }
}

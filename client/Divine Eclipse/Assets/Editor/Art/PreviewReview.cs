using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Visuals;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;
using static DivineEclipse.Art.ArtPipeline;

namespace DivineEclipse.Art
{
    public sealed partial class ArenaPreview
    {
        [Serializable] public class PhaseReport
        {
            public string region,effect;
            public int warnings,activeMeshes,carvedDuringWarning,carvedDuringEffect,carvedAfterStop;
            public float warningSeconds,playSeconds,warningDelta,activeDelta,animationDelta,stoppedDelta;
            public Vector3[] centers;
        }
        [Serializable] public class CircleReport
        {
            public float requested,peakRadius,pixelMeters,absoluteError,insideDelta;
            public int tier;
        }
        [Serializable] public class ClaimReport
        {
            public string name;
            public Vector3 center;
            public float indicatorRadius,halfDelta,fullDelta,resetDelta;
            public int walkableSamples,swatch;
        }
        [Serializable] public class PreviewReport
        {
            public string unity,quality,pipeline;
            public bool playMode;
            public List<PhaseReport> weather=new List<PhaseReport>();
            public List<CircleReport> rings=new List<CircleReport>();
            public List<ClaimReport> captures=new List<ClaimReport>();
            public List<float> outsideMeanRGB8At33=new List<float>();
            public List<string> frames=new List<string>();
        }

        PreviewReport result;

        // The menu button and batch runner use the same EditorWindow, handlers and game camera.
        public static string CaptureAll()
        {
            var window=CreateInstance<ArenaPreview>();
            try
            {
                window.Attach();
                return window.CaptureStates();
            }
            finally{DestroyImmediate(window);}
        }

        // Standalone Play Mode filters out the Mobile tier. Render through that actual tier
        // on a temporary edit-mode load, then reopen the saved scene without writing changes.
        public static string CaptureMobile()
        {
            var s=SceneManager.GetActiveScene();
            Require(!Application.isPlaying && SceneManager.sceneCount==1 && !s.isDirty &&
                s.path==ArenaPath && !Lightmapping.isRunning,"save Arena_MVP first");
            int before=QualitySettings.GetQualityLevel();
            int mobile=Array.IndexOf(QualitySettings.names,"Mobile");
            Require(mobile>=0,"Mobile tier unavailable");
            var window=CreateInstance<ArenaPreview>();
            try
            {
                QualitySettings.SetQualityLevel(mobile,true);
                EditorSceneManager.OpenScene(ArenaPath);
                window.mobileReview=true;
                window.Attach();
                Require(GraphicsSettings.currentRenderPipeline.name=="Mobile_RPAsset","Mobile URP");
                return window.CaptureStates();
            }
            finally
            {
                DestroyImmediate(window);
                QualitySettings.SetQualityLevel(before,true);
                EditorSceneManager.OpenScene(ArenaPath);
            }
        }

        Color32[] Frame(string name,int width=1280,int height=800)
        {
            Color32[] pixels;
            var file="art/renders/Practice/Events/"+name+".png";
            var tex=Read(cam,width,height);
            try
            {
                pixels=tex.GetPixels32();
                File.WriteAllBytes(Output(file),tex.EncodeToPNG());
            }
            finally{Object.DestroyImmediate(tex);}
            result.frames.Add(file);
            Record("Preview · "+name,"Captured on "+result.quality,file);
            return pixels;
        }
        void SampleWeather(float at)
        {
            var block=new MaterialPropertyBlock();
            foreach(var fx in events)
                foreach(var surface in fx.GetComponentsInChildren<Renderer>(true))
                {
                    surface.GetPropertyBlock(block);
                    block.SetFloat("_Review",at);
                    surface.SetPropertyBlock(block);
                }
        }

        void RegionStates(int index)
        {
            var region=ArtPipeline.Compass[index];
            var fx=events[index];
            int Obstacles()=>InScene<NavMeshObstacle>(cam.gameObject.scene).Count(o=>o.isActiveAndEnabled);
            Event(index,0);
            var reference=Pixels(cam,1280,800);
            Event(index,1);
            SampleWeather(.51f);
            var phase=new PhaseReport{region=region,effect=Phenomena[index],warningSeconds=5,
                playSeconds=Duration[index],carvedDuringWarning=Obstacles(),
                warnings=fx.GetComponentsInChildren<Renderer>().Length,
                centers=fx.GetComponentsInChildren<Renderer>().Select(r=>r.transform.position).ToArray()};
            Require(fx.WarningVisible && !fx.EffectVisible && phase.warnings==(index==2?2:4) &&
                phase.carvedDuringWarning==0,"warning for "+region);
            var warning=Frame(region+"_Warning");
            phase.warningDelta=ImageDelta(reference,warning);
            Event(index,2);
            SampleWeather(.31f);
            phase.activeMeshes=fx.GetComponentsInChildren<Renderer>().Length;
            phase.carvedDuringEffect=Obstacles();
            Require(fx.EffectVisible && !fx.WarningVisible && phase.activeMeshes>0 &&
                phase.carvedDuringEffect==(index==2?2:0),"effect for "+region);
            var effect=Frame(region+"_Play");
            phase.activeDelta=ImageDelta(reference,effect);
            SampleWeather(.89f);
            phase.animationDelta=ImageDelta(effect,Frame(region+"_Motion"));
            Look(Quaternion.Euler(0,index*90,0)*Vector3.forward*49,39,104,true);
            cam.transform.rotation=Quaternion.Euler(90,index*90,0);
            Frame(region+"_Coverage",1920,864);
            Event(index,0);
            phase.stoppedDelta=ImageDelta(reference,Frame(region+"_Stop"));
            phase.carvedAfterStop=Obstacles();
            result.weather.Add(phase);
            Require(!fx.EffectVisible && !fx.WarningVisible && phase.carvedAfterStop==0 &&
                phase.warningDelta>1 && phase.activeDelta>.5f && phase.animationDelta>.025f && phase.stoppedDelta<.1f,
                region+" visibility "+JsonUtility.ToJson(phase));
        }

        // Find the brightest added band in a radial profile of the actual top-down image.
        // Use the same camera and frame with the overlay off as the reference.
        static CircleReport MeasureArc(int tier,float radius,float halfHeight,Color32[] before,Color32[] after,int size)
        {
            float step=halfHeight*2/size;
            float[] bins=new float[size];
            int[] counts=new int[size];
            float inside=0;int inner=0;
            for(int i=0;i<before.Length;i++)
            {
                float x=i%size+.5f-size*.5f, y=i/size+.5f-size*.5f;
                float r=Mathf.Sqrt(x*x+y*y);
                float d=r*step-radius;
                if(d>1.2f)continue;
                var a=before[i];var b=after[i];
                if(d<-.85f)
                {
                    inside+=Mathf.Abs(a.r-b.r)+Mathf.Abs(a.g-b.g)+Mathf.Abs(a.b-b.b);
                    inner++;
                }
                int bin=Mathf.RoundToInt(r);
                counts[bin]++;
                bins[bin]+=b.r+b.g+b.b-a.r-a.g-a.b;
            }
            int peak=Enumerable.Range(0,size).Where(j=>counts[j]>0)
                .OrderByDescending(j=>bins[j]/counts[j]).First();
            return new CircleReport{requested=radius,tier=tier,peakRadius=peak*step,pixelMeters=step,
                absoluteError=Mathf.Abs(peak*step-radius),insideDelta=inside/(3*Mathf.Max(1,inner))};
        }
        void CircleStates()
        {
            const int size=1536;
            for(int i=0;i<Radii.Length;i++)
            {
                float r=Radii[i];
                Ring(r,i);
                cam.orthographicSize=Mathf.Max(5.8f,r*1.095f);
                boundary.Hide();
                var off=Pixels(cam,size,size);
                boundary.SetRadius(r);
                var shot=Frame("Radius_"+r+"m",size,size);
                var proof=MeasureArc(i,r,cam.orthographicSize,off,shot,size);
                result.rings.Add(proof);
                Require(boundary.Visible && boundary.Radius==r && boundary.DamageTier==i &&
                    proof.insideDelta<.27f && proof.absoluteError<.18f,"ring "+JsonUtility.ToJson(proof));
                Ring(r,i,false);
                Frame("Edge_"+r+"m");
            }
            const int width=512;
            for(int j=0;j<Radii.Length;j++)
            {
                Ring(33,j);
                var image=Pixels(cam,width,width);
                long total=0;int samples=0;
                for(int p=0;p<image.Length;p++)
                {
                    var point=new Vector2(p%width+.5f-width*.5f,p/width+.5f-width*.5f);
                    float radius=2*point.magnitude*cam.orthographicSize/width;
                    if(radius<36 || radius>67)continue;
                    total+=image[p].r+image[p].g+image[p].b;
                    samples++;
                }
                float mean=total/(3f*samples);
                if(j>0)Require(mean<result.outsideMeanRGB8At33.Last(),"outside darkening at tier "+j);
                result.outsideMeanRGB8At33.Add(mean);
            }
            boundary.Hide();
        }

        void ClaimStates(int index)
        {
            var claim=dials[index];
            var name=index==4?"Eclipse":ArtPipeline.Compass[index];
            var swatch=index==4?2:(index+1)%4;
            var dial=claim.GetComponentInChildren<MeshRenderer>();
            var sample=new ClaimReport{name=name,center=claim.transform.position,
                indicatorRadius=dial.transform.lossyScale.x*.949f,swatch=swatch};
            for(int j=-1;j<8;j++)
            {
                var offset=j<0?Vector3.zero:Quaternion.Euler(0,j*45,0)*Vector3.forward*sample.indicatorRadius*.76f;
                Vector3 pt=sample.center+offset;
                if(NavMesh.SamplePosition(pt,out var hit,.6f,NavMesh.AllAreas) &&
                   new Vector2(hit.position.x-pt.x,hit.position.z-pt.z).magnitude<.18f)sample.walkableSamples++;
            }
            CaptureArea(index,-1,0);
            var start=Frame(name+"_Claim_000");
            CaptureArea(index,swatch,.5f);
            sample.halfDelta=ImageDelta(start,Frame(name+"_Claim_050"));
            CaptureArea(index,swatch,1);
            var complete=Frame(name+"_Claim_100");
            sample.fullDelta=ImageDelta(start,complete);
            Require(claim.Progress==1 && claim.Owner==swatch,"owner and fill "+name);
            claim.ResetProgress();
            Require(claim.Progress==0 && claim.Owner==swatch,"reset only progress "+name);
            claim.SetOwner(-1);
            sample.resetDelta=ImageDelta(start,Pixels(cam,1280,800));
            result.captures.Add(sample);
            Require(sample.walkableSamples==9 && sample.halfDelta>.05f && sample.fullDelta>sample.halfDelta &&
                sample.resetDelta<.1f,"capture "+JsonUtility.ToJson(sample));
        }

        string CaptureStates()
        {
            Require(Ready,"capture only in Arena_MVP Play Mode");
            result=new PreviewReport{unity=Application.unityVersion,playMode=Application.isPlaying,
                pipeline=GraphicsSettings.currentRenderPipeline.name,quality=QualitySettings.names[QualitySettings.GetQualityLevel()]};
            const string file=ProofFolder+"EventPreviews.json";
            float ambient=Shader.GetGlobalFloat("_DE_ReferenceTime");
            try
            {
                Shader.SetGlobalFloat("_DE_ReferenceTime",1.75f);
                ResetView();
                Pixels(cam);
                for(int i=0;i<4;i++)RegionStates(i);
                CircleStates();
                for(int i=0;i<5;i++)ClaimStates(i);
                Require(result.frames.Count==47,"all review frames");
                File.WriteAllText(Output(file),JsonUtility.ToJson(result,true)+"\n");
                Record("Arena · Editor preview","Tested all states",file);
                foreach(var item in events.Cast<MonoBehaviour>().Concat(dials).Append(boundary))
                    Record("Arena · "+item.name,"Preview tested",file);
                return $"{result.frames.Count} preview frames, four restores, six radii and five walkable areas";
            }
            finally
            {
                Shader.SetGlobalFloat("_DE_ReferenceTime",ambient);
                SampleWeather(-1);
                ResetView();
                File.WriteAllText(Output("art/.scratch/PreviewLast.json"),JsonUtility.ToJson(result,true)+"\n");
            }
        }
    }
}

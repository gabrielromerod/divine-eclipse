using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Visuals;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        public static string DrapeReview()
        {
            using var frame=new FrameCamera();
            var camera=frame.lens;
            camera.nearClipPlane=26.5f;
            var rows=new List<string>{"actor,quality,clip,frames,integrations,simulatedJoints,capeDeg,cordDeg,lockDeg,stripDeg,stringMm,anchoredDriftMm,restoredDriftMm"};
            const float dt=1f/60;
            int issues=0;
            var floor=SitePoint(8,-11);
            foreach(bool full in new[]{false,true})
            foreach(var entry in Roster())
            foreach(string take in new[]{"Run","BasicAttack"})
            {
                bool travelling=take=="Run";
                string id=entry.god;
                using var sample=new PoseSample(id,Prefab(id));
                var springs=new PoseSprings(sample.obj.transform,0,id=="Neith");
                string tier=full?"Desktop":"Budget";
                string[] attachments={"CapeL","CapeR","CordL","CordR","LockL","LockR","StripL","StripR"};
                var cloth=attachments.Select(b=>sample.bones[b]).ToArray();
                var anchors=sample.bones.Where(p=>p.Key=="Sign"||p.Key=="LeftSign"||p.Key.EndsWith("Foot")||p.Key.EndsWith("Hand")).Select(p=>p.Value).ToArray();
                float[] peaks=new float[4];
                float slack=0,drift=0,restore=0;
                var pose=new Quaternion[cloth.Length];
                var pins=new Vector3[anchors.Length];
                var tails=new Vector3[cloth.Length];
                int release=(int)BasicKey(entry)*2;
                for(int i=0;i<=60;i++)
                {
                    var t=dt*i;
                    var yaw=Quaternion.Euler(0,16+15*Mathf.Sin(t*5),0);
                    var p=floor+Vector3.forward*((t-.5f)*(travelling?entry.velocity:0));
                    sample.Sample(p,yaw,take,Mathf.Min(.997f,travelling?Mathf.Repeat(t/.6f,1):PhaseOf(sample,take,i*.5f)),i==0,dt,travelling);
                    springs.Advance(i==0?0:dt,i==0,full);
                    if(i==release && !travelling)springs.Release(0);
                    for(int j=0;j<anchors.Length;j++)pins[j]=anchors[j].position;
                    for(int j=0;j<cloth.Length;j++)
                    {
                        pose[j]=cloth[j].localRotation;
                        tails[j]=cloth[j].position+cloth[j].up*.34f;
                    }
                    springs.Apply();
                    for(int j=0;j<cloth.Length;j++)
                        peaks[j/2]=Mathf.Max(peaks[j/2],Quaternion.Angle(pose[j],cloth[j].localRotation));
                    for(int j=0;j<anchors.Length;j++)drift=Mathf.Max(drift,1000*Vector3.Distance(pins[j],anchors[j].position));
                    slack=Mathf.Max(slack,Mathf.Abs(springs.SlackMetres)*1000);
                    if(id=="Athena" || id=="Neith" || id=="Poseidon" || id=="Raijin")
                    {
                        if(i==release-6 || i==release || i==release+6 || i==release+12)
                        {
                            frame.Place(p+Vector3.up,1.35f,Quaternion.Euler(24,-24,0));
                            CapturePose(sample.skin,camera,PolishedRenders+$"Springs/{tier}/{id}_{take}_{i:D2}.png");
                        }
                    }
                    springs.Restore();
                    for(int j=0;j<cloth.Length;j++)
                        restore=Mathf.Max(restore,1000*Vector3.Distance(tails[j],cloth[j].position+cloth[j].up*.34f));
                }
                rows.Add($"{id},{tier},{take},61,{springs.Steps},{springs.SolvedBones},"+
                    string.Join(",",peaks.Select(v=>v.ToString("F3")))+$",{slack:F4},{drift:F5},{restore:F5}");
                if(peaks.Any(v=>v<.25f)||drift>.005f||restore>.005f ||
                    (!travelling && id=="Neith" && slack<2) || Math.Abs(springs.Steps-(full?60:24))>1)issues++;
            }
            File.WriteAllLines(Output(Polished+"Springs.csv"),rows);
            return $"{rows.Count-1} runs and attacks. {issues} flags.";
        }

        public static string PennantReview()
        {
            using var frame=new FrameCamera();
            frame.lens.nearClipPlane=27.6f;
            var scene=SceneManager.GetActiveScene();
            var banners=InScene<PennantWind>(scene);
            Require(banners.Length==12,"regional standards");
            var poles=InScene<Transform>(scene).Where(t=>t.name.EndsWith("_Standard")).ToArray();
            var rows=new List<string>{"id,x,z,quality,links,sampledFrames,maxSuspensionGapMm,maxHemTravelMm"};
            var rendered=new HashSet<string>();
            int issues=0;
            var mesh=new Mesh();
            try
            {
                foreach(bool full in new[]{false,true})
                foreach(var original in banners.OrderBy(b=>b.name).ThenBy(b=>b.transform.position.x))
                {
                    var p=original.transform;
                    var pole=poles.OrderBy(s=>(s.position-p.position).sqrMagnitude).First();
                    var obj=Object.Instantiate(original,p.position,p.rotation);
                    var skin=obj.cloth;
                    var tier=full?"Desktop":"Budget";
                    var group=tier+"/"+obj.name.Replace("(Clone)","");
                    bool show=rendered.Add(group);
                    try
                    {
                        original.cloth.forceRenderingOff=true;
                        var ends=new List<Vector3>();
                        int corner=-1;
                        float gap=0;float travel=0;
                        frame.Place(p.position+Vector3.up*.86f,1.17f,p.rotation*Quaternion.Euler(12,-27,0));
                        for(int i=0;i<=90;i++)
                        {
                            obj.Sample(i/60f,1/60f,full);
                            skin.BakeMesh(mesh);
                            var verts=mesh.vertices.Select(v=>pole.InverseTransformPoint(skin.transform.TransformPoint(v))).ToArray();
                            foreach(int side in new[]{-1,1})
                            {
                                var rim=verts.Where(v=>v.x*side>.2f && v.y>3.39f);
                                float d=rim.Min(v=>new Vector2(v.y-3.54f,v.z).magnitude);
                                gap=Mathf.Max(gap,d-.071f);
                            }
                            if(corner<0)corner=Enumerable.Range(0,verts.Length)
                                .OrderBy(j=>verts[j].y+.08f*verts[j].x).First();
                            var tip=verts[corner];
                            if(i>0)travel=Mathf.Max(travel,ends.Max(v=>Vector3.Distance(tip,v)));
                            ends.Add(tip);
                            if(show && (i==0 || i==45 || i==90))
                                CapturePose(skin,frame.lens,PolishedRenders+$"Springs/{group}_{i:D2}.png");
                        }
                        rows.Add($"{original.name},{p.position.x:F2},{p.position.z:F2},{tier},{(full?3:2)},91,{gap*1000:F3},{travel*1000:F2}");
                        if(gap>.0005f || travel<.07f || skin.shadowCastingMode==UnityEngine.Rendering.ShadowCastingMode.Off)issues++;
                    }
                    finally{original.cloth.forceRenderingOff=false;Object.DestroyImmediate(obj.gameObject);}
                }
            }
            finally{Object.DestroyImmediate(mesh);}
            File.WriteAllLines(Output(Polished+"Pennants.csv"),rows);
            return $"{banners.Length} pennants, {rows.Count-1} samples, {issues} flags.";
        }
    }
}

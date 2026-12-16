using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        [Serializable] public class Route
        {
            public string target;
            public float length;
        }
        [Serializable] public class Walk
        {
            public bool closed;
            public int reachable, missingFloor;
            public Route[] routes;
        }
        [Serializable] public class ArenaResult
        {
            public string profile;
            public int pieces,triangles,altars,regionalSanctuaries,centralSanctuaries,relics,accesses;
            public float width,depth;
            public string[] champions;
            public string[] events;
            public Walk open,landslides;
        }
        const int Span=240;
        const float Pitch=.5f;
        static Vector3 Cell(int i)=>new Vector3(((i%Span)+.5f)*Pitch-60,0,((i/Span)+.5f)*Pitch-60);
        static int Near(Vector3 v)=>Mathf.FloorToInt((v.x+60)/Pitch)+Span*Mathf.FloorToInt((v.z+60)/Pitch);
        static Walk Survey(Dictionary<GameObject,Module> layout,bool closed)
        {
            foreach(var e in layout.Where(y=>y.Value.kind=="Landslide"))e.Key.SetActive(closed);
            Physics.SyncTransforms();
            var floors=new HashSet<Collider>();var solids=new HashSet<Collider>();
            var goals=new Dictionary<string,Vector3>();
            foreach(var entry in layout)
            {
                var obj=entry.Key;var part=entry.Value;
                foreach(var c in obj.GetComponentsInChildren<Collider>())
                {
                    if(c.isTrigger)continue;
                    if(part.role=="Floor" || part.role=="Terrace" || part.role=="Ramp" ||
                       (part.role=="Low" && c is MeshCollider))floors.Add(c);
                    else solids.Add(c);
                }
                if(new[]{"Altar","Sanctuary","Gate","Relic","Seat","Terrace"}.Contains(part.kind) ||
                   part.role=="Pickup" && obj.activeInHierarchy)
                {
                    var name=part.realm+" "+part.kind;
                    int n=1;
                    while(goals.ContainsKey(name))name=part.realm+" "+part.kind+" "+(++n);
                    var spot=obj.transform.position;
                    if(part.kind=="Terrace")spot-=obj.transform.forward*3.5f;
                    goals[name]=spot;
                    if(part.kind=="Terrace")goals[name+" other end"]=spot+obj.transform.forward*7;
                }
            }
            const int total=Span*Span;
            var heights=new float[total];
            var walk=new bool[total];
            var hits=new RaycastHit[32];var blockers=new Collider[32];
            int missing=0;
            for(int i=0;i<total;i++)
            {
                var p=Cell(i);
                int count=Physics.RaycastNonAlloc(p+Vector3.up*8,Vector3.down,hits,10,~0,QueryTriggerInteraction.Ignore);
                float level=-5;
                for(int j=0;j<count;j++)
                    if(floors.Contains(hits[j].collider) && hits[j].normal.y>.79f && hits[j].point.y<=1.69f)
                        level=Mathf.Max(level,hits[j].point.y);
                if(level<-.01f){missing++;continue;}
                heights[i]=level;
                int contacts=Physics.OverlapCapsuleNonAlloc(p+Vector3.up*(level+.42f),p+Vector3.up*(level+1.59f),
                    .4f,blockers,~0,QueryTriggerInteraction.Ignore);
                walk[i]=true;
                for(int j=0;j<contacts;j++)
                    if(solids.Contains(blockers[j])){walk[i]=false;break;}
                if(p.sqrMagnitude<=9)Require(walk[i],"obstacle in final disc "+p);
            }
            int start=Near(Vector3.zero);var q=new Queue<int>();
            var prev=Enumerable.Repeat(-1,total).ToArray();prev[start]=start;
            q.Enqueue(start);int reachable=0;
            int[] moves={1,-1,Span,-Span};
            while(q.Count!=0)
            {
                int at=q.Dequeue();reachable++;
                foreach(int dir in moves)
                {
                    int next=at+dir;
                    if(next<0 || next>=total || !walk[next] || prev[next]>=0 ||Math.Abs(next%Span-at%Span)>1 ||
                       Mathf.Abs(heights[next]-heights[at])>.335f)continue;
                    prev[next]=at;q.Enqueue(next);
                }
            }
            var colors=new Color32[total];
            for(int i=0;i<total;i++)
                colors[i]=prev[i]>=0?new Color32(42,103,111,255):walk[i]?new Color32(205,90,72,255):new Color32(18,25,47,255);
            var list=new List<Route>();
            foreach(var goal in goals)
            {
                int at=Near(goal.Value);
                Require(prev[at]>=0,goal.Key+" unreachable at "+goal.Value+" under closure "+closed);
                int steps=0;
                for(int j=at;j!=start;j=prev[j])
                {
                    colors[j]=new Color32(243,210,128,255);
                    steps++;
                }
                list.Add(new Route{target=goal.Key,length=steps*Pitch});
            }
            foreach(var p in goals.Values)
            {
                int i=Near(p);
                foreach(int d in moves)colors[i+d]=new Color32(250,255,255,255);
                colors[i]=new Color32(255,177,55,255);
            }
            var tex=new Texture2D(Span,Span,TextureFormat.RGBA32,false);
            tex.SetPixels32(colors);tex.Apply();
            File.WriteAllBytes(Output("art/renders/Arena/"+(closed?"PathsBlocked":"PathsOpen")+".png"),tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            return new Walk{reachable=reachable,missingFloor=missing,routes=list.ToArray(),closed=closed};
        }
        static void CaptureObjectives(Camera cam,Dictionary<GameObject,Module> layout)
        {
            foreach(var group in layout.Where(p=>p.Value.role=="Pickup" || p.Value.role=="Relic").GroupBy(p=>p.Value.id))
            {
                var root=group.First().Key;
                bool active=root.activeSelf;
                try
                {
                    root.SetActive(true);
                    var bounds=root.GetComponentInChildren<MeshRenderer>().bounds;
                    var rot=Iso;
                    cam.orthographicSize=1.67f;
                    cam.transform.SetPositionAndRotation(bounds.center-rot*Vector3.forward*10,rot);
                    Focus(cam,bounds.center);
                    var file=$"art/renders/Arena/Objects/{group.Key}.png";
                    Capture(cam,512,512,file);
                    Record(group.Key+" · Camera","Captured",file);
                }
                finally{root.SetActive(active);}
            }
        }

        public static string TestArena()
        {
            BatchReady();
            Require(!Application.isPlaying,"exit Play mode");
            var original=EditorSceneManager.GetSceneManagerSetup();
            for(int j=0;j<SceneManager.sceneCount;j++)
                Require(!SceneManager.GetSceneAt(j).isDirty,"save open scenes first");
            int prior=QualitySettings.GetQualityLevel();
            try
            {
                QualitySettings.SetQualityLevel(Array.IndexOf(QualitySettings.names,"Mobile"),true);
                var scene=EditorSceneManager.OpenScene(ArenaPath);
                if(InScene<DivineEclipse.Arena.ArenaWorld>(scene).Length==1)return ReviewPractice(scene);
                var all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Select(t=>t.gameObject).ToArray();
                var kit=Modules().ToDictionary(x=>x.id);
                var layout=all.Where(g=>kit.ContainsKey(g.name) && PrefabUtility.IsAnyPrefabInstanceRoot(g)).ToDictionary(g=>g,g=>kit[g.name]);
                var av=all.Where(g=>g.GetComponent<Animator>()).Select(t=>t.GetComponent<Animator>()).ToArray();
                var res=new ArenaResult{profile=QualitySettings.names[QualitySettings.GetQualityLevel()]};
                res.champions=av.Select(a=>a.gameObject.name).OrderBy(s=>s).ToArray();
                Require(av.Length==4 && av.All(a=>a.isHuman && a.avatar.isValid && a.runtimeAnimatorController.animationClips.Length==10),"four champions");
                foreach(var god in Gods)Require(res.champions.Contains("DE_"+god+"_Champion"),god);
                var bounds=new Bounds(Vector3.zero,Vector3.zero);
                foreach(var pair in layout)
                {
                    if(pair.Value.role=="Floor")bounds.Encapsulate(pair.Key.GetComponentInChildren<MeshRenderer>().bounds);
                    if(pair.Key.activeInHierarchy)res.triangles+=pair.Value.triangles;
                    if(pair.Value.role!="Detail" || pair.Value.boxes.Length>0)
                        Require(pair.Key.GetComponentsInChildren<Collider>(true).Length>0,pair.Value.id+" collider");
                }
                res.pieces=layout.Count;res.width=bounds.size.x;res.depth=bounds.size.z;
                res.accesses=layout.Count(p=>p.Value.kind=="Gate");
                res.altars=layout.Count(p=>p.Value.kind=="Altar");
                res.regionalSanctuaries=layout.Count(p=>p.Value.kind=="Sanctuary" && p.Value.realm!="Eclipse");
                res.centralSanctuaries=layout.Count(p=>p.Value.id=="DE_Eclipse_Sanctuary");
                res.relics=layout.Count(p=>p.Value.kind=="Relic");
                res.events=layout.Values.Where(p=>new[]{"Lightning","Fog","Sandstorm","Landslide","Terrace","Ramp"}.Contains(p.kind))
                    .Select(p=>p.kind).OrderBy(v=>v).ToArray();
                Require(Mathf.Abs(res.width-120)<.001f && Mathf.Abs(res.depth-120)<.001f,"arena bounds "+bounds);
                Require(res.centralSanctuaries==1 && res.relics==1 && res.altars==4 && res.regionalSanctuaries==4,"objective counts");
                for(int i=0;i<4;i++)
                {
                    var realm=Compass[i];var axis=Quaternion.Euler(0,i*90,0)*Vector3.forward;
                    Require(layout.Count(p=>p.Value.realm==realm && p.Value.kind=="Gate")>=2,realm+" access");
                    foreach(var k in new[]{"Altar","Sanctuary",new[]{"Lightning","Fog","Landslide","Sandstorm"}[i]})
                        Require(layout.Any(p=>p.Value.realm==realm && p.Value.kind==k && Vector3.Dot(p.Key.transform.position,axis)>20),realm+" "+k);
                }
                var cam=Camera.main;
                Require(cam && cam.orthographic && Mathf.Abs(cam.orthographicSize-11.2f)<.001f,"isometric camera");
                void Snap(string key,int w,int h,float size,Vector3 focus,float dist,Quaternion rotation)
                {
                    cam.orthographicSize=size;
                    cam.transform.SetPositionAndRotation(focus-rotation*Vector3.forward*dist,rotation);
                    Focus(cam,focus);
                    Capture(cam,w,h,$"art/renders/Arena/{key}.png");
                }
                Snap("Gameplay",1920,1080,11.2f,Vector3.zero,29.56f,Iso);
                Snap("TopDown",2048,2048,64,Vector3.zero,135,Quaternion.Euler(90,0,0));
                Snap("Isometric",2400,1600,61,Vector3.zero,126,Iso);
                for(int i=0;i<4;i++)
                {
                    var turn=Quaternion.Euler(0,90*i,0);
                    string realm=Compass[i];
                    Snap(realm,1920,1080,15.5f,turn*Vector3.forward*40,42,turn*Quaternion.Euler(43,-19,0));
                    Snap(realm+"TopDown",2304,1024,27.8f,turn*Vector3.forward*40,74,turn*Quaternion.Euler(90,0,0));
                    Snap(realm+"Isometric",2448,1200,33.4f,turn*Vector3.forward*40,89,turn*Quaternion.Euler(40,-13,0));
                    Snap(realm+"Altar",1440,900,8.6f,turn*Vector3.forward*31,29.56f,Iso);
                    Snap(realm+"Sanctuary",1440,900,9.8f,turn*Vector3.forward*49+Vector3.up*1.4f,29.56f,Iso);
                    Snap(realm+"Garden",1440,900,10.8f,turn*new Vector3(24,1.74f,50),29.56f,turn*Iso);
                }
                Snap("EclipseTopDown",1440,1440,21,Vector3.zero,64,Quaternion.Euler(90,0,0));
                Snap("EclipseIsometric",1920,1280,21,Vector3.zero,40,Iso);
                CaptureObjectives(cam,layout);
                InspectSightlines(cam,layout);
                res.open=Survey(layout,false);res.landslides=Survey(layout,true);
                Require(res.landslides.reachable<res.open.reachable,"landslides must change traversal");
                var file="art/evidence/Arena.json";
                File.WriteAllText(Output(file),JsonUtility.ToJson(res,true)+"\n");
                Require(res.open.missingFloor==0 && res.landslides.missingFloor==0,"missing floor samples "+res.open.missingFloor);
                Record("Arena · Scene","Measured and traversed",file);
                return $"{res.width} x {res.depth} m · {res.pieces} instances · {res.open.routes.Length} routes in both layouts";
            }
            finally
            {
                EditorSceneManager.RestoreSceneManagerSetup(original);
                QualitySettings.SetQualityLevel(prior,true);
            }
        }
    }
}

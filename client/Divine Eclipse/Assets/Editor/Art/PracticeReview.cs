using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Visuals;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        const string MapShots="art/renders/Practice/Map/";

        public static string PrebakePractice()=>CheckMeshBakes(EditableArena(),true);
        static string CheckMeshBakes(Scene scene,bool configure)
        {
            var world=InScene<ArenaWorld>(scene).Single();
            var meshes=world.GetComponentsInChildren<MeshCollider>(true)
                .GroupBy(c=>new {path=AssetDatabase.GetAssetPath(c.sharedMesh),convex=c.convex})
                .OrderBy(g=>g.Key.path).Select(g=>(g.Key.path,g.Key.convex,count:g.Count())).ToArray();
            int changes=0;
            var rows=new List<string>{"asset,convex,instances,prebaked"};
            foreach(var entry in meshes)
            {
                var importer=(ModelImporter)AssetImporter.GetAtPath(entry.path);
                Require(importer,entry.path);
                if(configure && !BakedCollision(importer,entry.convex,false))
                {
                    BakedCollision(importer,entry.convex,true);
                    importer.SaveAndReimport();
                    changes++;
                    importer=(ModelImporter)AssetImporter.GetAtPath(entry.path);
                }
                Require(BakedCollision(importer,entry.convex,false),entry.path+" pre-bake");
                rows.Add($"{entry.path},{entry.convex},{entry.count},True");
            }
            Require(meshes.Count(m=>m.convex && m.path.EndsWith("_Outcrop.fbx"))==4 &&
                    meshes.Any(m=>m.convex && m.path.EndsWith("_SunStone.fbx")),"outcrop and sun stone convex bakes");
            File.WriteAllLines(Output(ProofFolder+"MeshBakes.csv"),rows);
            return $"{meshes.Length} meshes, {meshes.Sum(m=>m.count)} colliders, {changes} changed";
        }

        public static void CheckPractice(Scene scene)
        {
            CheckMeshBakes(scene,false);
            var view=InScene<PracticeView>(scene).Single();
            Require(view.enabled && view.lens==Camera.main && view.hud && view.world && view.templeRoof &&
                view.boundary && view.weather.Length==4 && view.weather.All(f=>f) &&
                view.objectives.Length==5 && view.objectives.All(c=>c),"saved practice controls and displays");
            Require(InScene<AudioListener>(scene).Count(a=>a.isActiveAndEnabled)==1 && view.lens.GetComponent<AudioListener>(),"one arena listener");
            var book=view.hud.catalog;
            Require(book && book.arc && book.silhouette && book.settings && book.champions.Length==16 &&
                book.creatures.Length==9 && book.champions.All(h=>h.portrait && h.prefab && h.icons.Length==4 &&
                h.icons.All(i=>i) && h.effects.Length==4 && h.effects.All(f=>f)) &&
                book.creatures.All(m=>m.prefab && m.prefab.GetComponent<Animator>()),"catalog dependencies");
            var map=view.world.Map;
            var surface=new UnitySurface();
            var rules=book.settings;
            var practice=new PracticeSession(map,surface,rules.climate,rules.progression,rules.combat,"Zeus",11,view.world.Passes());
            var sites=new List<string>{"site,region,role,x,y,z,radiusM,trailConnections,occupant"};
            foreach(var s in map.sites)
            {
                var occupant=practice.Units.FirstOrDefault(u=>!u.Hero && u.Home==s);
                int degree=map.roads.Count(r=>map.sites[r.start]==s||map.sites[r.end]==s);
                Require(degree>1||s.kind!="Junction",s.id+" trail end");
                Require(ArenaFooting.At(s.point,out var p),s.id+" ground");
                sites.Add($"{s.id},{Regions[s.region]},{s.kind},{p.x:F3},{p.y:F3},{p.z:F3},{s.radius:F2},{degree},{occupant?.Name}");
            }
            var file=ProofFolder+"Sites.csv";
            File.WriteAllLines(Output(file),sites);
            Record("Practice · Sites",map.sites.Length+" measured positions",file);
            var props=InScene<Transform>(scene);
            Require(map.halfSize==80 && practice.Units.Length==28 &&
                props.Count(t=>t.name.StartsWith("DE_Eclipse_Spawn_"))==12,"bounds and participants");
            foreach(var kind in new[]{"Guardian","LostRelic","DroppedGold","Relic"})
                Require(props.Count(t=>t.name=="DE_Eclipse_"+kind)==1,kind);
            Require(props.Count(t=>t.name=="DE_Eclipse_StartingCache")==4 && !props.Single(t=>t.name=="DE_Eclipse_DroppedGold").gameObject.activeSelf,"cache and spare drop");
            foreach(int index in Enumerable.Range(0,4))
            {
                int Count(string kind)=>map.sites.Count(s=>s.region==index && s.kind==kind);
                Require(Count("Minor")==2 && Count("Buff")==1 && Count("Boss")==1 && Count("Village")==1 &&
                    Count("Landmark")==1 && Count("Gate")==2 && Count("Explorer")==1 && Count("Altar")==1 &&
                    Count("Sanctuary")==1 && Count("Gold10G")==2,Regions[index]+" sites");
                var propsForRegion=props.Where(t=>t.parent&&t.parent.name.EndsWith(" · "+Regions[index])).ToArray();
                Require(propsForRegion.Count(t=>t.name=="DE_Eclipse_Gold10G")==2 &&
                    propsForRegion.Count(t=>t.name.EndsWith("_Gate"))==2,Regions[index]+" mesh placement");
            }
        }

        static string ReviewPractice(Scene scene)
        {
            Physics.SyncTransforms();
            CheckPractice(scene);
            CheckBake(scene);
            string inventory=MeasureScene();
            string travel=MeasureRoutes();
            var cam=Camera.main;
            Require(cam.orthographic && Quaternion.Angle(cam.transform.rotation,Iso)<.1f,"isometric lens");
            var world=InScene<ArenaWorld>(scene).Single();
            var kit=Modules().ToDictionary(m=>m.id);
            var layout=InScene<Transform>(scene).Where(t=>kit.ContainsKey(t.name)&&PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject))
                .ToDictionary(t=>t.gameObject,t=>kit[t.name]);
            var surfaces=world.GetComponentsInChildren<MeshRenderer>().Where(r=>r.name.EndsWith("_Landscape"));
            var bounds=surfaces.Select(r=>r.bounds).Aggregate((a,b)=>{a.Encapsulate(b);return a;});
            Require(Mathf.Abs(bounds.size.x-160)<.005f && Mathf.Abs(bounds.size.z-160)<.005f,"measured map extent");
            var cost=new List<string>{"region,activeRenderers,activeTriangles,totalTriangles,colliders"};
            foreach(Transform root in world.transform)
            {
                var geometry=root.GetComponentsInChildren<Renderer>(true)
                    .Where(r=>r is SkinnedMeshRenderer || r is MeshRenderer && r.GetComponent<MeshFilter>()).ToArray();
                var active=geometry.Where(m=>m.gameObject.activeInHierarchy && m.enabled).ToArray();
                int Count(Renderer r)
                {
                    var mesh=r is SkinnedMeshRenderer skin?skin.sharedMesh:r.GetComponent<MeshFilter>().sharedMesh;
                    return Enumerable.Range(0,mesh.subMeshCount).Sum(i=>(int)mesh.GetIndexCount(i)/3);
                }
                string region=root.name.Split(' ').Last();
                cost.Add($"{region},{active.Length},{active.Sum(Count)},{geometry.Sum(Count)},{root.GetComponentsInChildren<Collider>().Count(c=>c.enabled&&!c.isTrigger)}");
            }
            File.WriteAllLines(Output(ProofFolder+"RegionGeometry.csv"),cost);
            Record("Practice · Geometry","Measured by region",ProofFolder+"RegionGeometry.csv");
            int photos=0;
            cam.farClipPlane=460;
            void Shot(string name,Vector3 at,Quaternion q,float size,int width=1440,int height=864,float distance=33)
            {
                cam.orthographicSize=size;
                cam.transform.SetPositionAndRotation(at-q*Vector3.forward*distance,q);
                Focus(cam,at);
                Capture(cam,width,height,MapShots+name+".png");
                Record("Practice · "+name,"Mobile profile",MapShots+name+".png");
                photos++;
            }
            Shot("TopDown",Vector3.zero,Quaternion.Euler(90,0,0),84,2304,2304,164);
            Shot("Isometric",new Vector3(3,0,3),Iso,108,2400,1600,196);
            Shot("EclipseTopDown",Vector3.zero,Quaternion.Euler(90,0,0),21,1440,1440,69);
            Shot("EclipseIsometric",Vector3.zero,Iso,20,1920,1280,62);
            const int w=884,h=494;
            var panel=new Texture2D(w*2,h*2,TextureFormat.RGB24,false);
            try
            {
                foreach(string angle in new[]{"TopDown","Isometric","Landmark"})
                {
                    for(int i=0;i<4;i++)
                    {
                        Quaternion turn=Quaternion.Euler(0,90*i,0);
                        string realm=Compass[i];
                        Vector3 Spot(string kind)
                        {
                            var s=world.Map.sites.Single(s=>s.kind==kind&&s.region==i);
                            ArenaFooting.At(s.point,out var at);
                            return at+Vector3.up*.87f;
                        }
                        if(angle=="TopDown")Shot(realm+angle,turn*Vector3.forward*49,turn*Quaternion.Euler(90,0,0),40,2288,1040,150);
                        if(angle=="Isometric")Shot(realm+angle,turn*Vector3.forward*52,turn*Quaternion.Euler(40,-14,0),43,2304,1152,163);
                        if(angle=="Landmark")
                        {
                            Shot(realm+"Altar",Spot("Altar"),Iso,9.2f);
                            Shot(realm+"Sanctuary",Spot("Sanctuary"),Iso,9.2f);
                            Shot(realm+"Village",Spot("Village"),Iso,13.3f,1440,864,43);
                            var feature=world.GetComponentsInChildren<Transform>().Single(t=>t.name=="DE_"+realm+"_"+
                                new[]{"Acropolis","Tenshu","SunStone","PylonCourt"}[i]);
                            Shot(realm+angle,feature.position+Vector3.up*2.4f,Iso,12.1f,1600,960,43);
                        }
                        // A slightly wider vertical frame keeps the full regional width in this comparison.
                        if(angle!="Landmark")cam.orthographicSize=50;
                        var tex=Read(cam,w,h);
                        panel.SetPixels32(i%2*w,(1-i/2)*h,w,h,tex.GetPixels32());
                        Object.DestroyImmediate(tex);
                    }
                    panel.Apply();
                    string image=MapShots+angle+"Comparison.png";
                    File.WriteAllBytes(Output(image),panel.EncodeToPNG());
                    Record("Practice · "+angle+" comparison","Greek, Japanese, Inca and Egyptian",image);
                }
            }
            finally{Object.DestroyImmediate(panel);}
            InspectSightlines(cam,layout,ProofFolder);
            return $"{bounds.size} · {photos} views and 3 comparisons · {inventory} · {travel}";
        }
    }
}

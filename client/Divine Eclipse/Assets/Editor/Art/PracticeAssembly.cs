using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using DivineEclipse.Arena;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Unity.AI.Navigation;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        public const string PracticeLayout=EnvironmentRoot+"/DE_Eclipse_Layout.json";
        public const string ProofFolder="art/evidence/Practice/";
        internal static readonly string[] Regions=Compass.Append("Eclipse").ToArray();
        internal static void BlockWalk(Transform t)
        {
            var mod=t.GetComponent<NavMeshModifier>()??t.gameObject.AddComponent<NavMeshModifier>();
            mod.overrideArea=true;
            mod.area=NavMesh.GetAreaFromName("Not Walkable");
        }

        static GameObject Landscape(int r,Transform parent)
        {
            var name="DE_"+Regions[r]+"_Landscape";
            var filename=EnvironmentRoot+"/Models/"+name+".fbx";
            var imp=(ModelImporter)AssetImporter.GetAtPath(filename);
            Require(imp!=null,filename);
            imp.animationType=ModelImporterAnimationType.None;
            imp.importAnimation=false;
            imp.generateSecondaryUV=true;
            imp.addCollider=false;
            TriangleCollision(imp,true);
            if(AssetDatabase.WriteImportSettingsIfDirty(filename))
                AssetDatabase.ImportAsset(filename,ImportAssetOptions.ForceSynchronousImport);
            var tex=Texture(EnvironmentRoot+"/Textures/"+name+".png",false,2048);
            tex.anisoLevel=4;
            var mat=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name};
            mat.SetTexture("_BaseMap",tex);
            mat.SetFloat("_Smoothness",.08f);
            mat=Save(mat,EnvironmentRoot+"/Materials/"+name+".mat");
            var floor=Group(name,parent).gameObject;
            floor.transform.localRotation=Quaternion.Euler(0,90*r,0);
            var mesh=Load<GameObject>(filename).GetComponentInChildren<MeshFilter>().sharedMesh;
            floor.AddComponent<MeshFilter>().sharedMesh=mesh;
            var rend=floor.AddComponent<MeshRenderer>();
            rend.sharedMaterial=mat;
            rend.shadowCastingMode=ShadowCastingMode.Off;
            floor.layer=ArenaFooting.FloorLayer;
            floor.AddComponent<MeshCollider>().sharedMesh=mesh;
            GameObjectUtility.SetStaticEditorFlags(floor,StaticEditorFlags.ContributeGI|StaticEditorFlags.BatchingStatic);
            Record(name+" · Ground",tex.width+" px, baked collision",filename);
            return floor;
        }

        // Keep a continuous walkable top. Pillars are independent solids for capsule casts.
        static void SplitDais(GameObject obj)
        {
            obj.layer=ArenaFooting.FloorLayer;
            string deck=obj.name.EndsWith("_Altar")?"AltarDeck":obj.name=="DE_Eclipse_Sanctuary"?"CentralDeck":"TempleDeck";
            string file=EnvironmentRoot+"/Models/DE_Eclipse_"+deck+".fbx";
            var importer=(ModelImporter)AssetImporter.GetAtPath(file);
            TriangleCollision(importer,true);
            importer.importAnimation=false;
            importer.animationType=ModelImporterAnimationType.None;
            if(AssetDatabase.WriteImportSettingsIfDirty(file))
                AssetDatabase.ImportAsset(file,ImportAssetOptions.ForceSynchronousImport);
            var walk=obj.GetComponentInChildren<MeshCollider>();
            walk.sharedMesh=Load<GameObject>(file).GetComponentInChildren<MeshFilter>().sharedMesh;
            PrefabUtility.RecordPrefabInstancePropertyModifications(walk);
            foreach(var b in obj.GetComponents<BoxCollider>())
            {
                var post=Group("Column",obj.transform);
                post.localPosition=b.center;
                if(deck=="CentralDeck")RoundSupport(post.gameObject,Vector3.zero,b.size.x*.5f,b.size.y);
                else Solid(post.gameObject,Vector3.zero,b.size);
                if(b.center.y-b.size.y*.5f>2)post.gameObject.AddComponent<NavMeshModifier>().ignoreFromBuild=true;
                else BlockWalk(post);
                b.enabled=false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(b);
            }
            PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
        }

        // Update the colliders of an already lit map without regenerating the
        // scene or replacing renderer identities and their baked lightmap links.
        public static string RefitSupports(string label)
        {
            var scene=EditableArena();
            var world=Object.FindAnyObjectByType<ArenaWorld>();
            var surface=world.GetComponent<NavMeshSurface>();
            var posts=world.GetComponentsInChildren<Transform>().Where(t=>t.name=="Column" &&
                t.parent.name=="DE_Eclipse_Sanctuary").ToArray();
            Require(surface && posts.Length==8,"arena surface and eight central posts");
            foreach(string realm in Regions.Take(4))
            foreach(var part in Countryside(realm).parts.Where(p=>CurvedStem(p.id) || p.id.EndsWith("_Standard",StringComparison.Ordinal) ||
                        p.id=="DE_Greek_Peristyle" || p.id=="DE_Greek_RuinedShaft"))
            {
                string path=$"{EnvironmentRoot}/Prefabs/{part.id}.prefab";
                var rounds=Load<GameObject>(path).GetComponents<CapsuleCollider>();
                if(rounds.Length==part.boxes.Length && (!CurvedStem(part.id) || rounds[0].center.z==CanopyCenterZ))continue;
                var root=PrefabUtility.LoadPrefabContents(path);
                try
                {
                    if(CurvedStem(part.id) && root.TryGetComponent<CapsuleCollider>(out var trunk))
                    {
                        var ctr=trunk.center;
                        ctr.z=CanopyCenterZ;
                        trunk.center=ctr;
                    }
                    else
                    {
                        foreach(var c in root.GetComponents<Collider>())Object.DestroyImmediate(c);
                        CountrySolids(root,part);
                    }
                    Require(root.GetComponents<CapsuleCollider>().Length==part.boxes.Length,"rounded "+part.id);
                    Require(PrefabUtility.SaveAsPrefabAsset(root,path),path);
                }
                finally{PrefabUtility.UnloadPrefabContents(root);}
            }
            foreach(var post in posts)
            {
                if(!post.TryGetComponent<BoxCollider>(out var box))continue;
                RoundSupport(post.gameObject,box.center,box.size.x*.5f,box.size.y);
                Object.DestroyImmediate(box);
            }
            Require(posts.All(t=>t.GetComponent<CapsuleCollider>()),"central collisions");
            Require(world.GetComponentsInChildren<CapsuleCollider>().Count(t=>t.name=="DE_Greek_Peristyle" ||
                t.name=="DE_Greek_RuinedShaft")==26,"refreshed Greek pillars");
            RebuildNavigation(surface);
            EditorSceneManager.MarkSceneDirty(scene);
            Require(EditorSceneManager.SaveScene(scene),"collision update");
            return RouteReport(label);
        }

        static float Orientation(ArenaMap data,Site s,GameObject prefab)
        {
            // Candidate poses were rendered with ArenaTools/AltarProbe. Keep a
            // clear lane for a capsule and the dial behind both columns in view.
            if(s.kind=="Altar")return s.region switch {0=>0f,1=>250f,2=>265f,_=>305f};
            var supports=prefab.GetComponents<BoxCollider>().Where(b=>b.center.y-b.size.y/2<2).ToArray();
            float best=-1,angle=0;
            for(int yaw=0;yaw<360;yaw+=5)
            {
                float free=22;
                foreach(var box in supports)
                {
                    var p=s.point+ArenaFooting.Flat(Quaternion.Euler(0,yaw,0)*box.center);
                    foreach(var road in data.roads)
                        free=Mathf.Min(free,p.SegmentDistance(data.sites[road.start].point,data.sites[road.end].point));
                }
                if(free>best){best=free;angle=yaw;}
            }
            return angle;
        }

        static void PlaceSite(Transform[] roots,ArenaMap data,Site s)
        {
            int i=s.region;
            string realm=Regions[i];
            var parent=roots[i];
            var p=ArenaFooting.World(s.point,s.y);
            GameObject Piece(string set,string kind,float yaw=0,float lift=0)
                => Place(parent,set,kind,p.x,p.z,yaw,p.y+lift);
            switch(s.kind)
            {
                case "Altar":
                case "Sanctuary":
                    var obj=Piece(realm,s.kind);
                    if(i!=4)obj.transform.rotation=Quaternion.Euler(0,Orientation(data,s,obj),0);
                    SplitDais(obj);break;
                case "Gate":Piece(realm,"Gate",i*90);break;
                case "Explorer":Piece(realm,s.kind);break;
                case "Relic":Piece(realm,s.kind,0,.232f);break;
                case "StartingCache":case "Guardian":case "LostRelic":case "Gold10G":Piece("Eclipse",s.kind,-45);break;
                case "Pass":Piece("Inca","Landslide",180,.015f).SetActive(false);break;
                case "Lightning":case "Sandstorm":case "Fog":
                    Group("DE_"+realm+"_"+s.kind,parent).position=p;break;
                case "Spawn":
                    Group("DE_Eclipse_Spawn_"+s.id.Split('.').Last(),parent).position=p;break;
                default:Group(s.id,parent).position=p;break;
            }
        }

        static partial void DressPractice(ArenaWorld world,Transform[] roots);
        static partial void BindPractice(ArenaWorld world);
        public static string AssemblePractice(string label="Dressed")
        {
            BatchReady();
            Require(!Application.isPlaying && !Lightmapping.isRunning && SceneManager.sceneCount==1
                && !SceneManager.GetActiveScene().isDirty,"save any open changes before assembling the arena");
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            var layout=Load<TextAsset>(PracticeLayout);
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var board=Group("DE_Eclipse_Arena");
            var world=board.gameObject.AddComponent<ArenaWorld>();
            world.layout=layout;
            var data=world.Map;
            var roots=new Transform[5];
            for(int i=0;i<5;i++)
            {
                roots[i]=Group(new[]{"North","East","South","West","Center"}[i]+" · "+Regions[i],board);
                Landscape(i,roots[i]);
                if(i==4)continue;
                var edge=Group("Boundary",roots[i]);
                edge.localRotation=Quaternion.Euler(0,i*90,0);
                for(int j=-75;j<=75;j+=10)
                {
                    if(i==2 && Mathf.Abs(j)>20 && Mathf.Abs(j)<60)continue; // Incline follows the ridge
                    var section=Place(edge,Regions[i],"Wall",j,79.5f);
                    if(i==2 && Mathf.Abs(j)<20)section.transform.localPosition+=Vector3.up*7.2f;
                }
            }
            foreach(var s in data.sites)PlaceSite(roots,data,s);
            Place(roots[4],"Eclipse","DroppedGold",13,-5.5f).SetActive(false);
            DressPractice(world,roots);
            StormShelves(roots[0]);
            LightArena();
            BakeNavigation(board);
            BindPractice(world);
            AssetDatabase.SaveAssets();
            Require(EditorSceneManager.SaveScene(scene,ArenaPath),"saving practice arena");
            Record("Practice · Arena","Reassembled and baked",ArenaPath);
            return RouteReport(label);
        }

        public static string RouteReport(string label)
        {
            var world=Object.FindAnyObjectByType<ArenaWorld>();
            var data=world.Map;
            Physics.SyncTransforms();
            var surface=world.GetComponent<NavMeshSurface>();
            Require(surface.navMeshData && surface.isActiveAndEnabled,"navigation bake");
            var filter=new NavMeshQueryFilter{agentTypeID=surface.agentTypeID,areaMask=NavMesh.AllAreas};
            var mesh=NavMesh.CalculateTriangulation();
            var floors=world.GetComponentsInChildren<MeshRenderer>().Where(m=>m.name.EndsWith("_Landscape")).ToArray();
            var bounds=floors.Select(r=>r.bounds).Aggregate((a,b)=>{a.Encapsulate(b);return a;});
            var blocked=world.GetComponentsInChildren<NavMeshObstacle>().Any(o=>o.carving);
            var entries=new List<string>{"start,destination,x,y,z,status,lengthM"};
            var points=new Dictionary<Site,Vector3>();
            var issues=new List<string>();
            int passed=0,roads=0;
            var excluded=new HashSet<int>();
            for(int n=0;n<data.sites.Length;n++)
            {
                var s=data.sites[n];
                if(s.kind=="Pass" && blocked){excluded.Add(n);continue;}
                var p=ArenaFooting.World(s.point,s.y);
                if(!NavMesh.SamplePosition(p,out var hit,1.2f,filter) || ArenaFooting.Flat(hit.position-p).Length>.23f)
                    issues.Add($"{s.id} off mesh at {p}");
                else points[s]=hit.position;
            }
            var path=new NavMeshPath();
            foreach(var origin in data.sites.Where(s=>s.kind=="Spawn" && points.ContainsKey(s)))
                foreach(var target in points)
                {
                    if(origin==target.Key)continue;
                    var from=points[origin];var to=target.Value;
                    bool ok=NavMesh.CalculatePath(from,to,filter,path) && path.status==NavMeshPathStatus.PathComplete;
                    var corners=path.corners;float length=0;
                    for(int i=1;i<corners.Length;i++)length+=Vector3.Distance(corners[i-1],corners[i]);
                    if(ok)passed++;else issues.Add(origin.id+" cannot reach "+target.Key.id);
                    entries.Add($"{origin.id},{target.Key.id},{to.x:F3},{to.y:F3},{to.z:F3},{path.status},{length:F2}");
                }
            foreach(var edge in data.roads)
            {
                if(excluded.Contains(edge.start)||excluded.Contains(edge.end))continue;
                var a=data.sites[edge.start];var b=data.sites[edge.end];
                if(!points.ContainsKey(a)||!points.ContainsKey(b))continue;
                // Cross the actual centerline with the same capsule and ground projection as play.
                var current=ArenaFooting.Floor(points[a]);var d=b.point-a.point;
                int steps=Mathf.CeilToInt(d.Length/.16f);
                for(int j=0;j<steps;j++)
                {
                    var expected=a.point+d*((j+1f)/steps);
                    current=ArenaFooting.Move(current,d*(1f/steps));
                    if(ArenaFooting.Flat(current).Distance(expected)>.24f)break;
                }
                if(ArenaFooting.Flat(current).Distance(b.point)>.24f)
                    issues.Add($"obstructed trail {a.id} to {b.id} at {current}");
                else roads++;
            }
            Require(Math.Abs(bounds.size.x-160)<.01f && Math.Abs(bounds.size.z-160)<.01f,"160 m surface");
            string report=$"{bounds.size} / {mesh.indices.Length/3} nav triangles / {points.Count} sites / {passed} paths / {roads} direct trails / {issues.Count} flags";
            File.WriteAllLines(Output(ProofFolder+label+".csv"),entries);
            File.WriteAllLines(Output(ProofFolder+label+".txt"),new[]{report}.Concat(issues));
            Record("Practice · "+label,report,ProofFolder+label+".txt");
            return report+" "+string.Join(" | ",issues.Take(9));
        }
    }
}

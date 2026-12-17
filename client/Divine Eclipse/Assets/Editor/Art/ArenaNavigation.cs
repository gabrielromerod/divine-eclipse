using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Unity.AI.Navigation;
using DivineEclipse.Visuals;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        const string BakedRoutes=EnvironmentRoot+"/Navigation/DE_Eclipse_Walkable.asset";
        internal static T[] InScene<T>(Scene scene) where T:Component =>
            scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();

        static void BakeNavigation(Transform board)
        {
            var surface=board.gameObject.AddComponent<NavMeshSurface>();
            surface.agentTypeID=0;
            surface.collectObjects=CollectObjects.Children;
            surface.useGeometry=NavMeshCollectGeometry.PhysicsColliders;
            surface.overrideTileSize=true;
            surface.tileSize=256;
            var modules=Modules().ToDictionary(m=>m.id);
            foreach(var t in board.GetComponentsInChildren<Transform>(true))
            {
                if(!modules.TryGetValue(t.name,out var m) || !PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject))continue;
                if(m.kind=="Landslide")
                {
                    var box=t.GetComponent<BoxCollider>();
                    var obstacle=t.gameObject.AddComponent<NavMeshObstacle>();
                    obstacle.shape=NavMeshObstacleShape.Box;
                    obstacle.size=box.size;
                    obstacle.center=box.center;
                    obstacle.carving=true;
                    obstacle.carveOnlyStationary=true;
                    obstacle.carvingTimeToStationary=0;
                    continue;
                }
                if(m.role=="Detail" && m.boxes.Length>0)
                {
                    var block=t.gameObject.AddComponent<NavMeshModifier>();
                    block.overrideArea=true;
                    block.area=NavMesh.GetAreaFromName("Not Walkable");
                }
                if(m.role=="Relic" || m.role=="Pickup")
                    t.gameObject.AddComponent<NavMeshModifier>().ignoreFromBuild=true;
            }
            RebuildNavigation(surface);
        }

        static void RebuildNavigation(NavMeshSurface surface)
        {
            // Resolve the diagonal routes between neighboring column bases.
            surface.overrideVoxelSize=true;
            surface.voxelSize=.0625f;
            Physics.SyncTransforms();
            Folder(EnvironmentRoot+"/Navigation");
            surface.BuildNavMesh();
            Require(surface.navMeshData!=null,"empty navigation bake");
            surface.RemoveData();
            surface.navMeshData.name="DE_Eclipse_Walkable";
            surface.navMeshData=Save(surface.navMeshData,BakedRoutes);
            AssetDatabase.SaveAssets();
            surface.AddData();
            Record("Arena · Humanoid NavMesh","Baked",BakedRoutes);
        }

        [Serializable] public class ArenaPoint
        {
            public string key,realm,kind;
            public Vector3 position,walkable;
            public bool active,objective;
        }
        [Serializable] public class Journey
        {
            public string spawn,target;
            public float length;
            public int corners;
            public string status;
        }
        [Serializable] public class TravelTest
        {
            public string geometry,agent,unity;
            public float radius,height,climb,voxel;
            public int tileSize,triangles,obstacles,spawnCount,targets;
            public bool carved;
            public ArenaPoint[] points;
            public Journey[] paths;
        }
        static List<ArenaPoint> Landmarks(Scene scene)
        {
            var points=new List<ArenaPoint>();
            var catalog=Modules().ToDictionary(m=>m.id);
            var multi=new Dictionary<string,int>();
            void Add(string realm,string kind,Vector3 p,bool active,bool objective)
            {
                string key=realm+" "+kind;
                multi.TryGetValue(key,out int i);
                multi[key]=++i;
                string label=key+(i>1?" "+i:"");
                points.Add(new ArenaPoint{key=label,kind=kind,realm=realm,position=p,active=active,objective=objective});
            }
            foreach(var t in InScene<Transform>(scene))
            {
                if(t.name.StartsWith("DE_Eclipse_Spawn_",StringComparison.Ordinal))
                    Add("Eclipse","Spawn "+t.name.Split('_').Last(),t.position,true,true);
                // Instances in Play mode lose their Editor prefab connection. Module IDs persist.
                if(!catalog.TryGetValue(t.name,out var part))continue;
                var k=part.kind;
                if(part.role=="Floor" || k=="Way" || k=="Wall")continue;
                var pos=t.position;
                bool active=t.gameObject.activeInHierarchy;
                bool target=active && (part.role=="Pickup" ||
                    new[]{"Altar","Sanctuary","Gate","Relic","Lightning","Fog","Sandstorm"}.Contains(k));
                string region=part.realm;
                if(k=="Gold10G")
                    region=Compass.Single(name=>t.parent.name.EndsWith(" · "+name,StringComparison.Ordinal));
                Add(region,k,pos,active,target);
                if(k=="Terrace")
                {
                    foreach(int sign in new[]{-1,1})
                        Add(part.realm,"Terrace end",pos+Vector3.up*1.5f+sign*3.5f*t.forward,true,true);
                }
            }
            return points;
        }
        static void CheckSpawnCircle(ArenaPoint[] spawns)
        {
            Require(spawns.Length==4,"spawn count");
            var first=spawns[0].position;
            var r=new Vector2(first.x,first.z).magnitude;
            Require(r>3,"spawn circle");
            for(int j=0;j<4;j++)
                Require(spawns.Any(s=>Vector3.Distance(s.position,Quaternion.Euler(0,90*j,0)*first)<.001f),"equal spawn spacing");
        }

        // Query the active scene, including the carved state after a player-loop update.
        public static string MeasureRoutes(bool closed=false)
        {
            var scene=SceneManager.GetActiveScene();
            Require(scene.path==ArenaPath,"open Arena_MVP for navigation inspection");
            var surface=InScene<NavMeshSurface>(scene).Single();
            Require(surface.navMeshData!=null && surface.isActiveAndEnabled,"surface disabled or bake missing");
            var settings=NavMesh.GetSettingsByID(surface.agentTypeID);
            Require(settings.agentTypeID==surface.agentTypeID && settings.agentRadius>0,"profile mismatch");
            var obstacles=InScene<NavMeshObstacle>(scene);
            var filter=new NavMeshQueryFilter{agentTypeID=surface.agentTypeID,areaMask=NavMesh.AllAreas};
            var practice=InScene<DivineEclipse.Arena.ArenaWorld>(scene).SingleOrDefault();
            if(practice)
            {
                var starts=practice.Map.sites.Where(site=>site.kind=="Spawn").Select(site=>site.point).ToArray();
                Require(starts.Length==12 && starts.All(p=>Mathf.Abs(p.Length-12.4f)<.002f)
                    && starts.All(a=>starts.Count(b=>a.Distance(b)<1.5f)==1),"twelve distinct starts");
                Require(obstacles.Length==2 && obstacles.All(o=>o.carving && o.isActiveAndEnabled==closed),"two passes");
                foreach(var o in obstacles)
                    Require(NavMesh.SamplePosition(o.transform.position,out _,.37f,filter)!=closed,"carved lane "+o.name);
                var result=RouteReport(closed?"ImportClosed":"ImportOpen");
                Require(result.Contains(" / 0 flags"),result);
                return result;
            }
            var points=Landmarks(scene);
            var spawns=points.Where(p=>p.kind.StartsWith("Spawn ",StringComparison.Ordinal)).ToArray();
            CheckSpawnCircle(spawns);
            var goals=points.Where(p=>p.objective).ToArray();
            Require(goals.Count(p=>p.kind=="Altar")==4 && goals.Count(p=>p.kind=="Sanctuary")==5 &&
                goals.Count(p=>p.kind=="Relic")==1 && goals.Count(p=>p.kind=="Gate")==8 &&
                goals.Count(p=>p.kind=="Terrace end")==4 && goals.Length>=38,"incomplete objective set");
            foreach(string realm in Compass)
            {
                Require(goals.Count(g=>g.realm==realm && g.kind=="Gold10G")==2,realm+" Gold spots");
                Require(goals.Count(g=>g.realm==realm && g.kind=="Explorer")==1,realm+" discovery");
            }
            Require(goals.Count(g=>g.kind=="StartingCache")==4 && goals.Count(g=>g.kind=="LostRelic")==1 &&
                goals.Count(g=>g.kind=="Guardian")==1 && points.Count(g=>g.kind=="DroppedGold" && !g.active)==1,
                "placeholder, contracts and spare drop");
            var test=new TravelTest{agent=NavMesh.GetSettingsNameFromID(surface.agentTypeID),geometry=surface.useGeometry.ToString(),
                radius=settings.agentRadius,height=settings.agentHeight,climb=settings.agentClimb,
                voxel=surface.voxelSize,tileSize=surface.tileSize,obstacles=obstacles.Length,carved=closed,
                triangles=NavMesh.CalculateTriangulation().indices.Length/3,unity=Application.unityVersion,
                points=points.ToArray(),spawnCount=spawns.Length,targets=goals.Length};
            Require(test.triangles>0 && obstacles.Length==2,"loaded triangulation and two collapsible paths");
            foreach(var obstacle in obstacles)
            {
                var center=obstacle.transform.position;
                Require(obstacle.carving && obstacle.isActiveAndEnabled==closed,"carving state "+center);
                Require(NavMesh.SamplePosition(center,out _,.37f,filter)!=closed,"terrace walkability "+center+" closed "+closed);
            }
            foreach(var goal in goals)
            {
                Require(NavMesh.SamplePosition(goal.position,out var sample,.7f,filter),"no NavMesh at "+goal.key+" "+goal.position);
                Require(Vector2.Distance(new Vector2(goal.position.x,goal.position.z),new Vector2(sample.position.x,sample.position.z))<.24f,
                    "destination blocked "+goal.key+" "+sample.position);
                goal.walkable=sample.position;
            }
            var routes=new List<Journey>();
            var path=new NavMeshPath();
            foreach(var from in spawns)
                foreach(var dest in goals)
                {
                    if(from==dest)continue;
                    Require(NavMesh.CalculatePath(from.walkable,dest.walkable,filter,path) &&
                            path.status==NavMeshPathStatus.PathComplete,from.key+" to "+dest.key+" "+path.status);
                    float length=0;
                    var line=path.corners;
                    for(int i=1;i<line.Length;i++)length+=Vector3.Distance(line[i],line[i-1]);
                    routes.Add(new Journey{spawn=from.key,target=dest.key,corners=line.Length,length=length,status=path.status.ToString()});
                }
            test.paths=routes.ToArray();
            var state=closed?"Closed":"Open";
            var file="art/evidence/NavMesh"+state+".json";
            File.WriteAllText(Output(file),JsonUtility.ToJson(test,true)+"\n");
            foreach(var p in points.Where(p=>p.objective || p.kind=="DroppedGold"))
                Record("Map · "+p.key,p.active?"Placed and reachable":"Inactive variant",file);
            Record("Arena · NavMesh "+state,$"{routes.Count} paths complete",file);
            return $"{state} · {routes.Count} complete paths · {test.triangles} NavMesh triangles";
        }

        public static string OpenForReview()
        {
            BatchReady();
            Require(!Application.isPlaying,"exit Play mode");
            var current=SceneManager.GetActiveScene();
            Require(SceneManager.sceneCount==1 && !current.isDirty && !string.IsNullOrEmpty(current.path),"save the current scene first");
            if(current.path!=ArenaPath)EditorSceneManager.OpenScene(ArenaPath);
            return MeasureRoutes();
        }
        public static string PreviewClosures(bool closed)
        {
            var s=SceneManager.GetActiveScene();
            Require(Application.isPlaying && s.path==ArenaPath,"run the arena in Play mode");
            var collapse=InScene<EnvironmentalEventVisual>(s).Single(v=>v.name=="DE_Inca_LandslideVisual");
            if(closed)collapse.Play(15);
            else collapse.Stop();
            return "Requested landslides "+closed;
        }
    }
}

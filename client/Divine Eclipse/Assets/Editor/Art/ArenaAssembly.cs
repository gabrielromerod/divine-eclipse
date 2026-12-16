using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        public const string EnvironmentRoot=Root+"/Environment/Arena";
        [Serializable] public class Box
        {
            public float x,y,z,w,h,d;
        }
        [Serializable] public class Module
        {
            public string id,realm,kind,role;
            public int triangles,materials,textureSize;
            public Box[] boxes;
            public string File => $"{EnvironmentRoot}/Models/{id}.fbx";
            public string PrefabPath => $"{EnvironmentRoot}/Prefabs/{id}.prefab";
        }
        [Serializable] public class Kit {public Module[] parts;}
        static Module[] Modules() => JsonUtility.FromJson<Kit>(File.ReadAllText("Assets/Editor/Art/ArenaKit.json")).parts;
        static BoxCollider Solid(GameObject root,Vector3 ctr,Vector3 dims)
        {
            var c=root.AddComponent<BoxCollider>();c.center=ctr;c.size=dims;return c;
        }
        static bool NeedsTriangleCollision(Module part) => part.role=="Floor" || part.role=="Low";

        // Unity 6000.7 exposes this importer option in the Inspector through its serialized property.
        // Only modules used by non-convex MeshColliders should carry the baked data.
        static bool TriangleCollision(ModelImporter importer,bool configure)
        {
            using var settings=new SerializedObject(importer);
            var triangle=settings.FindProperty("m_PreBakeTriangleCollisionMesh");
            Require(triangle!=null && triangle.propertyType==SerializedPropertyType.Boolean,
                importer.assetPath+" triangle baking setting");
            if(configure && !triangle.boolValue)
            {
                triangle.boolValue=true;
                settings.ApplyModifiedPropertiesWithoutUndo();
            }
            return triangle.boolValue;
        }

        public static string PrebakeFloors()
        {
            Require(!Application.isPlaying,"edit the arena imports outside Play Mode");
            int checkedCount=0, changed=0;
            foreach(var part in Modules().Where(NeedsTriangleCollision))
            {
                var importer=(ModelImporter)AssetImporter.GetAtPath(part.File);
                if(!TriangleCollision(importer,false))
                {
                    TriangleCollision(importer,true);
                    importer.SaveAndReimport();
                    changed++;
                }
                Require(TriangleCollision((ModelImporter)AssetImporter.GetAtPath(part.File),false),part.File);
                Record(part.id+" · Triangle collision","Pre-baked",part.File+".meta");
                checkedCount++;
            }
            return $"{checkedCount} checked, {changed} changed";
        }

        static void MakeModule(Module part,Material[] mats)
        {
            var imp=(ModelImporter)AssetImporter.GetAtPath(part.File);
            Require(imp!=null,part.File);
            if(NeedsTriangleCollision(part))TriangleCollision(imp,true);
            imp.importAnimation=false;imp.importCameras=false;imp.importLights=false;
            imp.animationType=ModelImporterAnimationType.None;
            imp.importNormals=ModelImporterNormals.Import;
            imp.isReadable=false;imp.addCollider=false;
            foreach(var map in imp.GetExternalObjectMap())
                if(map.Key.type==typeof(Material) && mats.All(m=>m.name!=map.Key.name))imp.RemoveRemap(map.Key);
            BindMaterials(imp,mats);
            if(AssetDatabase.WriteImportSettingsIfDirty(part.File))
                AssetDatabase.ImportAsset(part.File,ImportAssetOptions.ForceSynchronousImport);
            var obj=Object.Instantiate(Load<GameObject>(part.File));
            try
            {
                obj.name=part.id;
                var mesh=obj.GetComponentInChildren<MeshFilter>();
                var ren=mesh.GetComponent<MeshRenderer>();
                Require(mesh.sharedMesh!=null && ren.sharedMaterials.Length==part.materials &&
                    mesh.sharedMesh.subMeshCount==part.materials,part.id+" material groups");
                var sub=Enumerable.Range(0,mesh.sharedMesh.subMeshCount).ToArray();
                Require(sub.Sum(i=>(int)mesh.sharedMesh.GetIndexCount(i)/3)==part.triangles,part.id+" geometry");
                ren.sharedMaterials=ren.sharedMaterials.Select(m=>mats.FirstOrDefault(a=>a.name==m.name)??mats[0]).ToArray();
                ren.lightProbeUsage=LightProbeUsage.Off;
                ren.reflectionProbeUsage=ReflectionProbeUsage.Off;
                if(part.role=="Floor"||part.kind=="Way")ren.shadowCastingMode=ShadowCastingMode.Off;
                if(NeedsTriangleCollision(part))
                    mesh.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh.sharedMesh;
                foreach(var b in part.boxes)Solid(obj,new Vector3(b.x,b.y,b.z),new Vector3(b.w,b.h,b.d));
                if(part.role=="Ramp")
                {
                    var ramp=new GameObject("Continuous incline");
                    ramp.transform.SetParent(obj.transform,false);
                    ramp.transform.localPosition=new Vector3(0,.737f,0);
                    ramp.transform.localRotation=Quaternion.Euler(-Mathf.Atan2(1.5f,8f)*Mathf.Rad2Deg,0,0);
                    Solid(ramp,Vector3.zero,new Vector3(8,.168f,Mathf.Sqrt(66.25f)));
                }
                if(part.role=="Relic")
                {
                    var trigger=obj.AddComponent<SphereCollider>();
                    trigger.center=new Vector3(0,1.44f,0);
                    trigger.radius=.92f;trigger.isTrigger=true;
                }
                else if(part.role=="Pickup")
                {
                    var trigger=obj.AddComponent<SphereCollider>();
                    trigger.center=Vector3.up*Mathf.Min(.75f,ren.bounds.extents.y);
                    trigger.radius=Mathf.Max(.55f,Mathf.Min(.9f,ren.bounds.extents.x));
                    trigger.isTrigger=true;
                    ren.lightProbeUsage=LightProbeUsage.BlendProbes;
                }
                else if(part.kind!="Landslide")
                    foreach(Transform node in obj.GetComponentsInChildren<Transform>())
                        GameObjectUtility.SetStaticEditorFlags(node.gameObject,StaticEditorFlags.BatchingStatic);
                if(part.role=="Detail" && part.boxes.Length==0) // Ground paint only.
                    ren.shadowCastingMode=ShadowCastingMode.Off;
                Require(PrefabUtility.SaveAsPrefabAsset(obj,part.PrefabPath)!=null,part.id);
                Record(part.id+" · Prefab","Built",part.PrefabPath);
            }
            finally{Object.DestroyImmediate(obj);}
        }
        [MenuItem("Divine Eclipse/Art/Build arena modules")]
        public static void BuildKit() => ImportModules(_=>true);
        public static void BuildPickups() => ImportModules(m=>m.role=="Pickup");
        public static void BuildPatina()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach(var group in Modules().Where(Patina).GroupBy(p=>p.realm))
            {
                string r=group.Key;
                var atlas=Load<Texture2D>($"{EnvironmentRoot}/Textures/DE_{r}_Atlas.png");
                var fused=DetailedStone(EnvironmentRoot+"/Materials",r,atlas);
                Record(fused.name+" · Material","Generated",AssetDatabase.GetAssetPath(fused));
                foreach(var part in group)MakeModule(part,new[]{fused});
            }
            AssetDatabase.SaveAssets();
        }
        static bool Patina(Module module)=>module.role!="Floor" && module.materials==1;

        // A single linear red/alpha map shares the same cell layout as all five base atlases.
        static Material DetailedStone(string folder,string realm,Texture2D atlas)
        {
            var surface=Pattern("Eclipse_Surface");
            var id=$"DE_{realm}_Patina";
            var source=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=id};
            source.SetTexture("_BaseMap",atlas);
            source.SetFloat("_Smoothness",1);
            source.SetTexture("_MetallicGlossMap",surface);
            source.EnableKeyword("_METALLICSPECGLOSSMAP");
            return Save(source,$"{folder}/{id}.mat");
        }
        static void ImportModules(Func<Module,bool> keep)
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            string matDir=EnvironmentRoot+"/Materials";
            Folder(matDir);Folder(EnvironmentRoot+"/Prefabs");
            foreach(var group in Modules().Where(keep).GroupBy(m=>m.realm))
            {
                string r=group.Key;
                var atlas=Texture($"{EnvironmentRoot}/Textures/DE_{r}_Atlas.png");
                var kit=Surface(matDir,r,atlas);
                var fused=DetailedStone(matDir,r,atlas);
                var stone=Texture($"{EnvironmentRoot}/Textures/DE_{r}_Paving.png",false,1024,true);
                var id="DE_"+r+"_Paving";
                var floor=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=id};
                floor.SetTexture("_BaseMap",stone);floor.SetFloat("_Smoothness",.065f);
                floor=Save(floor,$"{matDir}/{id}.mat");
                foreach(var mat in kit.Append(floor).Append(fused))
                    Record(mat.name+" · Material","Generated",AssetDatabase.GetAssetPath(mat));
                foreach(var part in group)
                    MakeModule(part,part.role=="Floor"?new[]{floor}:Patina(part)?new[]{fused}:kit);
            }
            AssetDatabase.SaveAssets();
        }
        // Parent each compass sector at the origin. Local +Z points away from the Sanctuary.
        static GameObject Place(Transform parent,string realm,string kind,float x,float z,float yaw=0,float y=0)
        {
            var id=$"DE_{realm}_{kind}";
            var go=(GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>($"{EnvironmentRoot}/Prefabs/{id}.prefab"),parent);
            go.transform.localPosition=new Vector3(x,y,z);
            go.transform.localRotation=Quaternion.Euler(0,yaw,0);
            return go;
        }
        static Transform Group(string name,Transform parent=null)
        {
            var t=new GameObject(name).transform;
            if(parent!=null)t.SetParent(parent,false);
            return t;
        }
        public static readonly string[] Compass={"Greek","Japanese","Inca","Egyptian"};
        static void Sector(int i,Transform board)
        {
            string r=Compass[i];
            var root=Group(new[]{"North","East","South","West"}[i]+" · "+r,board);
            root.localRotation=Quaternion.Euler(0,i*90,0);
            var ground=Group("Paving",root);
            for(int z=25;z<=55;z+=10)
                for(int x=-z;x<=z;x+=10)
                    Place(ground,r,x==-z?"CornerL":x==z?"CornerR":"Ground",x,z);
            var walls=Group("Boundary",root);
            for(int j=-55;j<=55;j+=10)Place(walls,r,"Wall",j,59.5f);
            foreach(float k in new[]{23.92f,35.6f,42.67f,54.3f})Place(walls,r,"Wall",k,k,-45);
            Place(walls,r,"Wall",0,20);
            var paths=Group("Approaches",root);
            foreach(float z in new[]{25,35,45,55}) Place(paths,r,"Way",0,z);
            foreach(int s in new[]{-1,1})
            {
                Place(walls,r,"Gate",s*10,20);
                Place(walls,r,"Wall",s*17.95f,20);
                Place(paths,r,"Way",s*10,25);
                foreach(float x in new[]{10,20,30})Place(paths,r,"Way",x*s,50,90,.017f);
                Place(paths,r,"Way",s*10,35);
                Place(paths,r,"Way",s*10,45);
            }
            // Keep both altar columns behind the standing area from the game camera.
            Place(root,r,"Altar",0,31,-45-i*90,.105f);
            Place(root,r,"Sanctuary",0,49,-45-i*90,.105f);
            var markers=Group("Contracts and Divine Loot",root);
            // Preserve the front of the floating compass and the embossed Gold face.
            float facing=-90*i;
            Place(markers,r,"Explorer",0,24.3f,facing,.108f);
            Place(markers,"Eclipse","Gold10G",-10,32.8f,facing,.108f);
            Place(markers,"Eclipse","Gold10G",10.85f,41,facing,.108f);
            var events=Group("Event landmarks",root);
            var nature=Group("Boundary terrain",root);
            foreach(int s in new[]{-1,1})
            {
                if(r=="Inca")
                {
                    Place(events,r,"Terrace",16*s,36);
                    Place(events,r,"Ramp",16*s,27);
                    Place(events,r,"Ramp",16*s,45,180);
                    var slide=Place(events,r,"Landslide",16*s,36,0,1.52f);
                    slide.SetActive(false);
                }
                else
                {
                    string phenomenon=r=="Greek"?"Lightning":r=="Japanese"?"Fog":"Sandstorm";
                    Place(events,r,phenomenon,16*s,35);
                    Place(events,r,phenomenon,32*s,43);
                }
                Place(nature,r,"Terrain",23*s,30,32*s);
                Place(nature,r,"Terrain",25*s,39.4f,-7*s).transform.localScale=Vector3.one*.83f;
                Place(nature,r,s==1?"Ruin":"Terrain",41*s,47,38*s);
                Place(nature,r,"Ruin",28*s,56,4*s);
                Place(nature,r,s==-1?"Ruin":"Terrain",50*s,56,-12*s);
                Place(nature,r,"Terrain",5.13f*s,39,90).transform.localScale=Vector3.one*.77f;
                var alternate=new[]{"Laurel","Bamboo","StoneWall","Obelisk"}[i];
                var canopy=r=="Japanese"?"Pine":"Grove";
                void Plant(string kind,float x,float z,float angle,float size)
                {
                    var tree=Place(nature,r,kind,x*s,z,angle*s);
                    tree.transform.localScale=Vector3.one*size;
                }
                Plant(alternate,18.7f,24,33,.874f);
                Plant(r=="Egyptian"?"Grove":alternate,6.2f,30.5f,134,.663f);
                Plant(canopy,23.5f,35.1f,87,.903f);
                Plant(s==-1?alternate:"Grove",23,45.1f,62,.943f);
                Plant("Grove",12,55,47,1.077f);
                Plant(s==1?alternate:canopy,38.5f,53.6f,64,.951f);
                Plant("Grove",46,55.4f,17,.821f);

                // Cluster the ground cover on the outer side of the painted path trim.
                Place(nature,r,"Verge",3.87f*s,25.1f,4*s);
                Place(nature,r,"Verge",6.16f*s,34.89f,-4*s);
                Place(nature,r,"Verge",6.13f*s,43.1f,3*s);
                Place(nature,r,"Verge",3.96f*s,39.047f,-5*s);
                Place(nature,r,"Verge",9.8f*s,54.36f,88);
                Place(nature,r,"Verge",17.3f*s,54.52f,94);
                Place(nature,r,"Verge",31.2f*s,54.07f,86);
                if(r!="Inca")
                {
                    Place(nature,r,"Verge",17.9f*s,27.07f,17*s);
                    Place(nature,r,"Verge",17.1f*s,44.08f,-8*s);
                }
            }
        }
        static void Center(Transform board)
        {
            var root=Group("Center · Eclipse",board);
            var floor=Group("Paving",root);
            for(int x=-15;x<=15;x+=10)for(int z=-15;z<=15;z+=10)Place(floor,"Eclipse","Ground",x,z);
            Place(root,"Eclipse","Sanctuary",0,0);
            Place(root,"Eclipse","Relic",0,0,0,.232f);
            var contract=Group("Contract objects",root);
            Place(contract,"Eclipse","Guardian",-12.3f,-4.1f,135);
            Place(contract,"Eclipse","LostRelic",12.3f,4.1f,-45);
            var drop=Place(Group("Dropped loot example",root),"Eclipse","DroppedGold",13,-5.5f);
            drop.SetActive(false);
            for(int j=0;j<4;j++)
            {
                var corner=Group(Compass[j]+" approach",root);
                corner.localRotation=Quaternion.Euler(0,j*90,0);
                Place(corner,"Eclipse","Spire",10,10,90,.125f);
                Place(corner,"Eclipse","Spire",16.9f,16.9f,90);
                Place(corner,"Eclipse","Way",0,13.65f);
                Place(corner,"Eclipse","StartingCache",0,12,45,.108f);
                foreach(int s in new[]{-1,1})
                {
                    Place(corner,"Eclipse","Way",10*s,15);
                    if(s==1)Place(corner,"Eclipse","Way",7.62f,7.62f,45,.015f);
                }
                Place(corner,"Eclipse","Seat",0,5.98f,0,.161f);
                var spawn=Group("DE_Eclipse_Spawn_"+Compass[j],corner);
                spawn.localPosition=new Vector3(0,.327f,5.98f);
                spawn.localRotation=Quaternion.Euler(0,180,0);
                var champion=Gods[Array.IndexOf(Realms,Compass[j])];
                var champ=(GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Prefab(champion)),spawn);
                champ.transform.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
            }
        }
        public static Quaternion Iso=>Quaternion.Euler(40,-45,0);
        static Camera LightArena()
        {
            RenderSettings.ambientMode=AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.651f,.695f,.81f);
            RenderSettings.ambientSkyColor=new Color(.651f,.695f,.81f);
            RenderSettings.ambientEquatorColor=new Color(.518f,.492f,.678f);
            RenderSettings.ambientGroundColor=new Color(.404f,.325f,.441f);
            RenderSettings.reflectionIntensity=.45f;RenderSettings.skybox=null;
            var key=new GameObject("Late sun").AddComponent<Light>();
            key.type=LightType.Directional;key.transform.rotation=Quaternion.Euler(47,12,0);
            key.color=new Color(1,.933f,.88f);key.intensity=1.31f;
            key.shadows=LightShadows.Soft;key.shadowStrength=.789f;
            key.shadowBias=.04f;key.shadowNormalBias=.28f;RenderSettings.sun=key;
            var cam=new GameObject("Isometric camera").AddComponent<Camera>();
            cam.tag="MainCamera";cam.orthographic=true;cam.orthographicSize=11.2f;
            cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.043f,.061f,.126f);
            cam.transform.SetPositionAndRotation(Iso*Vector3.back*29.56f,Iso);
            cam.nearClipPlane=.12f;cam.farClipPlane=240;cam.allowMSAA=false;
            return cam;
        }
        public static void BatchReady()
        {
            var s=SceneManager.GetActiveScene();
            if(Application.isBatchMode && string.IsNullOrEmpty(s.path) && !s.isDirty && s.rootCount==0)
                EditorSceneManager.OpenScene("Assets/Scenes/SunTrial.unity");
        }
        [MenuItem("Divine Eclipse/Art/Assemble Arena MVP")]
        public static void BuildArena()
        {
            BatchReady();
            var original=SceneManager.GetActiveScene();
            Require(!SceneManager.GetSceneByPath(ArenaPath).isLoaded,"Close the existing Arena_MVP scene before rebuilding it.");
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
            try
            {
                SceneManager.SetActiveScene(scene);
                var board=Group("DE_Eclipse_Arena");
                for(int i=0;i<4;i++)Sector(i,board);
                Center(board);
                LightArena();
                BakeNavigation(board);
                Require(EditorSceneManager.SaveScene(scene,ArenaPath),"scene save");
                Record("Arena · Scene","Assembled",ArenaPath);
            }
            finally
            {
                SceneManager.SetActiveScene(original);
                EditorSceneManager.CloseScene(scene,true);
            }
        }
    }
}

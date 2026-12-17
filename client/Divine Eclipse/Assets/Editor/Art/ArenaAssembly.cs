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
        static bool TriangleCollision(ModelImporter importer,bool configure)=>BakedCollision(importer,false,configure);
        static bool BakedCollision(ModelImporter importer,bool convex,bool configure)
        {
            using var settings=new SerializedObject(importer);
            var key=convex?"m_PreBakeConvexCollisionMesh":"m_PreBakeTriangleCollisionMesh";
            var field=settings.FindProperty(key);
            Require(field!=null && field.propertyType==SerializedPropertyType.Boolean,
                importer.assetPath+" "+key);
            if(configure && !field.boolValue)
            {
                field.boolValue=true;
                settings.ApplyModifiedPropertiesWithoutUndo();
            }
            return field.boolValue;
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
        public static void BuildIncaArchitecture() =>
            ImportModules(m=>m.realm=="Inca" && (m.kind=="Wall" || m.kind=="Altar" ||
                m.kind=="Sanctuary" || m.kind=="Gate"));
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
            cam.gameObject.AddComponent<AudioListener>();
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
        public static void BuildArena() => AssemblePractice();
    }
}

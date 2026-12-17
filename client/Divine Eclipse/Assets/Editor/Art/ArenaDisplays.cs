using System;
using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Visuals;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        internal const string Displays="DE_Eclipse_Visuals";
        internal static readonly string[] Phenomena={"Lightning","Fog","Landslide","Sandstorm"};

        static Texture2D Pattern(string name,bool tile=false)
        {
            var file=EnvironmentRoot+"/Textures/DE_"+name+".png";
            var imp=(TextureImporter)AssetImporter.GetAtPath(file);
            imp.sRGBTexture=false;
            imp.mipmapEnabled=true;
            imp.wrapMode=tile?TextureWrapMode.Repeat:TextureWrapMode.Clamp;
            imp.maxTextureSize=512;
            imp.textureCompression=TextureImporterCompression.CompressedHQ;
            if(AssetDatabase.WriteImportSettingsIfDirty(file))
                AssetDatabase.ImportAsset(file,ImportAssetOptions.ForceSynchronousImport);
            return Load<Texture2D>(file);
        }

        static Material Ink(string name,string shader,Texture2D pattern=null,int style=0,Color? tint=null)
        {
            var fx=Shader.Find("Divine Eclipse/"+shader);
            Require(fx && !ShaderUtil.ShaderHasError(fx),shader+" display shader");
            var material=new Material(fx){name="DE_"+name};
            if(pattern)material.SetTexture("_Pattern",pattern);
            if(shader=="Weather")material.SetFloat("_Style",style);
            if(shader=="Drift")
            {
                material.SetColor("_Tint",tint.Value);
                material.SetFloat("_Sector",style);
            }
            var path=EnvironmentRoot+"/Materials/"+material.name+".mat";
            material=Save(material,path);
            Record("Arena · "+material.name,"Created",path);
            return material;
        }
        static Mesh Sheet(string kind)
        {
            var file=EnvironmentRoot+"/Models/DE_Eclipse_"+kind+".fbx";
            var importer=(ModelImporter)AssetImporter.GetAtPath(file);
            importer.animationType=ModelImporterAnimationType.None;
            importer.importAnimation=false;
            importer.importLights=false;
            importer.importCameras=false;
            importer.isReadable=false;
            importer.materialImportMode=ModelImporterMaterialImportMode.None;
            if(AssetDatabase.WriteImportSettingsIfDirty(file))
                AssetDatabase.ImportAsset(file,ImportAssetOptions.ForceSynchronousImport);
            return Load<GameObject>(file).GetComponentInChildren<MeshFilter>().sharedMesh;
        }
        static MeshRenderer Field(Transform root,Mesh mesh,Material mat,Vector3 at,Vector3 scale,float yaw=0)
        {
            var t=Group(mat.name,root);
            t.SetPositionAndRotation(at,Quaternion.Euler(0,yaw,0));
            t.localScale=scale;
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=t.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=mat;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            renderer.lightProbeUsage=LightProbeUsage.Off;
            renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
            renderer.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
            return renderer;
        }

        static void BindList(SerializedObject obj,string key,Object[] objects)
        {
            var list=obj.FindProperty(key);
            list.arraySize=objects.Length;
            for(int j=0;j<objects.Length;j++)list.GetArrayElementAtIndex(j).objectReferenceValue=objects[j];
        }

        static Mesh Thunderhead()=>Load<GameObject>(EnvironmentRoot+"/Models/DE_Greek_Lightning.fbx")
            .GetComponentInChildren<MeshFilter>().sharedMesh;

        public static void ImportThunderhead()=>ImportModules(module=>module.kind=="Lightning");

        static void StormShelves(Transform parent)
        {
            var cloud=Thunderhead();
            Require(cloud.bounds.min.y>.24f,"No storm geometry on the floor");
            var material=Ink("Greek_StormShelf","Weather",Pattern("Eclipse_Wind",true),6);
            var points=parent.GetComponentsInChildren<Transform>().Where(t=>t.name=="DE_Greek_Lightning").ToArray();
            Require(points.Length==4,"four storm shelves");
            foreach(var t in points)Field(t,cloud,material,t.position,Vector3.one,0);
        }

        static void AtmosphereEvent(Scene scene,Transform root,int i,Mesh floor,Mesh bell,Mesh fork,Texture2D wind)
        {
            var realm=Compass[i];
            var name="DE_"+realm+"_"+Phenomena[i];
            var display=Group(name+"Visual",root).gameObject.AddComponent<EnvironmentalEventVisual>();
            var warning=Group("Warning",display.transform);
            var active=Group("Playing",display.transform);
            var caution=i==0?Ink("Greek_Caution","Weather",wind,7):Ink(realm+"_Caution","Weather",Pattern(realm+"_Caution"));
            var zones=InScene<Transform>(scene).Where(t=>t.name==name).ToArray();
            Require(zones.Length==(i==2?2:4),"environmental markers for "+realm);
            var closures=new List<GameObject>();
            string[] styleNames={"Fork","Mist","Debris","Sirocco"};
            var effect=Ink(realm+"_"+styleNames[i],"Weather",wind,new[]{1,3,5,4}[i]);
            Material ground;
            if(i==0)ground=Ink("Greek_Discharge","Weather",wind,2);
            else if(i==1)ground=Ink("Japanese_Drift","Drift",wind,0,new Color(.91f,.79f,.94f,.71f));
            else if(i==2)ground=Ink("Inca_Dust","Drift",wind,0,new Color(.78f,.67f,.46f,.59f));
            else
            {
                ground=Ink("Egyptian_Drift","Drift",wind,1,new Color(1,.658f,.305f,.38f));
                Field(active,floor,ground,new Vector3(-49,2.18f,0),new Vector3(80,1,31),270);
            }
            for(int j=0;j<zones.Length;j++)
            {
                var marker=zones[j];
                var pt=marker.position;
                if(i==2)
                {
                    var o=marker.GetComponent<NavMeshObstacle>();
                    Require(o && o.carving && !marker.gameObject.activeSelf,"inactive closure");
                    closures.Add(marker.gameObject);
                    var extent=o.size*.5f;
                    var angle=marker.eulerAngles.y;
                    Field(warning,floor,caution,pt+Vector3.up*.077f,new Vector3(extent.x/.955f,1,extent.z/.955f),angle+180);
                    Field(active,bell,effect,pt,new Vector3(3.86f,2.73f,1.77f),angle);
                    Field(active,floor,ground,pt+Vector3.up*.688f,new Vector3(4,1,2.94f),angle);
                    continue;
                }
                if(i==0)
                {
                    Field(warning,Thunderhead(),caution,pt,Vector3.one,0);
                    Field(active,Thunderhead(),ground,pt,Vector3.one,0);
                    // In-cloud fork during the regional event. The practice view
                    // draws a separate discharge to every exposed visible actor.
                    Field(active,fork,effect,pt+Vector3.up*3.71f,new Vector3(.76f,.315f,.76f),j*59);
                }
                else
                {
                    Field(warning,floor,caution,pt+Vector3.up*.114f,new Vector3(4.35f,1,4.35f),-45);
                    float height=i==1?2.82f:5.15f;
                    Field(active,bell,effect,pt,new Vector3(4.34f,height,4.22f),-45+j*7);
                    if(i==1)Field(active,floor,ground,pt+Vector3.up*1.27f,new Vector3(4.16f,1,4.16f),-45);
                }
            }
            var obj=new SerializedObject(display);
            obj.FindProperty("warning").objectReferenceValue=warning.gameObject;
            obj.FindProperty("effect").objectReferenceValue=active.gameObject;
            BindList(obj,"warningSurfaces",warning.GetComponentsInChildren<Renderer>());
            BindList(obj,"effectSurfaces",active.GetComponentsInChildren<Renderer>());
            BindList(obj,"closures",closures.ToArray());
            obj.ApplyModifiedPropertiesWithoutUndo();
            display.Stop();
        }

        static void Dials(Scene s,Transform root,Mesh floor)
        {
            var mat=Ink("Eclipse_Claim","Capture");
            Color[] swatches={new Color(.2f,.83f,1),new Color(1,.27f,.43f),new Color(.19f,1,.68f),new Color(1,.56f,.113f)};
            foreach(string realm in Compass.Append("Eclipse"))
            {
                bool final=realm=="Eclipse";
                string id="DE_"+realm+(final?"_Relic":"_Altar");
                var center=InScene<Transform>(s).Single(t=>t.name==id && PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject));
                var node=Group(id+"Capture",root);
                node.position=center.position;
                var visual=node.gameObject.AddComponent<CaptureAreaVisual>();
                // Display fits the dais. No trigger or capture time is defined by this radius.
                float r=final?2.68f:1.93f;
                var dial=Field(node,floor,mat,center.position+Vector3.up*(final?.046f:.204f),new Vector3(r/.949f,1,r/.949f),-45);
                var obj=new SerializedObject(visual);
                obj.FindProperty("dial").objectReferenceValue=dial;
                var array=obj.FindProperty("swatches");
                array.arraySize=swatches.Length;
                for(int j=0;j<swatches.Length;j++)array.GetArrayElementAtIndex(j).colorValue=swatches[j];
                obj.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        static void Boundary(Transform root,Mesh floor)
        {
            var ring=Group("DE_Eclipse_Ring",root).gameObject.AddComponent<EclipseRingVisual>();
            var mat=Ink("Eclipse_Boundary","Boundary");
            var overlay=Field(ring.transform,floor,mat,Vector3.zero,new Vector3(125,1,125));
            overlay.enabled=false;
            var obj=new SerializedObject(ring);
            obj.FindProperty("overlay").objectReferenceValue=overlay;
            obj.FindProperty("paletteSteps").intValue=6;
            obj.ApplyModifiedPropertiesWithoutUndo();
            Camera.main.GetUniversalAdditionalCameraData().requiresDepthTexture=true;
        }

        public static string InstallVisuals()
        {
            var s=EditableArena();
            CheckBake(s);
            var old=s.GetRootGameObjects().FirstOrDefault(g=>g.name==Displays);
            if(old)Object.DestroyImmediate(old);
            var root=Group(Displays);
            var floor=Sheet("Footprint");
            var bell=Sheet("Veil");
            var fork=Sheet("Fork");
            var wind=Pattern("Eclipse_Wind",true);
            for(int i=0;i<4;i++)AtmosphereEvent(s,root,i,floor,bell,fork,wind);
            Dials(s,root,floor);
            Boundary(root,floor);
            var world=InScene<DivineEclipse.Arena.ArenaWorld>(s).SingleOrDefault();
            if(world)BindPractice(world);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(s);
            Require(EditorSceneManager.SaveScene(s),"save visual components");
            foreach(var behaviour in root.GetComponentsInChildren<MonoBehaviour>(true))
                Record("Arena · "+behaviour.name,"Wired",ArenaPath);
            var budget=world?" · "+FitScenery():string.Empty;
            return "Four events, five capture areas and one externally driven ring"+budget;
        }
    }
}

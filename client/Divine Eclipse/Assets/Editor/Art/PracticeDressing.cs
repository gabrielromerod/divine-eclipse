using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Visuals;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        [Serializable] public class SceneryPart
        {
            public string id,style;
            public Box[] boxes;
            public int triangles;
        }
        [Serializable] public class Spot
        {
            public string id;
            public float x,y,z,yaw,size;
        }
        [Serializable] public class Shortcut
        {
            public string name;
            public int left,right;
            public float x1,z1,x2,z2;
        }
        [Serializable] public class Scenery
        {
            public SceneryPart[] parts;
            public Spot[] spots;
            public Shortcut[] gaps;
        }
        public static Scenery Countryside(string region)
        {
            string file="Assets/Editor/Art/DE_"+region+"_Scenery.json";
            return File.Exists(file)?JsonUtility.FromJson<Scenery>(File.ReadAllText(file)):null;
        }
        static readonly string[] MotionModes={"Horizon","Leaves","Grass","Banner","Flight","Smoke","Water","Cloud","Koi","Pulse","Cinder","Blossom","Wings","Orbit","Orrery"};
        static Material LandscapeSurface(string region,string style)
        {
            int motion=Array.IndexOf(MotionModes,style);
            string name=$"DE_{region}_Countryside";
            var atlas=Texture($"{EnvironmentRoot}/Textures/{name}.png");
            var shader=Shader.Find(motion<0?"Universal Render Pipeline/Lit":"Divine Eclipse/Living landscape");
            Require(shader && !ShaderUtil.ShaderHasError(shader),"scenery shader "+style);
            var mat=new Material(shader){name=name+"_"+style,enableInstancing=true};
            mat.SetTexture("_BaseMap",atlas);
            if(motion>=0)
            {
                mat.SetFloat("_Flow",motion);
                mat.SetColor("_Tint",region=="Inca"?new Color(.142f,.57f,.657f):
                    region=="Japanese"?new Color(.12f,.48f,.48f):new Color(.08f,.59f,.71f));
            }
            else mat.SetFloat("_Smoothness",.105f);
            return Save(mat,EnvironmentRoot+"/Materials/"+mat.name+".mat");
        }
        static GameObject Weave(SceneryPart part,Material material,string file)
        {
            var obj=Object.Instantiate(Load<GameObject>(file));
            try
            {
                obj.name=part.id;
                var rig=obj.AddComponent<PennantWind>();
                rig.cloth=obj.GetComponentInChildren<SkinnedMeshRenderer>();
                Require(rig.cloth && rig.cloth.sharedMesh.GetIndexCount(0)==part.triangles*3,
                    "Missing banner skin "+part.id);
                rig.cloth.sharedMaterial=material;
                rig.cloth.shadowCastingMode=ShadowCastingMode.On; // Both passes have Cull Off.
                rig.cloth.reflectionProbeUsage=ReflectionProbeUsage.Off;
                rig.cloth.quality=SkinQuality.Bone2;
                var b=rig.cloth.localBounds;b.Expand(1.3f);rig.cloth.localBounds=b;
                rig.warp=Enumerable.Range(0,3).Select(i=>rig.cloth.bones.Single(j=>j.name=="Weft"+i)).ToArray();
                var result=PrefabUtility.SaveAsPrefabAsset(obj,$"{EnvironmentRoot}/Prefabs/{part.id}.prefab");
                Require(result,"banner "+part.id);
                Record(part.id+" · Prefab","3 cloth joints, "+part.triangles+" triangles",AssetDatabase.GetAssetPath(result));
                return result;
            }
            finally{Object.DestroyImmediate(obj);}
        }
        // The shared olive and cherry stem bends toward negative local Z at
        // capsule height. Keep the visual root and the planting site fixed.
        const float CanopyCenterZ=-.064f;
        static bool CurvedStem(string id)=>id=="DE_Greek_OliveTree" || id=="DE_Japanese_Sakura";

        static void RoundSupport(GameObject obj,Vector3 center,float radius,float height)
        {
            var shaft=obj.AddComponent<CapsuleCollider>();
            shaft.center=center;
            shaft.radius=radius;
            shaft.height=height;
        }

        // Match the square foundation and the round stem separately. On a slope
        // only one can be exposed. The dimensions come from villages.column.
        static void CountrySolids(GameObject obj,SceneryPart part)
        {
            foreach(var b in part.boxes)
            {
                var center=new Vector3(b.x,b.y,b.z);
                if(part.id=="DE_Greek_RuinedShaft" || part.id=="DE_Greek_Peristyle")
                {
                    float height=part.id=="DE_Greek_RuinedShaft"?2.70f:4.40f;
                    var axis=new Vector3(b.x,0,b.z);
                    Solid(obj,axis+Vector3.down*1.725f,new Vector3(1.21f,3.79f,1.21f));
                    RoundSupport(obj,axis+Vector3.up*(height*.5f),.51f,height+.44f);
                }
                else if(part.id.EndsWith("_Standard",StringComparison.Ordinal))
                    RoundSupport(obj,center,.09f,b.h);
                else if(part.style=="Leaves" && part.boxes.Length==1)
                {
                    if(CurvedStem(part.id))center.z=CanopyCenterZ;
                    RoundSupport(obj,center,(b.w+b.d)*.25f,b.h);
                }
                else Solid(obj,center,new Vector3(b.w,b.h,b.d));
            }
        }

        static GameObject MakeCountryPart(SceneryPart part,Material material)
        {
            string file=$"{EnvironmentRoot}/Models/{part.id}.fbx";
            var imp=(ModelImporter)AssetImporter.GetAtPath(file);
            Require(imp!=null,file);
            imp.animationType=part.style=="Banner"?ModelImporterAnimationType.Generic:ModelImporterAnimationType.None;
            if(part.style=="Banner")imp.avatarSetup=ModelImporterAvatarSetup.NoAvatar;
            imp.importAnimation=imp.importCameras=imp.importLights=imp.addCollider=false;
            bool architecture=part.style=="Stone" || part.style=="Rock";
            imp.generateSecondaryUV=architecture;
            bool convex=part.style=="Rock" || part.id=="DE_Inca_SunStone";
            if(convex)BakedCollision(imp,true,true);
            if(part.id.EndsWith("Ford")||part.id.EndsWith("_AndenesStair")||part.id.EndsWith("_FarmTerrace"))
                TriangleCollision(imp,true);
            imp.importNormals=ModelImporterNormals.Import;
            if(AssetDatabase.WriteImportSettingsIfDirty(file))
                AssetDatabase.ImportAsset(file,ImportAssetOptions.ForceSynchronousImport);
            if(part.style=="Banner")return Weave(part,material,file);
            var mesh=Load<GameObject>(file).GetComponentInChildren<MeshFilter>().sharedMesh;
            Require(mesh.subMeshCount==1 && mesh.GetIndexCount(0)==part.triangles*3,part.id+" triangle count");
            var obj=new GameObject(part.id);
            try
            {
                obj.AddComponent<MeshFilter>().sharedMesh=mesh;
                var ren=obj.AddComponent<MeshRenderer>();
                ren.sharedMaterial=material;
                ren.lightProbeUsage=LightProbeUsage.BlendProbes;
                ren.reflectionProbeUsage=ReflectionProbeUsage.Off;
                if(part.style=="Grass" || part.style=="Wings" || part.style=="Blossom" || part.style=="Orbit")
                    Require(mesh.HasVertexAttribute(VertexAttribute.Color),part.id+" missing motion data");
                if(part.style=="Flight" || part.style=="Grass" || part.style=="Wings" || part.style=="Blossom" || part.style=="Orbit")
                    ren.shadowCastingMode=ShadowCastingMode.On;
                else if(!architecture && part.style!="Leaves" && part.style!="Koi" && part.style!="Pulse" && part.style!="Orrery")
                    ren.shadowCastingMode=ShadowCastingMode.Off;
                // Expand culling bounds for procedural wing beats and lateral flight.
                float sway=part.style switch {"Flight"=>5.6f,"Cloud"=>2.4f,"Koi"=>1.2f,"Smoke"=>1f,
                    "Wings" or "Orbit" or "Blossom"=>3.1f, _=>0};
                if(sway>0)obj.AddComponent<SceneryBounds>().travel=sway;
                if(architecture)GameObjectUtility.SetStaticEditorFlags(obj,StaticEditorFlags.ContributeGI|StaticEditorFlags.BatchingStatic);
                if(convex)
                {
                    var stone=obj.AddComponent<MeshCollider>();
                    stone.convex=true;
                    stone.sharedMesh=mesh;
                }
                else CountrySolids(obj,part);
                if(obj.TryGetComponent<Collider>(out _))BlockWalk(obj.transform);
                string dest=$"{EnvironmentRoot}/Prefabs/{part.id}.prefab";
                var asset=PrefabUtility.SaveAsPrefabAsset(obj,dest);
                Require(asset!=null,dest);
                Record(part.id+" · Prefab",part.style+", "+part.triangles+" triangles",dest);
                return asset;
            }
            finally{Object.DestroyImmediate(obj);}
        }
        static partial void DressPractice(ArenaWorld world,Transform[] roots)
        {
            for(int i=0;i<Regions.Length;i++)
            {
                var region=Regions[i];
                var kit=Countryside(region);
                if(kit==null)continue;
                var visible=kit.parts.Where(p=>p.style!="Walk").ToArray();
                var mats=visible.Select(p=>p.style).Distinct().ToDictionary(k=>k,k=>LandscapeSurface(region,k));
                var prefabs=visible.ToDictionary(p=>p.id,p=>MakeCountryPart(p,mats[p.style]));
                var location=Group("Countryside",roots[i]);
                foreach(var slot in kit.spots)
                {
                    var obj=(GameObject)PrefabUtility.InstantiatePrefab(prefabs[slot.id],location);
                    obj.transform.SetPositionAndRotation(new Vector3(slot.x,slot.y,slot.z),Quaternion.Euler(0,slot.yaw,0));
                    obj.transform.localScale=Vector3.one*slot.size;
                    AddRelief(obj);
                }
            }
        }
    }
}

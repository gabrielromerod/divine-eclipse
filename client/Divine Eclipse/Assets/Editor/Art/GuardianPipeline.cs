using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        [Serializable] public class AnimalTake
        {
            public string clip;
            public int frames;
            public float seconds,travel,endpoint;
        }
        [Serializable] public class Guardian
        {
            public string id,region;
            public int triangles,bones,texture,materials;
            public bool boss;
            public AnimalTake[] clips;
            public string Home=>$"Assets/Art/Environment/Guardians/{region}/{id}";
            public string PrefabFile=>$"{Home}/Prefabs/DE_{id}_Guardian.prefab";
        }
        [Serializable] public class Bestiary{public Guardian[] items;}
        public static Guardian[] Wildlife()=>JsonUtility.FromJson<Bestiary>(File.ReadAllText("Assets/Editor/Art/Guardians.json")).items;

        static void ImportAnimal(Guardian info)
        {
            var name="DE_"+info.id;
            var file=info.Home+"/Models/"+name+"_Guardian.fbx";
            var imp=(ModelImporter)AssetImporter.GetAtPath(file);
            Require(imp!=null, file);
            imp.importAnimation=true;
            imp.animationType=ModelImporterAnimationType.Generic;
            imp.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
            imp.importCameras=imp.importLights=imp.addCollider=false;
            imp.importNormals=ModelImporterNormals.Import;
            imp.animationCompression=ModelImporterAnimationCompression.KeyframeReduction;
            imp.animationRotationError=.025f;
            imp.animationPositionError=.01f;
            imp.animationScaleError=.01f;
            imp.materialImportMode=ModelImporterMaterialImportMode.None;
            var takes=imp.defaultClipAnimations;
            Require(takes.Length==info.clips.Length,info.id+" expected takes, got "+takes.Length);
            foreach(var clip in takes)
            {
                clip.name=name+"_Anim_"+info.clips.Single(t=>clip.name.EndsWith("_"+t.clip)).clip;
                clip.loopTime=clip.name.EndsWith("_Idle") || clip.name.EndsWith("_Run");
                clip.loopPose=false;
                clip.lockRootRotation=clip.lockRootHeightY=clip.lockRootPositionXZ=true;
                clip.keepOriginalOrientation=clip.keepOriginalPositionY=clip.keepOriginalPositionXZ=true;
            }
            imp.clipAnimations=takes;
            if(AssetDatabase.WriteImportSettingsIfDirty(file))AssetDatabase.ImportAsset(file,ImportAssetOptions.ForceSynchronousImport);
            var tex=Texture(info.Home+"/Textures/"+name+"_Atlas.png");
            Require(tex.width==1024 && tex.height==1024,"texture size "+name);
            var mat=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=name+"_Coat"};
            mat.SetTexture("_BaseMap",tex);
            mat.SetFloat("_Smoothness",.212f);
            Folder(info.Home+"/Materials");
            mat=Save(mat,info.Home+"/Materials/"+mat.name+".mat");
            string dir=info.Home+"/Animations";
            Folder(dir);
            string path=dir+"/"+name+"_Controller.controller";
            var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(path)??AnimatorController.CreateAnimatorControllerAtPath(path);
            var sm=controller.layers[0].stateMachine;
            var clips=AssetDatabase.LoadAllAssetsAtPath(file).OfType<AnimationClip>().ToArray();
            int n=0;
            foreach(var take in info.clips)
            {
                var clip=clips.Single(c=>c.name==name+"_Anim_"+take.clip);
                Require(Mathf.Abs(clip.length-take.seconds)<.004f,clip.name+" duration "+clip.length);
                var state=sm.states.Select(v=>v.state).FirstOrDefault(s=>s.name==take.clip)??
                    sm.AddState(take.clip,new Vector3(235,80+n*60,0));
                state.motion=clip;
                if(n++==0)sm.defaultState=state;
            }
            EditorUtility.SetDirty(controller);
            Record(info.id+" · Controller",n+" states",path);
            var obj=Object.Instantiate(Load<GameObject>(file));
            try
            {
                obj.name=name+"_Guardian";
                var a=obj.GetComponent<Animator>()??obj.AddComponent<Animator>();
                a.avatar=Load<Avatar>(file);
                a.applyRootMotion=false;
                a.runtimeAnimatorController=controller;
                var skin=obj.GetComponentInChildren<SkinnedMeshRenderer>();
                skin.sharedMaterial=mat;
                skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
                skin.receiveShadows=true;
                skin.lightProbeUsage=UnityEngine.Rendering.LightProbeUsage.BlendProbes;
                FitSupport(obj,info.id,false);
                Folder(info.Home+"/Prefabs");
                Require(PrefabUtility.SaveAsPrefabAsset(obj,info.PrefabFile),info.id+" save");
                Record(info.id+" · Prefab","Built",info.PrefabFile);
            }
            finally{Object.DestroyImmediate(obj);}
        }
        public static string Guardians()
        {
            BatchReady();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach(var info in Wildlife())ImportAnimal(info);
            AssetDatabase.SaveAssets();
            return VerifyGuardians();
        }
        public static string VerifyGuardians()
        {
            var rows=new List<string>{"id,boss,triangles,materials,atlas,clip,seconds,loop,travelM,endpointMM"};
            using(var review=new Review())
            foreach(var info in Wildlife())
            {
                var obj=Object.Instantiate(Load<GameObject>(info.PrefabFile));
                try
                {
                    Layer(obj);
                    var actor=obj.GetComponent<Animator>();
                    var skin=obj.GetComponentInChildren<SkinnedMeshRenderer>();
                    int tris=(int)skin.sharedMesh.GetIndexCount(0)/3;
                    int width=skin.sharedMaterial.GetTexture("_BaseMap").width;
                    Require(tris==info.triangles && skin.sharedMaterials.Length==1 && width==1024,info.id+" mesh");
                    Require(info.boss?tris>=8000&&tris<=15000:tris>=1500&&tris<=4000,"guardian budget");
                    actor.Rebind();
                    actor.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                    foreach(var clip in info.clips)
                    {
                        bool loop=clip.clip=="Idle"||clip.clip=="Run";
                        actor.Play(clip.clip,0,0);
                        actor.Update(0);
                        var state=actor.GetCurrentAnimatorStateInfo(0);
                        Require(state.IsName(clip.clip)&&state.loop==loop,info.id+" "+clip.clip);
                        var origin=skin.bones.Select(b=>b.position+b.up*.1f).ToArray();
                        float peak=0,delta=0;
                        for(int j=1;j<clip.frames;j++)
                        {
                            actor.Update(1/30f);
                            delta=0;
                            for(int n=0;n<skin.bones.Length;n++)
                            {
                                var b=skin.bones[n];
                                delta=Mathf.Max(delta,Vector3.Distance(origin[n],b.position+b.up*.1f));
                            }
                            peak=Mathf.Max(peak,delta);
                            if(j==clip.frames/2 && (clip.clip=="Idle" || clip.clip=="Special" || clip.clip=="Attack"))
                            {
                                review.Frame(Vector3.up,Quaternion.Euler(31,151,0),.87f);
                                var shot="art/renders/Practice/Guardians/"+info.id+"_"+clip.clip+".png";
                                CapturePose(skin,review.camera,shot);
                                Record(info.id+" · "+clip.clip+" frame","Captured",shot);
                            }
                        }
                        Require(peak>.002f&&(!loop || delta<.02f),info.id+" motion "+clip.clip+" "+peak+" / "+delta);
                        rows.Add($"{info.id},{info.boss},{tris},1,{width},{clip.clip},{state.length:F4},{loop},{peak:F5},{delta*1000:F3}");
                    }
                }
                finally{Object.DestroyImmediate(obj);}
            }
            string file=ProofFolder+"Guardians.csv";
            File.WriteAllLines(Output(file),rows);
            Record("Practice · Guardians",(rows.Count-1)+" clips played",file);
            return (rows.Count-1)+" clips played on nine guardians";
        }
    }
}

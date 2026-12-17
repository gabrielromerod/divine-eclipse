using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Editor-only tools. Paths are relative to the Unity project unless marked as repository paths.
namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        public const string Root = "Assets/Art";
        public const string ArenaPath = "Assets/Scenes/Arena_MVP.unity";
        public static readonly string Repo = Path.GetFullPath(Path.Combine(Application.dataPath, "../../.."));
        public static readonly string[] Gods = {"Zeus","Ra","Amaterasu","Inti"};
        public static readonly string[] Realms = {"Greek","Egyptian","Japanese","Inca"};
        public static readonly string[] Moves = {"Idle","Run","BasicAttack","H1","H2","Ultimate","HitReact","Death","Victory","Channel"};
        public static readonly string[] Loops = {"Idle","Run","Channel"};
        public static string Character(string god) => $"{Root}/Characters/{Entry(god).realm}/{god}";
        public static string Model(string god) => $"{Character(god)}/Models/DE_{god}_Humanoid.fbx";
        public static string Prefab(string god) => $"{Character(god)}/Prefabs/DE_{god}_Champion.prefab";
        public static string RepositoryPath(string p) => Path.Combine(Repo,p);
        public static string Output(string p)
        {
            string full = RepositoryPath(p);
            Directory.CreateDirectory(Path.GetDirectoryName(full));
            return full;
        }
        public static void Record(string key,string state,string file)
        {
            var log=RepositoryPath("docs/art/PROGRESS.md");
            if (!File.Exists(log)) return; // Also supports standalone project imports.
            string prefix="| "+key+" |";
            var rows=File.ReadAllLines(log).ToList();
            int i=rows.FindIndex(s=>s.StartsWith(prefix,StringComparison.Ordinal));
            string rel=file.StartsWith("Assets/") ? "client/Divine Eclipse/"+file : file;
            Require(File.Exists(RepositoryPath(rel)),rel);
            var row=$"{prefix} {state} | [{Path.GetFileName(file)}](../../{rel.Replace(" ","%20")}) |";
            if(i>=0) {if(rows[i]==row)return;rows[i]=row;} else rows.Add(row);
            File.WriteAllLines(log+".tmp",rows);
            File.Replace(log+".tmp",log,null);
        }
        public static void Require(bool test,string message)
        {
            if (!test) throw new InvalidOperationException("Art verification failed · "+message);
        }
        public static T Load<T>(string file) where T:Object
        {
            var obj=AssetDatabase.LoadAssetAtPath<T>(file);
            Require(obj!=null,$"{typeof(T).Name} missing from {file}");
            return obj;
        }
        public static void Folder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent=Path.GetDirectoryName(path).Replace('\\','/');
            Folder(parent);
            AssetDatabase.CreateFolder(parent,Path.GetFileName(path));
        }
        public static T Save<T>(T obj,string path) where T:Object
        {
            var existing=AssetDatabase.LoadAssetAtPath<T>(path);
            if(existing==null) {AssetDatabase.CreateAsset(obj,path);return obj;}
            EditorUtility.CopySerialized(obj,existing);
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(obj);
            return existing;
        }
        public static Texture2D Texture(string file,bool sprite=false,int size=1024,bool repeat=false)
        {
            var imp=(TextureImporter)AssetImporter.GetAtPath(file);
            Require(imp!=null,file);
            imp.textureType=sprite ? TextureImporterType.Sprite : TextureImporterType.Default;
            if(sprite)imp.spriteImportMode=SpriteImportMode.Single;
            imp.maxTextureSize=size;
            imp.sRGBTexture=true;
            imp.mipmapEnabled=!sprite;
            imp.alphaIsTransparency=sprite;
            imp.wrapMode=repeat?TextureWrapMode.Repeat:TextureWrapMode.Clamp;
            imp.textureCompression=sprite?TextureImporterCompression.Uncompressed:TextureImporterCompression.CompressedHQ;
            imp.isReadable=false;
            if(AssetDatabase.WriteImportSettingsIfDirty(file))
                AssetDatabase.ImportAsset(file,ImportAssetOptions.ForceSynchronousImport);
            return Load<Texture2D>(file);
        }
        public static Material[] Surface(string folder,string name,Texture2D tex)
        {
            Folder(folder);
            return new[]{"Weave","Inlay"}.Select((part,i)=>{
                var id=$"DE_{name}_{part}";
                var mat=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=id};
                mat.SetTexture("_BaseMap",tex);
                mat.SetFloat("_Smoothness",i==0?.22f:.49f);
                mat.SetFloat("_Metallic",i==0?.015f:.38f);
                if(i==1)
                {
                    mat.EnableKeyword("_EMISSION");mat.SetTexture("_EmissionMap",tex);
                    mat.SetColor("_EmissionColor",Color.white*.26f);
                }
                return Save(mat,$"{folder}/{id}.mat");
            }).ToArray();
        }
        public static void BindMaterials(ModelImporter imp,Material[] materials)
        {
            foreach(var mat in materials)
                imp.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material),mat.name),mat);
        }
        // The first take may display an Idle pose. Get the actual T pose from the skin's inverse binds.
        static HumanDescription Skeleton(GameObject go,HumanDescription desc)
        {
            var skin=go.GetComponentInChildren<SkinnedMeshRenderer>();
            var bones=skin.bones;
            var bind=skin.sharedMesh.bindposes;
            var matrices=Enumerable.Range(0,bind.Length).ToDictionary(i=>bones[i],i=>skin.transform.localToWorldMatrix*bind[i].inverse);
            desc.skeleton=go.GetComponentsInChildren<Transform>(true).Select(t=>{
                var local=Matrix4x4.TRS(t.localPosition,t.localRotation,t.localScale);
                if(matrices.TryGetValue(t,out var world))
                    local=(matrices.TryGetValue(t.parent,out var pw)?pw.inverse:t.parent.worldToLocalMatrix)*world;
                return new SkeletonBone{name=t.name,position=local.GetColumn(3),rotation=local.rotation,scale=local.lossyScale};
            }).ToArray();
            var names=bones.Select(t=>t.name).ToArray();
            desc.human=HumanTrait.BoneName.Where(n=>names.Contains(n)).Select(n=>new HumanBone{
                humanName=n,boneName=n,limit=new HumanLimit{useDefaultValues=true}
            }).ToArray();
            Require(desc.human.Length==22,"shared skeleton must map 22 human bones");
            desc.upperArmTwist=.5f;desc.lowerArmTwist=.5f;
            desc.upperLegTwist=.5f;desc.lowerLegTwist=.5f;
            desc.armStretch=.01f;desc.legStretch=.01f;
            desc.feetSpacing=0;desc.hasTranslationDoF=false;
            return desc;
        }
        static Avatar ImportRig(string god,Material[] mats)
        {
            var file=Model(god);
            var imp=(ModelImporter)AssetImporter.GetAtPath(file);
            Require(imp!=null,file);
            var description=Skeleton(Load<GameObject>(file),imp.humanDescription);
            imp.animationType=ModelImporterAnimationType.Human;
            imp.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
            imp.humanDescription=description;
            imp.importAnimation=true;imp.importCameras=false;imp.importLights=false;
            imp.animationCompression=ModelImporterAnimationCompression.KeyframeReduction;
            // Contact, accessory curves and loop seams are measured again on
            // the imported Humanoid. Keep the reduction tolerance below 1 mm.
            imp.animationRotationError=.025f;
            imp.animationPositionError=.01f;
            imp.animationScaleError=.01f;
            imp.importNormals=ModelImporterNormals.Import;
            imp.isReadable=false;imp.optimizeGameObjects=false;
            BindMaterials(imp,mats);
            var takes=imp.defaultClipAnimations;
            Require(takes.Length==10,god+" takes");
            var jointMask=new AvatarMask();
            var model=Load<GameObject>(file);
            jointMask.AddTransformPath(model.transform,true);
            // Humanoid retargeting should not drop the two grip sockets, the
            // finger orientations or the folding cloth on a falling character.
            var accessories=new HashSet<string>{"Sign","LeftSign","GripR","GripL","CapeR","CapeL",
                "CordR","CordL","LockR","LockL","StripR","StripL","Thread"};
            for(int i=0;i<jointMask.transformCount;i++)
                jointMask.SetTransformActive(i,accessories.Contains(jointMask.GetTransformPath(i).Split('/').Last()));
            foreach(var clip in takes)
            {
                clip.maskType=ClipAnimationMaskType.CreateFromThisModel;
                clip.ConfigureClipFromMask(jointMask);
                clip.loopTime=Loops.Any(m=>clip.name.EndsWith("_"+m,StringComparison.Ordinal));
                clip.loopPose=false;
                clip.lockRootRotation=true;clip.keepOriginalOrientation=true;
                clip.lockRootHeightY=true;clip.keepOriginalPositionY=true;
                clip.lockRootPositionXZ=true;clip.keepOriginalPositionXZ=true;
            }
            Object.DestroyImmediate(jointMask);
            imp.clipAnimations=takes;
            imp.SaveAndReimport();
            var av=Load<Avatar>(file);
            Require(av.isHuman && av.isValid,god+" Humanoid avatar");
            Record(god+" · Avatar","Valid Humanoid",file);
            return av;
        }
        static AnimatorController Controller(string god)
        {
            string dir=Character(god)+"/Animations";
            Folder(dir);
            string file=$"{dir}/DE_{god}_Controller.controller";
            var clips=AssetDatabase.LoadAllAssetsAtPath(Model(god)).OfType<AnimationClip>()
                .Where(c=>c.name.StartsWith("DE_")).ToDictionary(c=>c.name);
            var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(file)
                ??AnimatorController.CreateAnimatorControllerAtPath(file);
            var sm=controller.layers[0].stateMachine;
            for(int i=0;i<Moves.Length;i++)
            {
                string id=$"DE_{god}_Anim_{Moves[i]}";
                Require(clips.ContainsKey(id) && clips[id].humanMotion,id);
                var clip=Object.Instantiate(clips[id]);clip.name=id;
                clip.hideFlags=HideFlags.None;
                string path=$"{dir}/{id}.anim";
                SetRelease(clip, Entry(god), Moves[i]);
                var asset=Save(clip,path);
                var state=sm.states.Select(s=>s.state).FirstOrDefault(s=>s.name==id)
                    ??sm.AddState(id,new Vector3(250+300*(i%2),60+75*(i/2),0));
                state.motion=asset;state.iKOnFeet=true;
                if(i==0) sm.defaultState=state;
                EditorUtility.SetDirty(state);
                Record(god+" · "+Moves[i],"Imported",path);
            }
            EditorUtility.SetDirty(sm);EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            Record(god+" · Controller","Created",file);
            return controller;
        }
        [MenuItem("Divine Eclipse/Art/Build all four champions")]
        public static void BuildChampions(){foreach(string god in Gods) BuildChampion(god);}
        public static string BuildChampion(string god)
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            string d=Character(god);
            var tex=Texture($"{d}/Textures/DE_{god}_Atlas.png");
            var mats=Surface(d+"/Materials",god,tex);
            foreach(var mat in mats) Record(mat.name,"Generated",AssetDatabase.GetAssetPath(mat));
            var avatar=ImportRig(god,mats);
            var controller=Controller(god);
            var model=Load<GameObject>(Model(god));
            var instance=Object.Instantiate(model);
            try
            {
                instance.name=$"DE_{god}_Champion";
                var a=instance.GetComponent<Animator>()??instance.AddComponent<Animator>();
                a.avatar=avatar;a.runtimeAnimatorController=controller;a.applyRootMotion=false;
                a.cullingMode=AnimatorCullingMode.CullUpdateTransforms;
                var skin=instance.GetComponentInChildren<SkinnedMeshRenderer>();
                skin.sharedMaterials=mats;skin.quality=SkinQuality.Bone2;
                skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
                skin.receiveShadows=true;
                BindReleases(instance, Entry(god));
                FitSupport(instance,god,true);
                Folder(d+"/Prefabs");
                Require(PrefabUtility.SaveAsPrefabAsset(instance,Prefab(god))!=null,Prefab(god));
                Record(god+" · Prefab","Created",Prefab(god));
            }
            finally {Object.DestroyImmediate(instance);}
            string portrait=$"{Root}/UI/Portraits/DE_{god}_Portrait.png";
            Texture(portrait,true,512);Load<Sprite>(portrait);
            AssetDatabase.SaveAssets();
            return $"{god} · {avatar.isValid} · {controller.animationClips.Length} clips";
        }
    }
}

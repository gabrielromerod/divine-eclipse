using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Visuals;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Animations;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    // Non-destructive integration check. Every test object is temporary. Never save these scenes.
    public static partial class ArtPipeline
    {
        public const string TrialPath="Assets/Scenes/SunTrial.unity";

        [Serializable] public class ActorLoad
        {
            public string god,asset,avatar,controller,spawn,render;
            public int triangles,materials,atlas,bones,releaseEvents;
            public bool human,valid,rootMotion;
            public List<string> played=new List<string>();
        }
        [Serializable] public class ImportReport
        {
            public string unity,profile,pipeline,arena,training,routes;
            public string[] buildScenes;
            public bool batch,trainingEnabled;
            public int maps,probes,environmentalDisplays,claimDisplays,boundaries,modules,materials,shaders,
                activeTriangles,portraits,icons,effects,emitters,clips,releases,missingScripts,prebaked;
            public List<ActorLoad> instances=new List<ActorLoad>();
        }

        static void CheckSprite(string asset,int pixels)
        {
            var sprite=Load<Sprite>(asset);
            Require(sprite.texture.width==pixels && sprite.texture.height==pixels && sprite.rect.width==pixels &&
                sprite.rect.height==pixels,"sprite "+asset);
        }
        static void ValidateParts(ImportReport proof)
        {
            foreach(var asset in AssetDatabase.FindAssets("t:Shader",new[]{Root,"Assets/Editor/Art","Assets/Scripts/Visuals"}))
            {
                var shader=Load<Shader>(AssetDatabase.GUIDToAssetPath(asset));
                Require(shader.isSupported && !ShaderUtil.ShaderHasError(shader),"shader "+shader.name);
                proof.shaders++;
            }
            foreach(var asset in AssetDatabase.FindAssets("t:Material",new[]{Root}))
            {
                string file=AssetDatabase.GUIDToAssetPath(asset);
                if(!file.EndsWith(".mat",StringComparison.OrdinalIgnoreCase))continue;
                var surface=Load<Material>(file);
                Require(surface.shader && surface.shader.isSupported && surface.shader.name!="Hidden/InternalErrorShader",file);
                proof.materials++;
            }
            foreach(var m in Modules())
            {
                var instance=Load<GameObject>(m.PrefabPath);
                var filter=instance.GetComponentInChildren<MeshFilter>();
                Require(filter && AssetDatabase.GetAssetPath(filter.sharedMesh)==m.File,m.id+" FBX dependency");
                var mesh=filter.sharedMesh;
                var surface=filter.GetComponent<MeshRenderer>();
                int count=Enumerable.Range(0,mesh.subMeshCount).Sum(j=>(int)mesh.GetIndexCount(j)/3);
                Require(mesh.subMeshCount==m.materials && surface.sharedMaterials.Length==m.materials &&
                    count==m.triangles && surface.sharedMaterials.All(v=>v && v.GetTexture("_BaseMap")),m.id+" imported");
                var collision=instance.GetComponentInChildren<MeshCollider>();
                Require((collision!=null)==NeedsTriangleCollision(m),m.id+" collision type");
                if(collision)
                {
                    Require(!collision.convex && collision.sharedMesh==mesh &&
                        TriangleCollision((ModelImporter)AssetImporter.GetAtPath(m.File),false),m.id+" baked collision");
                    proof.prebaked++;
                }
                if(Patina(m))Require(surface.sharedMaterial.IsKeywordEnabled("_METALLICSPECGLOSSMAP") &&
                    surface.sharedMaterial.GetTexture("_MetallicGlossMap").width==128,"finish mask "+m.id);
                proof.modules++;
            }
            foreach(var item in Abilities())
            {
                var preview=Load<GameObject>(item.Asset);
                var systems=preview.GetComponentsInChildren<ParticleSystem>(true);
                Require(systems.Length>0 && systems.All(p=>p.GetComponent<ParticleSystemRenderer>().sharedMaterial &&
                        !p.useAutoRandomSeed) && !preview.GetComponentInChildren<SkinnedMeshRenderer>(true) &&
                        !preview.GetComponentInChildren<Animator>(true),item.ID+" independent emitters");
                proof.effects++;
                proof.emitters+=systems.Length;
                CheckSprite(item.Icon,256);
                proof.icons++;
            }
            Require(proof.effects==64 && proof.icons==64,"ability inventory");
        }

        static ActorLoad ReviewInScene(ArtistEntry entry,Scene scene,Transform spawn)
        {
            var god=entry.god;
            var obj=(GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Prefab(god)),scene);
            var graph=PlayableGraph.Create("Arena test · "+god);
            try
            {
                obj.transform.SetPositionAndRotation(spawn.position,Quaternion.Euler(0,154,0));
                var anim=obj.GetComponent<Animator>();
                var skin=obj.GetComponentInChildren<SkinnedMeshRenderer>();
                var mesh=skin.sharedMesh;
                var controller=anim.runtimeAnimatorController;
                var data=new ActorLoad{
                    god=god,asset=Prefab(god),avatar=AssetDatabase.GetAssetPath(anim.avatar),
                    controller=AssetDatabase.GetAssetPath(controller),spawn=spawn.name,
                    human=anim.isHuman,valid=anim.avatar.isValid,rootMotion=anim.applyRootMotion,
                    bones=anim.avatar.humanDescription.human.Length,
                    triangles=Enumerable.Range(0,mesh.subMeshCount).Sum(i=>(int)mesh.GetIndexCount(i)/3),
                    materials=skin.sharedMaterials.Length,atlas=skin.sharedMaterial.GetTexture("_BaseMap").width};
                Require(obj.scene==scene && data.valid && data.human && !data.rootMotion && data.bones==22 &&
                    data.avatar==Model(god) && AssetDatabase.GetAssetPath(mesh)==Model(god),god+" Humanoid");
                Require(data.triangles>=8000 && data.triangles<=15000 && data.materials<=2 && data.atlas==1024 &&
                    skin.sharedMaterials.All(m=>m && m.GetTexture("_BaseMap")==skin.sharedMaterial.GetTexture("_BaseMap")),
                    god+" material and geometry limits");
                var importer=new SerializedObject(AssetImporter.GetAtPath(data.avatar));
                foreach(var k in new[]{"m_AnimationImportWarnings","m_AnimationImportErrors"})
                {
                    var value=importer.FindProperty(k);
                    if(value!=null)Require(string.IsNullOrWhiteSpace(value.stringValue),god+" "+value.stringValue);
                }
                var actor=obj.GetComponent<ChampionReleaseVisual>();
                Require((actor!=null)==(entry.release.Length>0),god+" event receiver");
                var effects=Abilities(god).OrderBy(v=>v.Index).ToArray();
                Require(controller.animationClips.Length==10 && effects.Length==4,god+" state count");
                var play=AnimatorControllerPlayable.Create(graph,controller);
                var output=AnimationPlayableOutput.Create(graph,"Body",anim);
                output.SetSourcePlayable(play);
                graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                anim.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                anim.fireEvents=true;
                graph.Play();
                graph.Evaluate(0);
                foreach(string movement in Moves)
                {
                    string id="DE_"+god+"_Anim_"+movement;
                    var clip=controller.animationClips.Single(c=>c.name==id);
                    int hash=Animator.StringToHash("Base Layer."+id);
                    Require(play.HasState(0,hash) && clip.humanMotion && clip.isLooping==Loops.Contains(movement) &&
                        (movement!="BasicAttack"||clip.length<=entry.basicLimit),id+" configuration");
                    int slot=Array.IndexOf(Casts,movement);
                    bool release=actor && slot>=0;
                    var events=AnimationUtility.GetAnimationEvents(clip);
                    Require(events.Length==(release?1:0),id+" event count");
                    play.Play(hash,0,0);
                    graph.Evaluate(0);
                    if(release)
                    {
                        int key=entry.release[slot],before=actor.ReleaseCount;
                        Require(Mathf.Abs(30*events[0].time-key)<.001f && events[0].intParameter==slot &&
                            actor.Effect(slot)==Load<GameObject>(effects[slot].Asset),id+" release frame and VFX");
                        graph.Evaluate((key-.5f)/30);
                        Require(actor.ReleaseCount==before,id+" early release");
                        graph.Evaluate(1/30f);
                        Require(actor.ReleaseCount==before+1 && actor.LastSlot==slot && actor.Instance(slot) &&
                            actor.Instance(slot).GetComponentsInChildren<ParticleSystem>().All(ps=>ps.isPlaying),id+" release");
                        graph.Evaluate(clip.length-(key+.5f)/30-.001f);
                        Require(actor.ReleaseCount==before+1,id+" repeated release");
                        data.releaseEvents++;
                    }
                    else graph.Evaluate(clip.length*.39f);
                    Require(play.GetCurrentAnimatorStateInfo(0).fullPathHash==hash &&
                        play.GetCurrentAnimatorClipInfo(0).Any(c=>c.clip==clip),id+" playback");
                    data.played.Add(clip.name);
                    if(movement=="Idle")
                    {
                        Vector3 target=spawn.position+Vector3.up*1.127f;
                        var camera=Camera.main;
                        camera.transform.SetPositionAndRotation(target-Iso*Vector3.forward*18,Iso);
                        camera.orthographicSize=1.65f;
                        Focus(camera,target);
                        data.render="art/renders/Practice/InArena/"+god+".png";
                        Capture(camera,512,512,data.render);
                        Record(god+" · In arena","Instantiated",data.render);
                    }
                }
                Require(data.releaseEvents==entry.release.Length,god+" release events");
                return data;
            }
            finally
            {
                graph.Destroy();
                Object.DestroyImmediate(obj);
            }
        }

        static void RequireScripts(Scene s,ImportReport report)
        {
            foreach(var t in InScene<Transform>(s))
                report.missingScripts+=GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
            Require(report.missingScripts==0,s.path+" missing scripts");
        }

        public static string ReviewImport()
        {
            Require(Application.isBatchMode && !Application.isPlaying && SceneManager.sceneCount==1 &&
                !SceneManager.GetActiveScene().isDirty,"use a clean batch Editor");
            var before=QualitySettings.GetQualityLevel();
            string original=SceneManager.GetActiveScene().path;
            try
            {
                QualitySettings.SetQualityLevel(Array.IndexOf(QualitySettings.names,"Mobile"),true);
                var scene=EditorSceneManager.OpenScene(ArenaPath);
                var report=new ImportReport{unity=Application.unityVersion,arena=scene.path,batch=Application.isBatchMode,
                    profile=QualitySettings.names[QualitySettings.GetQualityLevel()],
                    pipeline=GraphicsSettings.currentRenderPipeline.name,
                    buildScenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray()};
                Require(report.profile=="Mobile" && report.pipeline=="Mobile_RPAsset","mobile profile");
                ValidateParts(report);
                RequireScripts(scene,report);
                var lighting=CheckBake(scene);
                report.maps=lighting.maps.Count;report.probes=lighting.probeCount;
                CheckPractice(scene);
                report.activeTriangles=Inventory(scene).activeTriangles;
                report.routes=MeasureRoutes();
                var events=InScene<EnvironmentalEventVisual>(scene);
                var areas=InScene<CaptureAreaVisual>(scene);
                var ring=InScene<EclipseRingVisual>(scene);
                report.environmentalDisplays=events.Length;
                report.claimDisplays=areas.Length;
                report.boundaries=ring.Length;
                Require(events.Length==4 && !events.Any(v=>v.WarningVisible || v.EffectVisible) &&
                    areas.Length==5 && areas.All(v=>v.Owner<0 && v.Progress==0) &&
                    ring.Length==1 && !ring[0].Visible,"quiet display defaults");
                // Exercise each prefab at the middle start of its pantheon in a temporary load.
                foreach(var initial in InScene<Animator>(scene))initial.gameObject.SetActive(false);
                var seats=InScene<Transform>(scene).Where(v=>v.name.StartsWith("DE_Eclipse_Spawn_")).ToArray();
                Require(seats.Length==12,"spawn points");
                foreach(var hero in Roster())
                {
                    CheckSprite($"{Root}/UI/Portraits/DE_{hero.god}_Portrait.png",512);
                    report.portraits++;
                    int region=Array.IndexOf(Compass,hero.realm);
                    var instance=ReviewInScene(hero,scene,seats.Single(v=>v.name=="DE_Eclipse_Spawn_"+region+"_0"));
                    report.instances.Add(instance);
                    report.clips+=instance.played.Count;
                    report.releases+=instance.releaseEvents;
                }
                Require(report.instances.Count==16 && report.clips==160 && report.releases==48,"roster coverage");
                var trial=EditorSceneManager.OpenScene(TrialPath);
                report.training=trial.path;
                report.trainingEnabled=report.buildScenes.SequenceEqual(new[]{"Assets/Scenes/Menu.unity",TrialPath,ArenaPath});
                RequireScripts(trial,report);
                Require(report.trainingEnabled && InScene<MonoBehaviour>(trial).Any(b=>b.GetType().Name=="SunTrial") &&
                    Camera.main,"SunTrial regression");
                const string file=ProofFolder+"ImportReview.json";
                File.WriteAllText(Output(file),JsonUtility.ToJson(report,true)+"\n");
                Record("Integration · Arena and training","Validated dependencies",file);
                return $"{report.instances.Count} valid avatars, {report.clips} played clips, {report.releases} releases, "+
                    $"{report.effects} effects, {report.icons} icons, {report.modules} kit modules, "+report.training;
            }
            finally
            {
                QualitySettings.SetQualityLevel(before,true);
                EditorSceneManager.OpenScene(string.IsNullOrEmpty(original)?TrialPath:original);
            }
        }

        // Entry point for -executeMethod in the isolated import.
        public static void ValidateImport()
        {
            string result=ReviewImport();
            Debug.Log("DIVINE_ECLIPSE_IMPORT_OK "+result);
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using DivineEclipse.Arena;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        const string LightFolder=EnvironmentRoot+"/Lighting";
        const string Atmosphere="DE_Eclipse_Atmosphere";
        const string LightingFile=LightFolder+"/DE_Eclipse_Dawn.lighting";
        const string SkyFile=EnvironmentRoot+"/Materials/DE_Eclipse_Corona.mat";

        static Scene EditableArena()
        {
            var s=SceneManager.GetActiveScene();
            Require(!Application.isPlaying && SceneManager.sceneCount==1 && s.path==ArenaPath &&
                !s.isDirty && !Lightmapping.isRunning,"save and open only Arena_MVP, outside Play mode and baking");
            return s;
        }

        static void BakeSettings()
        {
            var config=AssetDatabase.LoadAssetAtPath<LightingSettings>(LightingFile);
            if(!config)
            {
                config=new LightingSettings{name="DE_Eclipse_Dawn"};
                AssetDatabase.CreateAsset(config,LightingFile);
            }
            config.bakedGI=true;
            config.mixedBakeMode=MixedLightingMode.Shadowmask;
            config.directionalityMode=LightmapsMode.NonDirectional;
            config.lightmapper=LightingSettings.Lightmapper.ProgressiveGPU;
            config.lightmapResolution=5;
            config.lightmapMaxSize=1024;
            config.lightmapPadding=3;
            config.directSampleCount=32;
            config.indirectSampleCount=64;
            config.environmentSampleCount=64;
            config.maxBounces=2;
            config.lightProbeSampleCountMultiplier=2;
            config.ao=true;
            config.aoMaxDistance=1.4f;
            config.aoExponentIndirect=1.15f;
            EditorUtility.SetDirty(config);
            Lightmapping.lightingSettings=config;
            Record("Arena · Lightmap settings","Configured",LightingFile);
        }

        // Small props, plants, leaf cards and movable objects use the surrounding light probes.
        static bool StaticSurface(Module part) =>
            part.role=="Floor" || part.role=="Low" || part.role=="Ramp" || part.role=="Terrace" ||
            part.kind=="Gate" || part.kind=="Wall" || part.kind=="Spire";

        static void SecondaryUVs()
        {
            foreach(var part in Modules().Where(StaticSurface))
            {
                var importer=(ModelImporter)AssetImporter.GetAtPath(part.File);
                if(!importer.generateSecondaryUV)
                {
                    importer.generateSecondaryUV=true;
                    importer.SaveAndReimport();
                }
                var model=Load<GameObject>(part.File);
                Require(model.GetComponentInChildren<MeshFilter>().sharedMesh.HasVertexAttribute(VertexAttribute.TexCoord1),
                    "missing lightmap UVs on "+part.id);
            }
        }
        static int PaintSurfaces(Scene scene)
        {
            var kit=Modules().ToDictionary(x=>x.id);
            int count=0;
            foreach(var ren in InScene<MeshRenderer>(scene))
            {
                var obj=PrefabUtility.GetNearestPrefabInstanceRoot(ren.gameObject);
                if(!obj || !kit.TryGetValue(obj.name,out var part))
                {
                    if(GameObjectUtility.AllStaticEditorFlagsSet(ren.gameObject,StaticEditorFlags.ContributeGI))
                    {
                        count++;
                        ren.receiveGI=ReceiveGI.Lightmaps;
                        ren.lightProbeUsage=LightProbeUsage.Off;
                        if(obj)PrefabUtility.RecordPrefabInstancePropertyModifications(ren);
                    }
                    continue;
                }
                var flags=GameObjectUtility.GetStaticEditorFlags(ren.gameObject);
                bool mapped=StaticSurface(part);
                if(mapped)count++;
                if((flags&StaticEditorFlags.BatchingStatic)!=0)flags|=StaticEditorFlags.ReflectionProbeStatic;
                flags=mapped?flags|StaticEditorFlags.ContributeGI:flags&~StaticEditorFlags.ContributeGI;
                GameObjectUtility.SetStaticEditorFlags(ren.gameObject,flags);
                ren.receiveGI=mapped?ReceiveGI.Lightmaps:ReceiveGI.LightProbes;
                ren.lightProbeUsage=mapped?LightProbeUsage.Off:LightProbeUsage.BlendProbes;
                ren.reflectionProbeUsage=part.role=="Floor"?ReflectionProbeUsage.Off:ReflectionProbeUsage.Simple;
                if(mapped)ren.scaleInLightmap=1;
                PrefabUtility.RecordPrefabInstancePropertyModifications(ren.gameObject);
                PrefabUtility.RecordPrefabInstancePropertyModifications(ren);
            }
            return count;
        }

        static void AmbientFill()
        {
            // Hold the indirect sky, horizon and ground values independent of the ortho sky framing.
            RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(.358f,.329f,.51f);
            RenderSettings.ambientEquatorColor=new Color(.33f,.266f,.461f);
            RenderSettings.ambientGroundColor=new Color(.273f,.192f,.32f);
            RenderSettings.ambientIntensity=1;
        }
        static void Corona()
        {
            var tex=Texture(EnvironmentRoot+"/Textures/DE_Eclipse_Corona.png",false,2048);
            var shader=Shader.Find("Divine Eclipse/Corona");
            Require(shader!=null && !ShaderUtil.ShaderHasError(shader),"eclipse panorama shader");
            var sky=new Material(shader){name="DE_Eclipse_Corona"};
            sky.SetTexture("_Panorama",tex);
            RenderSettings.skybox=Save(sky,SkyFile);
            AmbientFill();
            RenderSettings.defaultReflectionMode=DefaultReflectionMode.Skybox;
            RenderSettings.defaultReflectionResolution=128;
            RenderSettings.reflectionIntensity=.58f;
            RenderSettings.fog=false;
            var sun=RenderSettings.sun;
            sun.useColorTemperature=true;
            sun.colorTemperature=5060;
            sun.color=Color.white;
            sun.intensity=1.45f;
            sun.transform.rotation=Quaternion.Euler(33,26,0);
            sun.shadows=LightShadows.Soft;
            var options=sun.GetUniversalAdditionalLightData();
            options.usePipelineSettings=false;
            sun.shadowBias=.19f;
            sun.shadowNormalBias=.32f;
            sun.shadowNearPlane=.15f;
            // Keep the drum ring and spear visible at a 9.2–11.7 m ortho
            // size. The budget pipelines already use hard shadows.
            options.softShadowQuality=SoftShadowQuality.Low;
            sun.shadowStrength=.95f;
            sun.lightmapBakeType=LightmapBakeType.Mixed;
            Record("Arena · Corona skybox","Assigned",SkyFile);
        }

        static void Lamps(Transform root)
        {
            // Only the directional key is real-time. The remaining pools of light go into the bake.
            void Pool(string name,Vector3 pos,Color tint,float strength,float range)
            {
                var point=Group(name,root).gameObject.AddComponent<Light>();
                point.type=LightType.Point;
                point.lightmapBakeType=LightmapBakeType.Baked;
                point.range=range;
                point.transform.position=pos;
                point.color=tint;
                point.intensity=strength;
                point.shadows=LightShadows.Soft;
                point.shapeRadius=2.2f;
            }
            Color[] tints={new Color(.54f,.81f,1),new Color(1,.59f,.62f),new Color(.49f,1,.79f),new Color(1,.72f,.31f)};
            for(int i=0;i<4;i++)
            {
                var map=InScene<ArenaWorld>(root.gameObject.scene).Single().Map;
                Vector3 Above(string kind)
                {
                    var place=map.sites.Single(s=>s.kind==kind && s.region==i);
                    return ArenaFooting.World(place.point,place.y+9);
                }
                Pool(Compass[i]+" altar",Above("Altar"),tints[i],48,23);
                Pool(Compass[i]+" sanctuary",Above("Sanctuary"),tints[i],54,25);
            }
            Pool("Corona",new Vector3(0,9,0),new Color(.71f,.67f,1),68,24);
        }

        static int ProbeGrid(Transform root)
        {
            var group=Group("Walkable heights",root).gameObject.AddComponent<LightProbeGroup>();
            var positions=new List<Vector3>();
            void Add(Vector3 p)
            {
                if(!NavMesh.SamplePosition(p,out var hit,2.2f,NavMesh.AllAreas))return;
                if(positions.Any(v=>Vector3.Distance(v,hit.position+Vector3.up*.45f)<1))return;
                positions.Add(hit.position+Vector3.up*.45f);
                positions.Add(hit.position+Vector3.up*3.15f);
            }
            for(int z=-77;z<=77;z+=7)
                for(int x=-77;x<=77;x+=7)
                    if(ArenaFooting.At(new GroundPoint(x,z),out var floor))Add(floor);
            foreach(var site in InScene<ArenaWorld>(root.gameObject.scene).Single().Map.sites)
                Add(ArenaFooting.World(site.point,site.y));
            group.probePositions=positions.ToArray();
            var probe=Group("Dawn reflection",root).gameObject.AddComponent<ReflectionProbe>();
            probe.mode=ReflectionProbeMode.Baked;
            probe.transform.localPosition=new Vector3(0,4,0);
            probe.size=new Vector3(166,35,166);
            probe.resolution=128;
            probe.clearFlags=ReflectionProbeClearFlags.Skybox;
            probe.farClipPlane=125;
            probe.boxProjection=false;
            return positions.Count;
        }

        static T Override<T>(VolumeProfile asset) where T:VolumeComponent
        {
            if(!asset.TryGet<T>(out var item))
            {
                item=asset.Add<T>();
                item.name=typeof(T).Name;
                AssetDatabase.AddObjectToAsset(item,asset);
            }
            EditorUtility.SetDirty(item);
            return item;
        }

        static void Grade(Transform root,int region)
        {
            bool global=region<0;
            string name="DE_"+(global?"Eclipse":Compass[region])+"_Dawn";
            var volume=Group(name,root).gameObject.AddComponent<Volume>();
            var file=$"{LightFolder}/{name}.asset";
            var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(file);
            if(!profile)
            {
                profile=ScriptableObject.CreateInstance<VolumeProfile>();
                profile.name=name;
                AssetDatabase.CreateAsset(profile,file);
            }
            volume.isGlobal=global;
            volume.sharedProfile=profile;
            volume.priority=global?10:20;
            if(global)
            {
                Override<Tonemapping>(profile).mode.Override(TonemappingMode.Neutral);
                var color=Override<ColorAdjustments>(profile);
                color.contrast.Override(6);
                color.postExposure.Override(.16f);
                color.saturation.Override(4);
                Override<Vignette>(profile).intensity.Override(.139f);
                // Avoid running a full-screen bloom pass at the Mobile quality setting.
                Override<Bloom>(profile).intensity.Override(0);
            }
            else
            {
                volume.transform.localRotation=Quaternion.Euler(0,region*90,0);
                volume.blendDistance=4;
                // Adjacent trigger strips approximate the widening wedge without touching NavMesh.
                for(int j=0;j<8;j++)
                {
                    float z=22+8*j;
                    Solid(volume.gameObject,new Vector3(0,2,z),new Vector3(2*(z-3),20,8)).isTrigger=true;
                }
                var balance=Override<WhiteBalance>(profile);
                balance.temperature.Override(new[]{-12f,5f,-6f,15f}[region]);
                balance.tint.Override(new[]{-3f,10f,-10f,1f}[region]);
            }
            EditorUtility.SetDirty(profile);
            Record("Arena · "+name+" volume","Assigned",file);
        }

        static void AtmosphereCamera(Camera cam)
        {
            cam.clearFlags=CameraClearFlags.Skybox;
            cam.allowHDR=true;
            var urp=cam.GetUniversalAdditionalCameraData();
            urp.renderPostProcessing=true;
            urp.volumeLayerMask=1;
            var focus=cam.transform.Find("Ground focus");
            if(!focus)focus=Group("Ground focus",cam.transform);
            focus.localPosition=Vector3.forward*29.56f;
            urp.volumeTrigger=focus;
        }
        internal static void Focus(Camera cam,Vector3 at)
        {
            var data=cam.GetComponent<UniversalAdditionalCameraData>();
            if(data && data.volumeTrigger)data.volumeTrigger.position=at;
        }
        public static string PrepareLighting()
        {
            var s=EditableArena();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Folder(LightFolder);
            SecondaryUVs();
            var oldRoot=s.GetRootGameObjects().FirstOrDefault(g=>g.name==Atmosphere);
            if(oldRoot)Object.DestroyImmediate(oldRoot);
            var root=Group(Atmosphere);
            Corona();
            BakeSettings();
            var mapped=PaintSurfaces(s);
            foreach(var r in InScene<MeshRenderer>(s))
            {
                if(!GameObjectUtility.AllStaticEditorFlagsSet(r.gameObject,StaticEditorFlags.ContributeGI))continue;
                Require(r.GetComponent<MeshFilter>().sharedMesh.HasVertexAttribute(VertexAttribute.TexCoord1),
                    "Missing lightmap UVs "+r.name);
                r.shadowCastingMode=ShadowCastingMode.On;
                if(PrefabUtility.IsPartOfPrefabInstance(r))PrefabUtility.RecordPrefabInstancePropertyModifications(r);
            }
            Lamps(root);
            int probes=ProbeGrid(root);
            Require(probes>400 && mapped>200,"lightmap receivers and probe positions");
            for(int i=-1;i<4;i++)Grade(root,i);
            AtmosphereCamera(Camera.main);
            DynamicGI.UpdateEnvironment();
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(s);
            Require(EditorSceneManager.SaveScene(s),"lighting preparation");
            Record("Arena · Lighting","Ready to bake",ArenaPath);
            return $"{mapped} lightmap receivers and {probes} probe positions";
        }

        public static string BakeLighting()
        {
            var s=EditableArena();
            Require(AssetDatabase.GetAssetPath(Lightmapping.lightingSettings)==LightingFile,"prepare lighting first");
            Require(InScene<Light>(s).Count(l=>l.lightmapBakeType==LightmapBakeType.Baked)==9,"baked pools");
            AmbientFill();
            DynamicGI.UpdateEnvironment();
            EditorSceneManager.MarkSceneDirty(s);
            Require(EditorSceneManager.SaveScene(s),"save sky before baking");
            var watch=System.Diagnostics.Stopwatch.StartNew();
            Require(Lightmapping.Bake(),"Unity rejected the bake");
            var data=AssetDatabase.GetAssetPath(Lightmapping.lightingDataAsset);
            var n=LightmapSettings.lightmaps.Length;
            Require(n>0 && File.Exists(data),"saved lighting data");
            Require(LightmapSettings.lightmaps.Any(m=>m.shadowMask),"no baked sun mask");
            // The baked mask already contains each static shadow. Keep dynamic
            // geometry in the real-time caster pass, including animated trees.
            foreach(var r in InScene<MeshRenderer>(s))
            {
                if(!GameObjectUtility.AllStaticEditorFlagsSet(r.gameObject,StaticEditorFlags.ContributeGI))continue;
                r.shadowCastingMode=ShadowCastingMode.Off;
                if(PrefabUtility.IsPartOfPrefabInstance(r))PrefabUtility.RecordPrefabInstancePropertyModifications(r);
            }
            EditorSceneManager.MarkSceneDirty(s);
            AssetDatabase.SaveAssets();
            Require(EditorSceneManager.SaveScene(s),"save after lighting");
            Record("Arena · Lighting","Baked",data);
            return $"{n} maps and {LightmapSettings.lightProbes.count} probes in {watch.Elapsed.TotalSeconds:F2} s · {data}";
        }
    }
}

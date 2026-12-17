using System;
using System.Linq;
using DivineEclipse.Menu;
using UnityEditor;
using UnityEngine;
using UnityEngine.Timeline;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace DivineEclipse.Tools
{
    // Rebuilds the prologue lens and Timeline. Clip durations follow
    // the imported takes. Camera cuts land on beats in the original score.
    public static class PrologueCut
    {
        public const string Path="Assets/Resources/Journey/TheFirstEclipse.playable";
        const string Profile="Assets/Resources/Journey/PrologueLens.asset";
        public static void AssembleLens()
        {
            var treatment=AssetDatabase.LoadAssetAtPath<VolumeProfile>(Profile);
            if(!treatment)
            {
                treatment=ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(treatment,Profile);
            }
            else
            {
                foreach(var item in treatment.components)UnityEngine.Object.DestroyImmediate(item,true);
                treatment.components.Clear();
            }
            var color=treatment.Add<ColorAdjustments>();
            color.contrast.Override(14);color.saturation.Override(-9);
            var falloff=treatment.Add<Vignette>();
            falloff.intensity.Override(.365f);
            falloff.smoothness.Override(.48f);
            falloff.color.Override(new Color(.038f,.014f,.10f));
            var bloom=treatment.Add<Bloom>();
            bloom.threshold.Override(.85f);bloom.intensity.Override(.29f);
            bloom.scatter.Override(.61f);
            var focus=treatment.Add<DepthOfField>();
            focus.mode.Override(DepthOfFieldMode.Gaussian);
            focus.gaussianMaxRadius.Override(1.48f);
            focus.highQualitySampling.Override(true);
            foreach(var effect in treatment.components)
            {
                effect.name=effect.GetType().Name;
                effect.hideFlags=HideFlags.HideInHierarchy|HideFlags.HideInInspector;
                AssetDatabase.AddObjectToAsset(effect,treatment);
                EditorUtility.SetDirty(effect);
            }
            EditorUtility.SetDirty(treatment);
            AssetDatabase.SaveAssets();
        }
        public static void ValidateLens()
        {
            var lens=AssetDatabase.LoadAssetAtPath<VolumeProfile>(Profile);
            if(!lens || !lens.Has<Bloom>() || !lens.Has<ColorAdjustments>() || !lens.Has<Vignette>()
                || !lens.TryGet<DepthOfField>(out var focus) || focus.mode.value!=DepthOfFieldMode.Gaussian)
                throw new InvalidOperationException("Rebuild the prologue lens with PrologueCut.AssembleLens()");
            if(!focus.IsActive())
                throw new InvalidOperationException("Build with a graphics device so URP retains Gaussian depth of field.");
        }

        [MenuItem("Divine Eclipse/Journey/Assemble prologue")]
        public static void Assemble()
        {
            AssetDatabase.Refresh();
            AssembleLens();
            var asset=AssetDatabase.LoadAssetAtPath<TimelineAsset>(Path);
            if(!asset)
            {
                asset=ScriptableObject.CreateInstance<TimelineAsset>();
                AssetDatabase.CreateAsset(asset,Path);
            }
            else foreach(var old in asset.GetRootTracks().ToArray())asset.DeleteTrack(old);
            asset.editorSettings.frameRate=24;
            var camera=asset.CreateTrack<PrologueTrack>("Photography and performance");
            var narration=asset.CreateTrack<PrologueTrack>("Narrator and English captions");
            var accents=asset.CreateTrack<PrologueTrack>("Orchestral accents");
            void Set(PrologueTrack lane,CueKind kind,string key,double start,double duration,float gain=1,AudioClip take=null)
            {
                var clip=lane.CreateClip<PrologueClip>();
                clip.start=start;clip.duration=duration;clip.displayName=key;
                var cue=(PrologueClip)clip.asset;
                cue.name=key;cue.kind=kind;cue.key=key;cue.gain=gain;cue.recording=take;
                EditorUtility.SetDirty(cue);
            }
            void Shot(double start,double length,string key)=>Set(camera,CueKind.Camera,key,start,length);
            void Fx(double start,string key,float gain)=>Set(accents,CueKind.Accent,key,start,.42,gain);
            void Voice(double start,string key)
            {
                var clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Resources/Journey/Audio/intro/"+key+".wav");
                if(!clip||!Arena.Words.Has("voice.intro."+key))throw new InvalidOperationException("Missing take "+key);
                Set(narration,CueKind.Voice,key,start,clip.length,1,clip);
            }
            Shot(0,5,"Penumbra");Shot(5,5,"Confluence");
            Voice(1.25,"shadow");Voice(5.625,"cross");Fx(4.85,"Impact",.38f);
            string[] lands={"Olympus","Egypt","Japan","Andes"};
            string[] names={"zeus","ra","amaterasu","inti"};
            for(int i=0;i<4;i++)
            {
                int bar=10+i*10;
                Shot(bar,2.5,"Realm"+i);
                Shot(bar+2.5,3.75,"Council"+i);
                Shot(bar+6.25,3.75,"Chosen"+i);
                Voice(bar+.25,lands[i].ToLowerInvariant());
                Voice(bar+5,names[i]);Fx(bar+7.8,i==0?"Impact":"Cast",i==0?.57f:.32f);
            }
            for(int i=0;i<4;i++)
            {
                Shot(50+i*1.25,1.25,"Power"+i);
                Fx(50.3+i*1.25,"Chime",.17f+i*.045f);
            }
            Voice(50.35,"gift");
            Shot(55,5,"FourRoads");Voice(55.45,"roads");Fx(57.45,"Rise",.45f);
            for(int i=0;i<4;i++)Shot(60+i*2.5,2.5,"Journey"+new[]{3,1,2,0}[i]);
            Voice(61.625,"race");Voice(67,"center");
            Shot(70,2.5,"Approach");Fx(69.95,"Impact",.52f);
            Voice(70.45,"last");
            Shot(72.5,2.5,"LastStand");Fx(73.55,"Cast",.55f);
            Shot(75,5,"Seal");Fx(75.05,"Rise",.68f);Voice(76,"call");
            foreach(var lane in asset.GetRootTracks())
            {
                double until=0;
                foreach(var cut in lane.GetClips().OrderBy(x=>x.start))
                {
                    if(cut.start<until-.0001||cut.end>80.0001)throw new InvalidOperationException("Overlapping "+cut.displayName);
                    until=cut.end;
                }
                EditorUtility.SetDirty(lane);
            }
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            Debug.Log($"The First Eclipse · {asset.duration:F2} s · {camera.GetClips().Count()} shots · {narration.GetClips().Count()} lines");
        }
    }
}

using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace DivineEclipse.Art
{
    // Invoked only by -executeMethod in an isolated checkout. Build one scene at
    // a time so a missing dependency in one can't be supplied by the other.
    public static class PracticeRegression
    {
        [Serializable] sealed class Result
        {
            public string engine,platform,scene,app,result,executableSHA256;
            public int errors,warnings;
            public long bytes;
            public double seconds;
            public bool unchangedSceneList;
            public string[] packedScenes;
            public int environmentMeshes,championMeshes,guardianMeshes,abilityIcons;
        }
        public static void Arena()=>Build(ArtPipeline.ArenaPath,"Arena");
        public static void Training()=>Build(ArtPipeline.TrialPath,"Training");
        static void Build(string scene,string label)
        {
            ArtPipeline.Require(Application.isBatchMode && !Application.isPlaying,"Use the batch Editor");
            var before=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
            ArtPipeline.Require(before.SequenceEqual(new[]{"Assets/Scenes/Menu.unity",ArtPipeline.TrialPath,ArtPipeline.ArenaPath}),"unexpected default scene list");
            string app="Build/Practice"+label+"/Divine Eclipse.app";
            ArtPipeline.Require(!Directory.Exists(app),"Preserve the previous build at "+app);
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=new[]{scene},locationPathName=app,target=BuildTarget.StandaloneOSX,
                options=BuildOptions.DetailedBuildReport
            });
            var s=report.summary;
            var result=new Result {
                engine=Application.unityVersion,platform=s.platform.ToString(),scene=scene,
                app=app,result=s.result.ToString(),bytes=(long)s.totalSize,seconds=s.totalTime.TotalSeconds,
                errors=s.totalErrors,warnings=s.totalWarnings,
                unchangedSceneList=before.SequenceEqual(EditorBuildSettings.scenes.Where(v=>v.enabled).Select(v=>v.path))
            };
            var packed=report.packedAssets.SelectMany(p=>p.contents)
                .Select(a=>a.sourceAssetPath).Where(path=>!string.IsNullOrEmpty(path))
                .Distinct().OrderBy(path=>path).ToArray();
            int Count(string folder,string extension)=>packed.Count(p=>p.StartsWith("Assets/Art/"+folder+"/",StringComparison.Ordinal)
                && p.EndsWith(extension,StringComparison.OrdinalIgnoreCase));
            result.packedScenes=packed.Where(p=>p.StartsWith("Assets/Scenes/")&&p.EndsWith(".unity")).ToArray();
            result.environmentMeshes=Count("Environment/Arena",".fbx");
            result.championMeshes=Count("Characters",".fbx");
            result.guardianMeshes=Count("Environment/Guardians",".fbx");
            result.abilityIcons=Count("UI/AbilityIcons",".png");
            var bin=Path.Combine(app,"Contents","MacOS");
            if(Directory.Exists(bin))
            {
                var path=Directory.GetFiles(bin).Single();
                using(var sha=SHA256.Create())
                using(var input=File.OpenRead(path))
                    result.executableSHA256=BitConverter.ToString(sha.ComputeHash(input)).Replace("-","").ToLowerInvariant();
            }
            var file=ArtPipeline.Output(ArtPipeline.ProofFolder+label+"Build.json");
            File.WriteAllText(file,JsonUtility.ToJson(result,true)+"\n");
            ArtPipeline.Require(s.result==BuildResult.Succeeded && s.totalErrors==0 && result.unchangedSceneList &&
                result.packedScenes.SequenceEqual(new[]{scene}) &&
                result.bytes>0 && !string.IsNullOrEmpty(result.executableSHA256),"Mac regression failed for "+scene);
            if(scene==ArtPipeline.ArenaPath)
                ArtPipeline.Require(result.championMeshes==16 && result.guardianMeshes==9 &&
                    result.abilityIcons==64 && result.environmentMeshes>0,"missing player dependencies");
            Debug.Log("DIVINE_ECLIPSE_BUILD_OK "+label+" "+result.bytes+" bytes");
        }
    }
}

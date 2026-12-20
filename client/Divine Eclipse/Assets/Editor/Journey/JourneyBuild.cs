using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DivineEclipse.Tools
{
    // Invoke from -batchmode -quit. Use a separate clean project copy for the
    // Web target to keep the development Editor on its existing platform.
    public static class JourneyBuild
    {
        static string Proof=>Environment.GetEnvironmentVariable("DE_BUILD_PROOF")??"../../art/evidence/ui/";
        [Serializable] sealed class Result
        {
            public string engine,platform,artifact,result,sha256;
            public string[] scenes;
            public int errors,warnings;
            public long bytes;
            public double seconds;
            public bool mockDefault;
        }
        public static void Mac()=>Build(BuildTarget.StandaloneOSX,"mac","Build/Journey/Divine Eclipse.app");
        public static void Web()=>Build(BuildTarget.WebGL,"web","Build/JourneyWeb");
        public static void Android()
        {
            // Unity's transport switch has no per-host support. The Android manifest
            // and ServerAddress restrict cleartext connections to local USB testing.
            var previous=PlayerSettings.insecureHttpOption;
            try
            {
                PlayerSettings.insecureHttpOption=InsecureHttpOption.AlwaysAllowed;
                Build(BuildTarget.Android,"android","Build/DivineEclipse.apk");
            }
            finally{PlayerSettings.insecureHttpOption=previous;}
        }
        public static void IPhone()=>Build(BuildTarget.iOS,"iphone","Build/iOS");
        public static void VerifyRestarts()=>Debug.Log(RelaunchProof.Verify());
        static void Build(BuildTarget target,string key,string destination)
        {
            if(!Application.isBatchMode||Application.isPlaying||target!=EditorUserBuildSettings.activeBuildTarget)
                throw new InvalidOperationException("Use batch mode with the matching build target");
            Directory.CreateDirectory(Proof);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            DivineEclipse.Art.ArtPipeline.ValidatePlayerPresets();
            PrologueCut.ValidateLens();
            string[] expected={"Assets/Scenes/Menu.unity","Assets/Scenes/SunTrial.unity","Assets/Scenes/Arena_MVP.unity"};
            var paths=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
            if(!expected.SequenceEqual(paths))throw new InvalidDataException("Unexpected player scene order");
            foreach(string path in expected.Reverse())
            {
                var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
                if(!scene.IsValid()||!scene.isLoaded||scene.rootCount==0)
                    throw new InvalidDataException("Could not open "+path);
                foreach(var root in scene.GetRootGameObjects())
                foreach(var element in root.GetComponentsInChildren<Transform>(true))
                    if(GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(element.gameObject)>0)
                        throw new InvalidDataException(path+" contains a missing script on "+element.name);
            }
            var config=Resources.Load<DivineEclipse.Experience.GameSettings>("Journey/GameSettings");
            if(!config||config.backend!=DivineEclipse.Experience.Adapter.Mock)
                throw new InvalidOperationException("Mock must be the default adapter");
            if(Environment.GetCommandLineArgs().Contains("-verifyRestarts"))VerifyRestarts();
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                target=target,scenes=paths,locationPathName=destination,
                options=BuildOptions.DetailedBuildReport |
                    (target==BuildTarget.Android&&Environment.GetCommandLineArgs().Contains("-blitzDebug")
                        ?BuildOptions.Development:BuildOptions.None)
            });
            var summary=report.summary;
            var result=new Result{
                engine=Application.unityVersion,platform=summary.platform.ToString(),artifact=destination,
                result=summary.result.ToString(),scenes=paths,errors=summary.totalErrors,warnings=summary.totalWarnings,
                bytes=checked((long)summary.totalSize),seconds=summary.totalTime.TotalSeconds,mockDefault=true
            };
            if(summary.result==BuildResult.Succeeded&&summary.totalErrors==0)
            {
                var binary=target switch
                {
                    BuildTarget.Android=>destination,
                    BuildTarget.iOS=>Path.Combine(destination,"Unity-iPhone.xcodeproj/project.pbxproj"),
                    BuildTarget.StandaloneOSX=>Directory.GetFiles(destination+"/Contents/MacOS")
                        .OrderByDescending(f=>new FileInfo(f).Length).First(),
                    _=>Directory.GetFiles(destination+"/Build","*.wasm*").OrderByDescending(f=>new FileInfo(f).Length).First()
                };
                using var hasher=SHA256.Create();
                using var stream=File.OpenRead(binary);
                result.sha256=BitConverter.ToString(hasher.ComputeHash(stream)).Replace("-","").ToLowerInvariant();
                File.WriteAllText(Path.Combine(Proof,key+"-build.json"),JsonUtility.ToJson(result,true)+"\n");
            }
            else throw new InvalidOperationException(JsonUtility.ToJson(result));
            Debug.Log("Journey build passed "+key);
        }
    }
}

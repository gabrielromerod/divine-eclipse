using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using DivineEclipse.Chain.Diagnostics;

namespace DivineEclipse.EditorTools
{
    /// <summary>
    /// TEST TOOL. Builds Builds/PhantomCheck.apk from a temporary scene holding only PhantomCheck,
    /// then restores the open scene and the settings it touched. The game's build list is never changed.
    /// </summary>
    public static class PhantomCheckBuilder
    {
        const string TempScene = "Assets/_PhantomCheckTemp.unity";
        const string Output = "Builds/PhantomCheck.apk";

        /// <summary>Builds the real game (the build list as it is) as a Development APK to test Phantom in it.</summary>
        [MenuItem("Divine Eclipse/Build Game APK (test)")]
        public static void BuildGame()
        {
            bool previousDev = EditorUserBuildSettings.development;
            bool previousBundle = EditorUserBuildSettings.buildAppBundle;
            try
            {
                EditorUserBuildSettings.development = true;
                EditorUserBuildSettings.buildAppBundle = false;
                var scenes = System.Array.ConvertAll(System.Array.FindAll(EditorBuildSettings.scenes, s => s.enabled), s => s.path);
                Directory.CreateDirectory("Builds");
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = "Builds/DivineEclipse.apk",
                    target = BuildTarget.Android,
                    options = BuildOptions.Development,
                });
                Debug.Log("[PhantomCheck] game build " + report.summary.result + " -> Builds/DivineEclipse.apk");
            }
            finally
            {
                EditorUserBuildSettings.development = previousDev;
                EditorUserBuildSettings.buildAppBundle = previousBundle;
            }
        }

        [MenuItem("Divine Eclipse/Build Phantom Check APK")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string previousScene = EditorSceneManager.GetActiveScene().path;
            var previousList = EditorBuildSettings.scenes;
            bool previousDev = EditorUserBuildSettings.development;
            bool previousBundle = EditorUserBuildSettings.buildAppBundle;
            try
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var camera = new GameObject("Camera", typeof(Camera)).GetComponent<Camera>();
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.08f, 0.08f, 0.12f);
                new GameObject("PhantomCheck", typeof(PhantomCheck));
                EditorSceneManager.SaveScene(scene, TempScene);

                EditorUserBuildSettings.development = true;
                EditorUserBuildSettings.buildAppBundle = false;
                Directory.CreateDirectory("Builds");
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { TempScene },
                    locationPathName = Output,
                    target = BuildTarget.Android,
                    options = BuildOptions.Development,
                });
                Debug.Log("[PhantomCheck] build " + report.summary.result + ", " + report.summary.totalSize + " bytes -> " + Output);
            }
            finally
            {
                EditorUserBuildSettings.development = previousDev;
                EditorUserBuildSettings.buildAppBundle = previousBundle;
                EditorBuildSettings.scenes = previousList;
                if (!string.IsNullOrEmpty(previousScene)) EditorSceneManager.OpenScene(previousScene);
                else EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                AssetDatabase.DeleteAsset(TempScene);
            }
        }
    }
}

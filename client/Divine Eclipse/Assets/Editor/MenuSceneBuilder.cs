using DivineEclipse.Menu;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace DivineEclipse.Tools
{
    /// <summary>Creates the Menu scene and makes it the first scene of the build.</summary>
    public static class MenuSceneBuilder
    {
        const string Path = "Assets/Scenes/Menu.unity";

        [MenuItem("Divine Eclipse/Build menu scene")]
        public static void Build()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camera = new GameObject("Camera", typeof(Camera));
            camera.GetComponent<Camera>().backgroundColor = new Color(.08f, .07f, .06f);
            camera.GetComponent<Camera>().clearFlags = CameraClearFlags.SolidColor;
            camera.tag = "MainCamera";

            var menu = new GameObject("Menu", typeof(UIDocument), typeof(MenuController));
            menu.GetComponent<UIDocument>().panelSettings =
                AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/Settings/TrainingPanel.asset");

            EditorSceneManager.SaveScene(scene, Path);
            PutFirstInBuild();
            AssetDatabase.SaveAssets();
        }

        static void PutFirstInBuild()
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(Path, true) };
            foreach (var existing in EditorBuildSettings.scenes)
                if (existing.path != Path) scenes.Add(existing);
            const string arena = "Assets/Scenes/Arena_MVP.unity";
            if (!scenes.Exists(s => s.path == arena)) scenes.Add(new EditorBuildSettingsScene(arena, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}

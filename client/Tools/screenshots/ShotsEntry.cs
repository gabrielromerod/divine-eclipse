using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ShotsEntry
{
    public static void Run()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Menu.unity");
        new GameObject("ShotRunner").AddComponent<ShotRunner>();
        EditorApplication.isPlaying = true;
    }
}

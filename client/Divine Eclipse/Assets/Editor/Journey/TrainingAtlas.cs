using System;
using System.IO;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DivineEclipse.Tools
{
    // Match the ground-space projection in JourneySurface.TrainingMap. No
    // minimap proxy meshes, screenshots of older levels or hand-drawn roads.
    public static class TrainingAtlas
    {
        const string ScenePath="Assets/Scenes/Arena_MVP.unity";
        const string TexturePath="Assets/Resources/Journey/TrainingAtlas.png";

        [MenuItem("Divine Eclipse/Journey/Photograph training atlas")]
        public static void Capture()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetSceneByPath(ScenePath).isLoaded)
                throw new InvalidOperationException("Open Menu in Edit mode before photographing Arena_MVP.");
            var previous=SceneManager.GetActiveScene();
            var scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
            try
            {
                SceneManager.SetActiveScene(scene);
                var roots=scene.GetRootGameObjects();
                var map=roots.SelectMany(o=>o.GetComponentsInChildren<ArenaWorld>()).Single().Map;
                var cam=roots.SelectMany(o=>o.GetComponentsInChildren<Camera>()).Single(c=>c.CompareTag("MainCamera"));
                cam.orthographic=true;
                cam.orthographicSize=map.halfSize;
                cam.transform.SetPositionAndRotation(Vector3.up*164,Quaternion.Euler(90,0,0));
                cam.farClipPlane=460;
                var image=ArtPipeline.Read(cam,1024,1024);
                try { File.WriteAllBytes(TexturePath,image.EncodeToPNG()); }
                finally { UnityEngine.Object.DestroyImmediate(image); }
                Debug.Log($"Training atlas in {TexturePath}, {2*map.halfSize} m, {map.roads.Length} trails.");
            }
            finally
            {
                SceneManager.SetActiveScene(previous);
                EditorSceneManager.CloseScene(scene,true);
            }
            AssetDatabase.ImportAsset(TexturePath,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(TexturePath);
            importer.wrapMode=TextureWrapMode.Clamp;
            importer.mipmapEnabled=true;
            importer.isReadable=false;
            importer.alphaSource=TextureImporterAlphaSource.None;
            importer.SaveAndReimport();
        }
    }
}

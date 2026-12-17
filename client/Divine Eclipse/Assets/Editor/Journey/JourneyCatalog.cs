using System.Linq;
using DivineEclipse.Experience;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Tools
{
    public static class JourneyCatalog
    {
        const string Output="Assets/Resources/Journey/";
        static T Source<T>(string path)where T:Object=>AssetDatabase.LoadAssetAtPath<T>("Assets/Journey/"+path);
        static T Load<T>(string file)where T:ScriptableObject
        {
            var obj=AssetDatabase.LoadAssetAtPath<T>(Output+file+".asset");
            if(obj)return obj;
            obj=ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(obj,Output+file+".asset");
            return obj;
        }
        [MenuItem("Divine Eclipse/Journey/Rebuild catalog")]
        public static void Build()
        {
            AssetDatabase.Refresh();
            var settings=Load<GameSettings>("GameSettings");
            settings.pipelines=new[]{"Mobile","Web","Desktop"}.Select(id=>
                AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.RenderPipelineAsset>("Assets/Settings/"+id+"_RPAsset.asset")).ToArray();
            EditorUtility.SetDirty(settings);
            var art=Load<JourneyAssets>("Art");
            art.shell=Source<VisualTreeAsset>("Shell.uxml");
            art.styles=Source<StyleSheet>("Journey.uss");
            art.display=Source<Font>("Fonts/Cinzel.ttf");
            art.body=Source<Font>("Fonts/Lato-Regular.ttf");
            art.bold=Source<Font>("Fonts/Lato-Bold.ttf");
            art.licenses=new[]{Source<TextAsset>("Fonts/cinzel-OFL.txt"),Source<TextAsset>("Fonts/lato-OFL.txt"),Source<TextAsset>("Fonts/Kokoro-Apache.txt"),Source<TextAsset>("Fonts/Game-MIT.txt")};
            var roots=new[]{"Assets/Journey/Graphics","Assets/Art/UI/Portraits","Assets/Art/UI/AbilityIcons"};
            art.images=AssetDatabase.FindAssets("t:Texture2D",roots)
                .Select(AssetDatabase.GUIDToAssetPath).OrderBy(p=>p,System.StringComparer.Ordinal)
                .Select(AssetDatabase.LoadAssetAtPath<Texture2D>).Where(t=>t!=null).ToArray();
            EditorUtility.SetDirty(art);
            AssetDatabase.SaveAssets();
            Debug.Log("Journey art catalog: "+art.images.Length+" images");
        }
    }
}

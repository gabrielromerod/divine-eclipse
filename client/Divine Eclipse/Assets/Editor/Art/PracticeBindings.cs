using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Arena.UI;
using DivineEclipse.Visuals;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        static partial void BindPractice(ArenaWorld world)
        {
            var scene=world.gameObject.scene;
            var name="DE_Eclipse_Practice";
            var obj=scene.GetRootGameObjects().FirstOrDefault(g=>g.name==name)??new GameObject(name);
            T Get<T>() where T:Component=>obj.TryGetComponent<T>(out var component)?component:obj.AddComponent<T>();
            var panel=Get<PanelRenderer>();
            var fields=new SerializedObject(panel);
            fields.FindProperty("m_PanelSettings").objectReferenceValue=Load<PanelSettings>("Assets/Settings/TrainingPanel.asset");
            fields.FindProperty("sourceAsset").objectReferenceValue=Load<VisualTreeAsset>(PracticeUI);
            fields.ApplyModifiedPropertiesWithoutUndo();
            var hud=Get<PracticeHud>();
            hud.catalog=AssetDatabase.LoadAssetAtPath<PracticeCatalog>(CatalogPath)??PrepareCatalog();
            var view=Get<PracticeView>();
            view.hud=hud;view.world=world;
            view.floorTiles=ContactTiles(world);
            view.templeRoof=InScene<MeshRenderer>(scene).SingleOrDefault(r=>r.name=="DE_Greek_Acropolis");
            view.lens=InScene<Camera>(scene).Single(c=>c.CompareTag("MainCamera"));
            var events=InScene<EnvironmentalEventVisual>(scene);
            // Visuals are installed after the layout and light bake. Bind them on that pass.
            if(events.Length>0)
            {
                view.boundary=InScene<EclipseRingVisual>(scene).Single();
                view.weather=Compass.Select(id=>events.Single(e=>e.name.StartsWith("DE_"+id+"_"))).ToArray();
                view.objectives=InScene<CaptureAreaVisual>(scene);
                Require(view.objectives.Length==5,"practice dials");
            }
            EditorUtility.SetDirty(hud);
            EditorUtility.SetDirty(view);
        }
        [MenuItem("Divine Eclipse/Practice/Bind current arena")]
        static void BindCurrent()=>Debug.Log(InstallPractice());
        public static string InstallPractice()
        {
            var s=EditableArena();
            Require(InScene<EnvironmentalEventVisual>(s).Length==4,"install the arena visuals first");
            BindPractice(InScene<ArenaWorld>(s).Single());
            EditorSceneManager.MarkSceneDirty(s);
            Require(EditorSceneManager.SaveScene(s),"save local practice");
            Record("Practice · Scene","Bound camera, controls, world, weather and roster",ArenaPath);
            return "Practice installed";
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        [Serializable] public class Placement
        {
            public string hierarchy,asset,kind;
            public Vector3 pivot,euler,scale;
            public int triangles,slots,colliders,lightmap;
            public bool active,staticBatching;
        }
        [Serializable] public class BoardInventory
        {
            public string unity,scene;
            public int activeTriangles,allTriangles,characters,environment,indicators,batchableInstances;
            public int placedModules,activeRenderers,allRenderers;
            public List<Placement> placement=new List<Placement>();
        }

        static string NodeName(Transform item)
        {
            // Identical props in a row retain the same prefab name. Sibling indices disambiguate them.
            string id=item.name+"["+item.GetSiblingIndex()+"]";
            return item.parent ? NodeName(item.parent)+"/"+id:id;
        }

        public static BoardInventory Inventory(Scene scene)
        {
            var result=new BoardInventory{unity=Application.unityVersion,scene=scene.path};
            var modules=Modules().ToDictionary(part=>part.id);
            foreach(var r in InScene<Renderer>(scene))
            {
                var skin=r as SkinnedMeshRenderer;
                var mesh=skin?skin.sharedMesh:r.GetComponent<MeshFilter>().sharedMesh;
                var ob=PrefabUtility.GetNearestPrefabInstanceRoot(r.gameObject);
                string category;
                if(skin)category="Champion";
                else if(ob && modules.TryGetValue(ob.name,out var part))
                {
                    category=part.kind;
                    result.placedModules++;
                }
                else
                {
                    category="Visual";
                    Require(r.transform.root.name==Displays,r.name+" unclassified");
                }
                var t=ob?ob.transform:r.transform;
                int triangles=0;
                for(int sub=0;sub<mesh.subMeshCount;sub++)
                {
                    Require(mesh.GetTopology(sub)==MeshTopology.Triangles,"unmeasurable surface");
                    triangles+=(int)mesh.GetIndexCount(sub)/3;
                }
                var at=new Placement{hierarchy=NodeName(t),asset=AssetDatabase.GetAssetPath(mesh),kind=category,
                    pivot=t.position,euler=t.eulerAngles,scale=t.lossyScale,active=r.gameObject.activeInHierarchy && r.enabled,
                    triangles=triangles,slots=r.sharedMaterials.Length,colliders=t.GetComponentsInChildren<Collider>(true).Length,
                    staticBatching=GameObjectUtility.AllStaticEditorFlagsSet(r.gameObject,StaticEditorFlags.BatchingStatic),
                    lightmap=r.lightmapIndex};
                Require(triangles>0 && at.slots<=2 && at.asset.EndsWith(".fbx",StringComparison.OrdinalIgnoreCase),at.hierarchy+" asset");
                result.allRenderers++;
                result.allTriangles+=triangles;
                if(at.staticBatching)result.batchableInstances++;
                if(at.active)
                {
                    result.activeRenderers++;
                    result.activeTriangles+=triangles;
                    if(skin)result.characters+=triangles;
                    else if(category=="Visual")result.indicators+=triangles;
                    else result.environment+=triangles;
                }
                result.placement.Add(at);
            }
            Require(result.placement.Select(p=>p.hierarchy).Distinct().Count()==result.allRenderers,"unique renderer paths");
            Require(result.placement.Select(p=>p.asset).Distinct().Count()>=modules.Count+7,"kit, champions and event meshes");
            Require(result.indicators==10 && result.placement.Count(p=>p.kind=="Champion")==4,"five two-triangle dials and four champions");
            return result;
        }
        public static string MeasureScene()
        {
            var scene=EditableArena();
            var inventory=Inventory(scene);
            const string file="art/evidence/Placements.json";
            File.WriteAllText(Output(file),JsonUtility.ToJson(inventory,true)+"\n");
            Record("Arena · Placement inventory","Measured",file);
            return $"{inventory.placedModules} modules, {inventory.activeRenderers}/{inventory.allRenderers} renderers, "+
                   $"{inventory.activeTriangles}/{inventory.allTriangles} mesh triangles";
        }
    }
}

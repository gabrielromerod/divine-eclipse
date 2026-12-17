using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using DivineEclipse.Arena;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// Run via Unity CLI from Menu. Sample the shipping navigation, floor, solids and temporary pass volumes.
public static class ExportSurface
{
    const string ScenePath="Assets/Scenes/Arena_MVP.unity";
    const int Scale=4;
    public static string Export()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetSceneByPath(ScenePath).isLoaded)
            throw new InvalidOperationException("Open Menu in Edit mode.");
        var prev=SceneManager.GetActiveScene();
        var scene=EditorSceneManager.OpenScene(ScenePath,OpenSceneMode.Additive);
        try
        {
            SceneManager.SetActiveScene(scene);
            var world=scene.GetRootGameObjects().SelectMany(o=>o.GetComponentsInChildren<ArenaWorld>()).Single();
            var passes=world.GetComponentsInChildren<NavMeshObstacle>(true)
                .Where(o=>o.carving && o.shape==NavMeshObstacleShape.Box).ToArray();
            Physics.SyncTransforms();
            string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../server/data"));
            string path=Path.Combine(dir,"navigation.bin.gz");
            var layout=File.ReadAllBytes(Path.Combine(dir,"layout.json"));
            var copy=JsonUtility.FromJson<ArenaMap>(System.Text.Encoding.UTF8.GetString(layout));
            if(JsonUtility.ToJson(copy)!=JsonUtility.ToJson(world.Map)) throw new InvalidOperationException("Export the current arena layout first.");
            int half=Mathf.RoundToInt(world.Map.halfSize)*Scale, size=half*2+1;
            int free=0,solid=0,high=0,closures=0;
            using var data=new MemoryStream();
            using(var stream=new GZipStream(data,System.IO.Compression.CompressionLevel.Optimal,true))
            using(var w=new BinaryWriter(stream))
            {
                w.Write(0x314E4544);
                w.Write(Scale);w.Write(size);
                using(var hash=SHA256.Create())w.Write(hash.ComputeHash(layout));
                w.Write(passes.Length);
                foreach(var pass in passes)
                {
                    var t=pass.transform;
                    var p=t.TransformPoint(pass.center);
                    var axis=ArenaFooting.Flat(t.right).Unit;
                    var ext=Vector3.Scale(pass.size*.5f,t.lossyScale);
                    w.Write(p.x);w.Write(p.z);w.Write(axis.x);w.Write(axis.z);
                    w.Write(Mathf.Abs(ext.x));w.Write(Mathf.Abs(ext.z));w.Write(ArenaFooting.Radius);
                }
                for(int z=-half;z<=half;z++)
                for(int x=-half;x<=half;x++)
                {
                    var p=new GroundPoint((float)x/Scale,(float)z/Scale);
                    byte flags=0;
                    if(ArenaFooting.At(p,out var foot))
                    {
                        if(NavMesh.SamplePosition(foot,out var nav,.6f,NavMesh.AllAreas)
                            && ArenaFooting.Flat(foot-nav.position).Length<.04f
                            && !Physics.CheckCapsule(foot+Vector3.up*(ArenaFooting.Radius+.04f),
                                foot+Vector3.up*(ArenaFooting.Height-ArenaFooting.Radius), ArenaFooting.Radius+.08f,
                                ArenaFooting.SolidMask,QueryTriggerInteraction.Ignore))
                        {
                            flags|=1;free++;
                            if(foot.y>=1.25f)high++;
                        }
                        if(Physics.CheckSphere(foot+Vector3.up*.92f,.15f,ArenaFooting.SolidMask,QueryTriggerInteraction.Ignore))
                        {flags|=2;solid++;}
                        foreach(var o in passes)
                        {
                            var t=o.transform;
                            var local=t.InverseTransformPoint(foot)-o.center;
                            var gap=Vector3.Scale(new Vector3(Mathf.Max(0,Mathf.Abs(local.x)-o.size.x*.5f),0,
                                Mathf.Max(0,Mathf.Abs(local.z)-o.size.z*.5f)),t.lossyScale);
                            if(gap.magnitude>ArenaFooting.Radius+.1f)continue;
                            flags|=4;closures++;break;
                        }
                    }
                    else flags=2;
                    w.Write(flags);
                    w.Write((short)Mathf.RoundToInt(foot.y*1000));
                }
            }
            if(free<size*size/4 || closures==0 || high==0 || solid==0)throw new InvalidOperationException(
                $"Incomplete export. Walkable {free}, elevated {high}, occluded {solid}, temporary {closures}.");
            File.WriteAllBytes(path,data.ToArray());
            return $"{size} x {size}, {Scale} cells/m, {free} walkable, {high} elevated, {solid} sight blockers, {passes.Length} closures on {closures} cells.";
        }
        finally
        {
            SceneManager.SetActiveScene(prev);
            EditorSceneManager.CloseScene(scene,true);
        }
    }
}

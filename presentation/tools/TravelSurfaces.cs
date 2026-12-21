// Run in memory on the temporary project after TravelProjection.Import.
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using DivineEclipse.Art;
using Object=UnityEngine.Object;
public static class TravelSurfaces
{
    static string DirectoryName
    {
        get
        {
            var root=ArtPipeline.Repo;
            if(!root.Replace('\\','/').EndsWith("/presentation/.work/studio"))
                throw new InvalidOperationException("Use a screening copy.");
            return Path.GetFullPath(Path.Combine(root,"../gait/release"));
        }
    }
    public static string Bake(string cast)
    {
        var dest=Path.Combine(DirectoryName,"skin");
        Directory.CreateDirectory(dest);
        int frames=0;
        foreach(var name in cast.Split(' '))
        {
            var instance=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(ArtPipeline.Prefab(name)));
            var a=instance.GetComponent<Animator>();
            var skin=instance.GetComponentInChildren<SkinnedMeshRenderer>();
            var baked=new Mesh();
            try
            {
                a.applyRootMotion=false;
                a.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                a.fireEvents=false;
                a.Rebind();
                var bones=skin.bones;
                using var file=new BinaryWriter(File.Open(Path.Combine(dest,name+".bin"),FileMode.Create));
                var pts=new List<Vector3>();
                void Sample()
                {
                    baked.GetVertices(pts);
                    foreach(var v in pts)
                    {
                        var p=skin.transform.TransformPoint(v);
                        file.Write(p.x);file.Write(p.y);file.Write(p.z);
                    }
                    frames++;
                }
                foreach(var clip in new[]{"Run","Walk"})
                {
                    int length=clip=="Run"?18:32;
                    for(int tick=0;tick<=length*2;tick++)
                    {
                        var state="DE_"+name+"_Anim_"+clip;
                        a.Play("Base Layer."+state,0,tick/(length*2f));
                        a.Update(0);
                        if(!a.GetCurrentAnimatorStateInfo(0).IsName(state))throw new Exception(state);
                        skin.BakeMesh(baked);
                        if(tick==0 && clip=="Run")
                        {
                            var tris=baked.triangles;
                            file.Write(baked.vertexCount);
                            file.Write(tris.Length);
                            foreach(var t in tris)file.Write(t);
                            foreach(var w in skin.sharedMesh.boneWeights)file.Write(bones[w.boneIndex0].name);
                        }
                        Sample();
                    }
                }
                string State(string clip)=>"Base Layer.DE_"+name+"_Anim_"+clip;
                foreach(var from in new[]{"Idle","Run","Walk"})
                foreach(var to in new[]{"Idle","Run","Walk"})
                {
                    if(from==to)continue;
                    int phases=name=="Ares"&&from=="Run"&&to=="Walk"?72:12;
                    int intervals=phases==72?8:4;
                    for(int phase=0;phase<phases;phase++)
                    {
                        a.Play(State(from),0,phase/(float)phases);
                        a.Update(0);
                        a.CrossFadeInFixedTime(State(to),.075f,0,0);
                        a.Update(0);
                        for(int j=1;j<intervals;j++)
                        {
                            a.Update(.075f/intervals);
                            skin.BakeMesh(baked);
                            Sample();
                        }
                        a.Update(.075f/intervals+.0001f);
                        if(!a.GetCurrentAnimatorStateInfo(0).IsName(State(to)))throw new Exception(State(to));
                    }
                }
            }
            finally { Object.DestroyImmediate(baked);Object.DestroyImmediate(instance); }
        }
        return frames+" deforming mesh samples";
    }
    public static string Package(string cast)
    {
        var items=new List<string>();
        foreach(var g in cast.Split(' '))
        {
            string folder=ArtPipeline.Character(g);
            items.Add(ArtPipeline.Model(g));
            items.Add($"{folder}/Animations/DE_{g}_Anim_Run.anim");
            items.Add($"{folder}/Animations/DE_{g}_Anim_Walk.anim");
            items.Add($"{folder}/Animations/DE_{g}_Controller.controller");
            if(new[]{"Poseidon","Viracocha","Anubis","Pachamama"}.Contains(g))
            {
                items.Add($"{folder}/Animations/DE_{g}_Anim_Idle.anim");
                items.Add(ArtPipeline.Prefab(g));
            }
        }
        var file=Path.GetFullPath(Path.Combine(DirectoryName,"../../../locomotion/divine-eclipse-motion.unitypackage"));
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        var options=new UnityEditor.AssetPackage.ExportPackageParameters(items.ToArray(),file,"",ExportPackageOptions.Default);
        UnityEditor.AssetPackage.Package.Export(options);
        return items.Count+" asset files";
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using DivineEclipse.Visuals;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

// Run through the Editor CLI only. Skin every low vertex again after IK. Sampling
// the rendered mesh separately keeps this check independent of the fitted pads.
public static class TravelReview
{
    static void Require(bool ok,string message)
    {
        if(!ok)throw new InvalidOperationException(message);
    }
    static readonly (string location,float x,float z)[] Sites={
        ("court",8,-11), ("stairs",9,-32.58f), ("incline",6.15f,-32.45f)
    };

    public static string Run()=>Sample("Travel",1);
    public static string Interpolate()=>Sample("HalfSteps",2);

    static string Sample(string label,int divisor)
    {
        var scene=SceneManager.GetActiveScene();
        Require(scene.path==ArtPipeline.ArenaPath && !scene.isDirty && !Application.isPlaying,"Open saved Arena_MVP in Edit Mode");
        Physics.SyncTransforms();
        var cfg=ArtPipeline.PracticeAsset().combat;
        var floor=Object.FindAnyObjectByType<PracticeView>().floorTiles;
        var rows=new List<string>{"actor,camp,surface,direction,speed,frame,x,y,z,bone,lowestGapMm,lowestPadMm,rays"};
        var buffer=new List<Vector3>();
        float high=float.MinValue,low=float.MaxValue;
        int issues=0,sets=0;
        foreach(var animal in ArtPipeline.Wildlife())
        {
            var model=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(animal.PrefabFile));
            var mesh=new Mesh();
            try
            {
                var actor=model.GetComponent<Animator>();
                var fit=model.GetComponent<PoseFooting>();
                var skin=model.GetComponentInChildren<SkinnedMeshRenderer>();
                var bones=skin.bones;
                var weights=skin.sharedMesh.boneWeights;
                var supports=new HashSet<Transform>(fit.pads.Select(p=>p.bone));
                Require(!actor.applyRootMotion && !fit.Humanoid,animal.id+" rig");
                fit.tiles=floor;
                actor.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                actor.fireEvents=false;
                actor.Rebind();
                foreach(var type in new[]{Camp.Minor,Camp.Buff,Camp.Boss})
                {
                    bool used=cfg.wildlife.Any(s=>type==Camp.Minor?(s.first==animal.id||s.second==animal.id):
                        type==Camp.Boss?s.boss==animal.id:s.buff==animal.id);
                    if(!used)continue;
                    var speed=cfg.Encounter(type).speed;
                    sets++;
                    foreach(var site in Sites)
                    foreach(int dir in new[]{-1,1})
                    for(int f=divisor-1;f<=42*divisor;f+=divisor)
                    {
                        fit.Restore();
                        float frame=f/(float)divisor;
                        var p=new GroundPoint(site.x,site.z+dir*speed*((frame-21)/30f));
                        Require(ArenaFooting.At(p,out var at),animal.id+" floor");
                        model.transform.SetPositionAndRotation(at,Quaternion.Euler(0,dir==1?0:180,0));
                        actor.Play("Base Layer.Run",0,(frame%21)/21f);
                        actor.Update(0);
                        Require(actor.GetCurrentAnimatorStateInfo(0).IsName("Run"),animal.id+" run");
                        fit.Advance(true,false,false,f<divisor,1/30f);
                        fit.Fit();
                        skin.BakeMesh(mesh);
                        mesh.GetVertices(buffer);
                        var matrix=skin.transform.localToWorldMatrix;
                        float closest=float.MaxValue,onPad=float.MaxValue;
                        string bone=null;
                        for(int i=0;i<buffer.Count;i++)
                        {
                            var point=matrix.MultiplyPoint3x4(buffer[i]);
                            if(point.y>at.y+1.2f)continue;
                            if(!Physics.Raycast(point+Vector3.up*1.75f,Vector3.down,out var hit,4,PoseFooting.Mask,QueryTriggerInteraction.Ignore))continue;
                            float gap=(point.y-hit.point.y)*1000f;
                            var part=bones[weights[i].boneIndex0];
                            if(gap<closest){closest=gap;bone=part.name;}
                            if(supports.Contains(part))onPad=Mathf.Min(onPad,gap);
                        }
                        Require(onPad!=float.MaxValue,animal.id+" ground below pads");
                        if(closest<-.5f || onPad>.5f)issues++;
                        low=Mathf.Min(low,closest);high=Mathf.Max(high,onPad);
                        rows.Add(FormattableString.Invariant($"{animal.id},{type},{site.location},{dir},{speed:F2},{frame},{at.x:F4},{at.y:F4},{at.z:F4},{bone},{closest:F6},{onPad:F6},{fit.Rays}"));
                    }
                }
            }
            finally{Object.DestroyImmediate(model);Object.DestroyImmediate(mesh);}
        }
        Require(!scene.isDirty,"Unsaved arena changes");
        string path=ArtPipeline.Polished+label+".csv";
        File.WriteAllLines(ArtPipeline.Output(path),rows);
        string summary=$"{sets} rig and role pairs, {rows.Count-1} poses, {issues} outside 0.5 mm, range {low:F4} to {high:F4} mm";
        ArtPipeline.Record("Presentation · Creature "+label,summary,path);
        return summary;
    }
}

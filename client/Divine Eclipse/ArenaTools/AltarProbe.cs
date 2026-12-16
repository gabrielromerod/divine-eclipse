using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using DivineEclipse.Visuals;
using UnityEngine;
using Object=UnityEngine.Object;

// Render the mesh alone with a temporary post orientation. Changing the test mesh
// leaves the actual supports, colliders, transforms and navigation untouched.
public static class AltarProbe
{
    public static string Run()
    {
        var world=Object.FindAnyObjectByType<ArenaWorld>();
        var data=world.Map;
        var list=new List<string>{"region,yaw,clearanceM,ringVisible"};
        var go=new GameObject("Probe camera");
        var model=new GameObject("Column pose");
        var cam=go.AddComponent<Camera>();
        var filter=model.AddComponent<MeshFilter>();
        var proxy=model.AddComponent<MeshRenderer>();
        var black=new Material(Shader.Find("Universal Render Pipeline/Unlit")){color=Color.black};
        try
        {
            cam.orthographic=true;cam.enabled=false;
            cam.cullingMask=1<<30;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;
            model.layer=30;
            var answers=new List<string>();
            foreach(var s in data.sites.Where(s=>s.kind=="Altar"))
            {
                var region=ArtPipeline.Compass[s.region];
                var obj=world.GetComponentsInChildren<Transform>().Single(t=>t.name=="DE_"+region+"_Altar");
                var supports=obj.GetComponents<BoxCollider>().Select(b=>b.center).ToArray();
                var display=Object.FindObjectsByType<CaptureAreaVisual>().Single(d=>d.name.StartsWith("DE_"+region+"_"));
                var dial=display.GetComponentInChildren<MeshRenderer>();
                var old=dial.gameObject.layer;
                cam.orthographicSize=dial.transform.lossyScale.x*1.15f;
                var q=ArtPipeline.Iso;
                cam.transform.SetPositionAndRotation(dial.bounds.center-q*Vector3.forward*29.56f,q);
                filter.sharedMesh=obj.GetComponentInChildren<MeshFilter>().sharedMesh;
                proxy.sharedMaterials=Enumerable.Repeat(black,filter.sharedMesh.subMeshCount).ToArray();
                model.transform.position=obj.position;
                int Pixels()
                {
                    var t=ArtPipeline.Read(cam,160,160);
                    int n=t.GetPixels32().Count(p=>p.r>165&&p.g>94);
                    Object.DestroyImmediate(t);
                    return n;
                }
                try
                {
                    dial.gameObject.layer=30;
                    display.SetProgress(1);
                    proxy.enabled=false;
                    int count=Pixels();
                    proxy.enabled=true;
                    var best=-1f;int bestYaw=-1;
                    for(int yaw=0;yaw<360;yaw+=5)
                    {
                        var rotation=Quaternion.Euler(0,yaw,0);
                        float clearance=supports.Min(v=>{
                            var p=s.point+ArenaFooting.Flat(rotation*v);
                            return data.roads.Min(r=>p.SegmentDistance(data.sites[r.start].point,data.sites[r.end].point));
                        });
                        if(clearance<1.15f)continue;
                        model.transform.rotation=rotation;
                        float fraction=(float)Pixels()/count;
                        list.Add($"{region},{yaw},{clearance:F4},{fraction:F4}");
                        if(fraction>.975f && clearance>best){bestYaw=yaw;best=clearance;}
                    }
                    answers.Add($"{region} {bestYaw} ({best:F2} m)");
                }
                finally{display.ResetProgress();dial.gameObject.layer=old;}
            }
            File.WriteAllLines(ArtPipeline.Output(ArtPipeline.ProofFolder+"AltarAngles.csv"),list);
            return string.Join(", ",answers);
        }
        finally{Object.DestroyImmediate(go);Object.DestroyImmediate(model);Object.DestroyImmediate(black);}
    }
}

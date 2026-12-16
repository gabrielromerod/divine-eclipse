using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Art;
using DivineEclipse.Arena;
using UnityEngine;
using Object=UnityEngine.Object;

// Exercise the real mesh, world transform and shared shader without other objects
// crossing the camera. Keep the two exposures and the matched lighting together.
public static class AmbientReview
{
    public static string Run()
    {
        const int w=384,h=240;
        const string clock="_DE_ReferenceTime";
        var initial=Shader.GetGlobalFloat(clock);
        var world=Object.FindAnyObjectByType<ArenaWorld>();
        var frame=new GameObject("Ambient frame",typeof(Camera));
        var subject=new GameObject("Sample",typeof(MeshFilter),typeof(MeshRenderer));
        var rows=new List<string>{"region,mode,instances,sample,canvasWidth,canvasHeight,pixelsChanged,pass"};
        var failures=0;
        try
        {
            frame.hideFlags=subject.hideFlags=HideFlags.HideAndDontSave;
            var camera=frame.GetComponent<Camera>();
            camera.CopyFrom(Camera.main);
            camera.enabled=false;camera.orthographic=true;camera.aspect=(float)w/h;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.048f,.054f,.115f);
            camera.cullingMask=1<<30;camera.farClipPlane=440;subject.layer=30;
            var renderer=subject.GetComponent<MeshRenderer>();
            var mesh=subject.GetComponent<MeshFilter>();
            foreach(Transform root in world.transform)
            {
                string region=root.name.Split(' ').Last();
                var samples=root.GetComponentsInChildren<MeshRenderer>()
                    .Where(r=>r.enabled && r.sharedMaterial && r.sharedMaterial.HasProperty("_Flow")
                        && r.sharedMaterial.GetFloat("_Flow")>0)
                    .GroupBy(r=>r.sharedMaterial).OrderBy(g=>g.Key.name);
                foreach(var group in samples)
                {
                    string name=group.Key.name.Split('_').Last();
                    var part=group.OrderByDescending(r=>r.bounds.size.magnitude).First();
                    subject.transform.SetPositionAndRotation(part.transform.position,part.transform.rotation);
                    subject.transform.localScale=part.transform.lossyScale;
                    mesh.sharedMesh=part.GetComponent<MeshFilter>().sharedMesh;
                    renderer.sharedMaterial=part.sharedMaterial;
                    var q=Quaternion.Euler(37,-35,0);
                    float margin=name=="Flight"?5.7f:name=="Cloud"?2f:name=="Koi"?1.1f:.4f;
                    camera.orthographicSize=part.bounds.extents.magnitude+margin;
                    frame.transform.SetPositionAndRotation(part.bounds.center+q*Vector3.back*185,q);
                    var sheet=new Texture2D(w*2,h,TextureFormat.RGB24,false);
                    try
                    {
                        Color32[] Read(float time)
                        {
                            Shader.SetGlobalFloat(clock,time);
                            var pixels=ArtPipeline.Read(camera,w,h);
                            try{return pixels.GetPixels32();}
                            finally{Object.DestroyImmediate(pixels);}
                        }
                        var a=Read(.23f);var b=Read(1.27f);
                        int changed=0;
                        for(int j=0;j<a.Length;j++)
                            if(Math.Abs(a[j].r-b[j].r)+Math.Abs(a[j].g-b[j].g)+Math.Abs(a[j].b-b[j].b)>12)changed++;
                        if(changed==0)failures++;
                        rows.Add($"{region},{name},{group.Count()},{part.name},{w},{h},{changed},{changed>0}");
                        sheet.SetPixels32(0,0,w,h,a);sheet.SetPixels32(w,0,w,h,b);sheet.Apply();
                        var path=ArtPipeline.Output($"art/renders/Practice/Ambient/{region}{name}.png");
                        File.WriteAllBytes(path,sheet.EncodeToPNG());
                    }
                    finally{Object.DestroyImmediate(sheet);}
                }
            }
            File.WriteAllLines(ArtPipeline.Output(ArtPipeline.ProofFolder+"Ambient.csv"),rows);
            return $"{rows.Count-1} material groups, {failures} stationary";
        }
        finally
        {
            Shader.SetGlobalFloat(clock,initial);
            Object.DestroyImmediate(subject);Object.DestroyImmediate(frame);
        }
    }
}

using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using DivineEclipse.Visuals;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        [Serializable] public class Silhouette
        {
            public string id;
            public Vector3 position;
            public int reference,visible;
            public float fraction;
        }
        [Serializable] public class SightReport { public List<Silhouette> items=new List<Silhouette>(); }

        // Test visible pixels from the orthographic game angle with and without the surroundings.
        // Run on the temporary review scene only. Restore renderer references even if a check fails.
        static void InspectSightlines(Camera cam,Dictionary<GameObject,Module> layout,string folder="art/evidence/")
        {
            var targets=layout.Where(p=>p.Key.activeInHierarchy && (p.Value.role=="Pickup" || p.Value.role=="Relic")).ToArray();
            // Do not replace transparent indicator quads with solid black occluders.
            var renderers=InScene<Renderer>(cam.gameObject.scene).Where(r=>r.transform.root.name!=Displays &&
                (r is MeshRenderer || r is SkinnedMeshRenderer))
                .ToDictionary(r=>r,r=>(original:r.sharedMaterials,layer:r.gameObject.layer));
            var report=new SightReport();
            var circles=new SightReport();
            var unlit=Shader.Find("Universal Render Pipeline/Unlit");
            var bright=new Material(unlit){color=Color.white};
            var dark=new Material(unlit){color=Color.black};
            var mask=cam.cullingMask;
            var clear=cam.clearFlags;
            var bg=cam.backgroundColor;
            var additional=cam.GetComponent<UniversalAdditionalCameraData>();
            bool post=additional && additional.renderPostProcessing;
            int Count(int layerMask,bool ring=false)
            {
                cam.cullingMask=layerMask;
                var tex=Read(cam,256,256);
                int pixels=tex.GetPixels32().Count(c=>ring?c.r>165 && c.g>94:c.r>189 && c.g>189 && c.b>189);
                Object.DestroyImmediate(tex);
                return pixels;
            }
            try
            {
                if(additional)additional.renderPostProcessing=false;
                foreach(var pair in renderers)
                {
                    var r=pair.Key;
                    r.sharedMaterials=Enumerable.Repeat(dark,pair.Value.original.Length).ToArray();
                    r.gameObject.layer=0;
                }
                cam.orthographicSize=1.8f;
                cam.clearFlags=CameraClearFlags.SolidColor;
                cam.backgroundColor=Color.black;
                foreach(var entry in targets)
                {
                    var r=entry.Key.GetComponentInChildren<MeshRenderer>();
                    cam.transform.SetPositionAndRotation(r.bounds.center-Iso*Vector3.forward*29.56f,Iso);
                    var old=r.sharedMaterials;
                    r.sharedMaterials=Enumerable.Repeat(bright,old.Length).ToArray();
                    r.gameObject.layer=Review.Layer;
                    int baseline=Count(1<<Review.Layer),actual=Count(~0);
                    Require(baseline>1000,"empty sight test "+entry.Key.name);
                    report.items.Add(new Silhouette{id=entry.Key.name,position=entry.Key.transform.position,
                        reference=baseline,visible=actual,fraction=actual/(float)baseline});
                    r.gameObject.layer=0;r.sharedMaterials=old;
                }
                foreach(var display in InScene<CaptureAreaVisual>(cam.gameObject.scene))
                {
                    var dial=display.GetComponentInChildren<MeshRenderer>();
                    cam.orthographicSize=dial.transform.lossyScale.x*1.15f;
                    cam.transform.SetPositionAndRotation(dial.bounds.center-Iso*Vector3.forward*29.56f,Iso);
                    var layer=dial.gameObject.layer;
                    try
                    {
                        dial.gameObject.layer=Review.Layer;
                        display.SetProgress(1);
                        int baseline=Count(1<<Review.Layer,true),actual=Count(~0,true);
                        Require(baseline>500,"empty ring test "+display.name);
                        circles.items.Add(new Silhouette{id=display.name,position=display.transform.position,
                            reference=baseline,visible=actual,fraction=actual/(float)baseline});
                    }
                    finally
                    {
                        display.ResetProgress();
                        dial.gameObject.layer=layer;
                    }
                }
            }
            finally
            {
                if(additional)additional.renderPostProcessing=post;
                cam.clearFlags=clear;cam.backgroundColor=bg;cam.cullingMask=mask;
                foreach(var item in renderers)
                {
                    item.Key.sharedMaterials=item.Value.original;
                    item.Key.gameObject.layer=item.Value.layer;
                }
                Object.DestroyImmediate(bright);
                Object.DestroyImmediate(dark);
            }
            string path=folder+"Sightlines.json";
            File.WriteAllText(Output(path),JsonUtility.ToJson(report,true)+"\n");
            Require(report.items.Count==19,"all active pickup and relic meshes");
            var least=report.items.OrderBy(x=>x.fraction).First();
            Record("Arena · Pickup visibility","Compared 19 silhouettes",path);
            if(circles.items.Count>0)
            {
                string rings=folder+"CaptureSightlines.json";
                File.WriteAllText(Output(rings),JsonUtility.ToJson(circles,true)+"\n");
                Require(circles.items.Count==5 && circles.items.All(c=>c.fraction>.94f),"capture ring visibility");
                Record("Arena · Capture visibility","Compared five capture indicators",rings);
            }
            Require(least.fraction>.94f,$"sightline {least.id} at {least.position} · {least.fraction:P1}");
        }
    }
}

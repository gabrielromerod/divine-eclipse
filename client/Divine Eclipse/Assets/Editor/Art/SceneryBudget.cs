using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Visuals;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Strip=DivineEclipse.Visuals.SceneryVisibility.Strip;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        static Strip Spans(MeshRenderer part,float amplitude)
        {
            var mesh=part.GetComponent<MeshFilter>().sharedMesh;
            var verts=mesh.vertices;
            var indices=mesh.triangles;
            var view=Quaternion.Inverse(Iso);
            var projected=new Vector3[verts.Length];
            float left=float.PositiveInfinity,right=float.NegativeInfinity;
            for(int i=0;i<verts.Length;i++)
            {
                var point=part.transform.TransformPoint(verts[i]);
                projected[i]=view*point;
                left=Mathf.Min(left,projected[i].x);
                right=Mathf.Max(right,projected[i].x);
            }
            left-=amplitude;
            var spans=Enumerable.Repeat(new Vector2(10000,-10000),Mathf.CeilToInt((right+amplitude-left)/Strip.Width)+1).ToArray();
            for(int i=0;i<indices.Length;i+=3)
            {
                var lo=projected[indices[i]];
                var hi=lo;
                for(int j=0;j<3;j++)
                {
                    int id=indices[i+j];
                    lo=Vector3.Min(lo,projected[id]);
                    hi=Vector3.Max(hi,projected[id]);
                }
                int start=Mathf.Max(0,Mathf.FloorToInt((lo.x-amplitude-left)/Strip.Width));
                int end=Mathf.Min(spans.Length-1,Mathf.FloorToInt((hi.x+amplitude-left)/Strip.Width));
                for(int j=start;j<=end;j++)
                {
                    spans[j].x=Mathf.Min(spans[j].x,lo.y-amplitude);
                    spans[j].y=Mathf.Max(spans[j].y,hi.y+amplitude);
                }
            }
            return new Strip{part=part,left=left,spans=spans};
        }

        // Call on the final baked scene. Leaves all gameplay objects, animated
        // actors and indicators out of the view optimization.
        public static string FitScenery()
        {
            var scene=EditableArena();
            var world=InScene<ArenaWorld>(scene).Single();
            if(!world.TryGetComponent<SceneryVisibility>(out var visibility))visibility=world.gameObject.AddComponent<SceneryVisibility>();
            var strips=new List<Strip>();
            var matte=Pattern("Eclipse_StoneFinish");
            var processed=new HashSet<Material>();
            int micro=0,solid=0;
            foreach(var r in world.GetComponentsInChildren<Renderer>(true))
            {
                if(!(r is MeshRenderer || r is SkinnedMeshRenderer))continue;
                var mat=r.sharedMaterial;
                bool living=mat.shader.name=="Divine Eclipse/Living landscape";
                bool baked=GameObjectUtility.AllStaticEditorFlagsSet(r.gameObject,StaticEditorFlags.ContributeGI);
                if(!living && !baked)continue;
                if(baked)solid++;
                if(processed.Add(mat))
                {
                    if(living)mat.renderQueue=1970;
                    else
                    {
                        Require(mat.shader.name=="Universal Render Pipeline/Lit",mat.name);
                        // Match the mapped stone pass without changing roughness.
                        if(!mat.GetTexture("_MetallicGlossMap"))
                        {
                            Require(mat.GetFloat("_Metallic")==0,mat.name+" metallic");
                            mat.SetTexture("_MetallicGlossMap",matte);
                        }
                        mat.EnableKeyword("_METALLICSPECGLOSSMAP");
                        mat.SetFloat("_QueueOffset",-1);
                        mat.renderQueue=1999;
                    }
                    EditorUtility.SetDirty(mat);
                }
                if(living && r.shadowCastingMode==ShadowCastingMode.TwoSided)
                {
                    // Cull Off in the caster pass already handles reverse faces.
                    r.shadowCastingMode=ShadowCastingMode.On;
                    if(PrefabUtility.IsPartOfPrefabInstance(r))PrefabUtility.RecordPrefabInstancePropertyModifications(r);
                }
                if(!(r is MeshRenderer part))continue;
                if(part.TryGetComponent<SceneryBounds>(out var bounds))bounds.Refresh();
                int flow=living?(int)mat.GetFloat("_Flow"):-1;
                if(flow>=11 && flow<=13)
                {
                    // Use an individual wing's span. The whole-region mesh bounds
                    // would keep subpixel insects and petals in every overview.
                    if(!part.TryGetComponent<LODGroup>(out var lod))lod=part.gameObject.AddComponent<LODGroup>();
                    lod.SetLODs(new[]{new LOD(.003f,new Renderer[]{part})});
                    lod.localReferencePoint=part.GetComponent<MeshFilter>().sharedMesh.bounds.center;
                    lod.size=.21f;
                    micro++;
                }
                if(part.shadowCastingMode!=ShadowCastingMode.Off || part.bounds.size.sqrMagnitude<18*18)continue;
                float travel=flow switch
                {
                    6=>.04f, 7=>2.33f,
                    0 or 10 or -1=>0f, _=>-1f
                };
                if(travel>=0)strips.Add(Spans(part,travel+.05f));
            }
            visibility.view=Iso;
            visibility.entries=strips.ToArray();
            Require(micro==5 && solid>200 && strips.Count>20,"regional detail groups");
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(scene);
            Require(EditorSceneManager.SaveScene(scene),"Save scenery bounds");
            return $"{strips.Count} projected meshes, {strips.Sum(x=>x.spans.Length)} spans, {solid} baked, {micro} micro LODs";
        }

        public static string VisibilityReview()
        {
            var scene=EditableArena();
            var visibility=InScene<SceneryVisibility>(scene).Single();
            var world=visibility.GetComponent<ArenaWorld>();
            var output=new List<string>{"site,x,z,size,culled,changedPixels,maxChannelDelta,repeatDiff,lodDiff,withoutShadows,peakX,peakY"};
            int failed=0;
            var prior=Shader.GetGlobalFloat("_DE_ReferenceTime");
            using var review=new FrameCamera();
            var cam=review.lens;
            var modes=InScene<LODGroup>(scene);
            Require(modes.Length==5,"five groups of airborne details");
            try
            {
                Shader.SetGlobalFloat("_DE_ReferenceTime",1.48f);
                void Pair(string label,Vector3 focus,float size,bool distant=false)
                {
                    review.Place(focus,size,Iso);
                    if(distant)
                    {
                        cam.farClipPlane=440;
                        cam.transform.position=focus-Iso*Vector3.forward*185;
                    }
                    visibility.enabled=false;
                    foreach(var lod in modes)lod.enabled=false;
                    var a=Pixels(cam,896,504);
                    int Diff(Color32[] lhs,Color32[] rhs)
                    {
                        int n=0;
                        for(int k=0;k<lhs.Length;k++)
                            if(Math.Abs(lhs[k].r-rhs[k].r)>2 || Math.Abs(lhs[k].g-rhs[k].g)>2 || Math.Abs(lhs[k].b-rhs[k].b)>2)n++;
                        return n;
                    }
                    var repeat=Diff(a,Pixels(cam,896,504));
                    foreach(var lod in modes)lod.enabled=true;
                    var detail=Diff(a,Pixels(cam,896,504));
                    visibility.enabled=true;
                    var b=Pixels(cam,896,504);
                    int changed=0,max=0,peak=0;
                    for(int k=0;k<a.Length;k++)
                    {
                        int d=Math.Max(Math.Abs(a[k].r-b[k].r),Math.Max(Math.Abs(a[k].g-b[k].g),Math.Abs(a[k].b-b[k].b)));
                        if(d>2)changed++;
                        if(d>max){max=d;peak=k;}
                    }
                    int unlit=0;
                    if(changed>0)
                    {
                        var option=cam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                        option.renderShadows=false;
                        try
                        {
                            visibility.enabled=false;
                            var x=Pixels(cam,896,504);
                            visibility.enabled=true;
                            unlit=Diff(x,Pixels(cam,896,504));
                        }
                        finally{option.renderShadows=true;}
                    }
                    output.Add($"{label},{focus.x},{focus.z},{size},{visibility.LastCulled},{changed},{max},{repeat},{detail},{unlit},{peak%896},{peak/896}");
                    if(!distant && (changed>0 || visibility.LastCulled==0))failed++;
                    Require(visibility.entries.All(s=>!s.part.forceRenderingOff),"restore render flags");
                }
                Pixels(cam);
                Pair("Eclipse",Vector3.zero,11.2f);
                foreach(var site in world.Map.sites.Where(s=>s.kind=="Altar" || s.kind=="Sanctuary" ||
                    s.kind=="Boss" || s.kind=="Landmark" || s.kind=="Lightning" || s.kind=="Gate"))
                {
                    ArenaFooting.At(site.point,out var position);
                    Pair(site.id,position,11.2f);
                }
                Pair("Overview",Vector3.zero,84,true);
                File.WriteAllLines(Output("art/evidence/Presentation/ViewBounds.csv"),output);
                return $"{output.Count-2} paired views, {failed} mismatches, one detail overview";
            }
            finally
            {
                visibility.enabled=true;
                foreach(var lod in modes)lod.enabled=true;
                Shader.SetGlobalFloat("_DE_ReferenceTime",prior);
            }
        }
    }
}

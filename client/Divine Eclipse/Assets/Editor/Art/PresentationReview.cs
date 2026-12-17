using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Visuals;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        // Use the scene's light, renderer, probes, grade, camera pitch and caster passes.
        // Each pose gets a fresh skin. Successive renders inside one Editor tick can reuse
        // an obsolete deformation if a single Animator is scrubbed between Camera.Render calls.
        sealed class FrameCamera : IDisposable
        {
            public readonly Camera lens;
            public FrameCamera()
            {
                Require(!Application.isPlaying && SceneManager.GetActiveScene().path==ArenaPath,"Open Arena_MVP in Edit Mode");
                lens=Object.Instantiate(Camera.main);
                lens.enabled=false;
                if(lens.TryGetComponent<AudioListener>(out var ear))ear.enabled=false;
                lens.GetUniversalAdditionalCameraData().renderShadows=true;
                lens.gameObject.tag="Untagged";
            }
            public void Place(Vector3 focus,float radius,Quaternion view)
            {
                lens.orthographicSize=radius;
                lens.transform.SetPositionAndRotation(focus-view*Vector3.forward*29.56f,view);
                Focus(lens,focus);
            }
            public void Dispose()=>Object.DestroyImmediate(lens.gameObject);
        }

        static float BasicKey(ArtistEntry a)=>a.release.Length>0?a.release[0]:12;
        static float PhaseOf(PoseSample sample,string clip,float frame)
        {
            string key="DE_"+sample.id+"_Anim_"+clip;
            return frame/(sample.actor.runtimeAnimatorController.animationClips.Single(m=>m.name==key).length*30);
        }
        // Compare identical camera render pairs. Count only shadow changes darkening the ground
        // beyond the quantisation band. Never substitute a posed MeshRenderer for a skinned caster.
        static int Shade(Color32 a,Color32 b)=>a.r+a.g+a.b-b.r-b.g-b.b;
        public static string ShadowReview(string only="")
        {
            using var camera=new FrameCamera();
            const int w=896,h=640;
            var floor=SitePoint(8,-11);
            var yaw=Quaternion.Euler(0,171,0);
            var rows=new List<string>{"actor,clip,frame,idleMaskPx,attackMaskPx,changedPx,visibleDarkenedPx,castMode,quality"};
            var lens=camera.lens;
            var problems=new List<string>();
            Pixels(lens,w,h);
            void Check(string id,string path,string clip,float frame)
            {
                using var rest=new PoseSample(id,path);
                using var peak=new PoseSample(id,path);
                peak.skin.updateWhenOffscreen=rest.skin.updateWhenOffscreen=true;
                rest.Sample(floor,yaw,"Idle",0);
                peak.Sample(floor,yaw,clip,PhaseOf(peak,clip,frame));
                // Frame the union of both posed meshes and their projections on the court.
                Vector3 rays=InScene<Light>(SceneManager.GetActiveScene()).Single(l=>l.type==LightType.Directional).transform.forward;
                Quaternion inv=Quaternion.Inverse(Iso);
                var bounds=new Bounds(Vector3.zero,Vector3.zero);
                foreach(var point in peak.verts.Concat(rest.verts))
                {
                    Vector3 d=point-floor;
                    bounds.Encapsulate(inv*d);
                    bounds.Encapsulate(inv*(d-rays*(d.y/rays.y)));
                }
                float radius=Mathf.Max(bounds.extents.x*h/w,bounds.extents.y,1.22f)*1.15f+.12f;
                camera.Place(floor+Iso*bounds.center,radius,Iso);
                peak.skin.enabled=rest.skin.enabled=false;
                var ground=Pixels(lens,w,h);
                rest.skin.shadowCastingMode=ShadowCastingMode.ShadowsOnly;
                rest.skin.enabled=true;
                var caster=Pixels(lens,w,h);
                rest.skin.enabled=false;
                peak.skin.enabled=true;
                var mode=peak.skin.shadowCastingMode;
                var rendered=Read(lens,w,h);
                var on=rendered.GetPixels32();
                File.WriteAllBytes(Output(PolishedRenders+"Shadows/"+id+".png"),rendered.EncodeToPNG());
                Object.DestroyImmediate(rendered);
                peak.skin.shadowCastingMode=ShadowCastingMode.Off;
                var off=Pixels(lens,w,h);
                peak.skin.shadowCastingMode=ShadowCastingMode.ShadowsOnly;
                var silhouette=Pixels(lens,w,h);
                int idle=0,attack=0,changed=0,seen=0;
                for(int i=0;i<ground.Length;i++)
                {
                    bool a=Shade(ground[i],caster[i])>36;
                    bool b=Shade(ground[i],silhouette[i])>36;
                    if(a)idle++;
                    if(b)attack++;
                    if(a!=b)changed++;
                    if(b && Shade(off[i],on[i])>36)seen++;
                }
                rows.Add($"{id},{clip},{frame},{idle},{attack},{changed},{seen},{mode},{QualitySettings.names[QualitySettings.GetQualityLevel()]}");
                if(mode!=ShadowCastingMode.On || idle<128 || attack<128 || changed<64 || seen<64)problems.Add(id);
            }
            foreach(var entry in Roster())
                if(only=="" || only==entry.god)Check(entry.god,Prefab(entry.god),"BasicAttack",BasicKey(entry));
            foreach(var entry in Wildlife())
                if(only=="" || only==entry.id)Check(entry.id,entry.PrefabFile,"Attack",10);
            if(only=="")File.WriteAllLines(Output(Polished+"Shadows.csv"),rows);
            return $"{rows.Count-1} attacks, {problems.Count} flags {string.Join(", ",problems)}. "+rows.Last();
        }
    }
}

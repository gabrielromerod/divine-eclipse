using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Visuals;
using UnityEngine;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        // An Editor tick contains many pose evaluations here. Submit a fresh
        // deformed mesh at each sample so the camera never reuses a GPU skin.
        static void Moment(PoseSample hero,Camera camera,string shot)
        {
            var surface=new GameObject("Pose frame",typeof(MeshFilter),typeof(MeshRenderer));
            try
            {
                hero.Bake();
                surface.transform.SetParent(hero.skin.transform,false);
                surface.GetComponent<MeshFilter>().sharedMesh=hero.baked;
                surface.GetComponent<MeshRenderer>().sharedMaterials=hero.skin.sharedMaterials;
                hero.skin.forceRenderingOff=true;
                Capture(camera,640,448,PolishedRenders+shot+".png");
            }
            finally{hero.skin.forceRenderingOff=false;Object.DestroyImmediate(surface);}
        }
        public static string MotionReview()
        {
            using var camera=new FrameCamera();
            var book=Load<PracticeCatalog>(CatalogPath);
            var combat=book.settings.combat;
            var rows=new List<string>{"champion,preset,slot,clipFrame,flight,strokeTriangles,releaseOriginMm,rightDrumErrorMm,leftDrumErrorMm,leakedAfterReset,pass"};
            using var ink=new ArenaStrokes(null,book.arc);
            camera.lens.nearClipPlane=23.5f;
            int issues=0;
            var ground=SitePoint(-11,6);
            Quaternion face=Quaternion.Euler(0,177,0);
            var dir=face*Vector3.forward;
            foreach(bool full in new[]{false,true})
            foreach(var entry in Roster())
            {
                string id=entry.god;
                string tier=full?"Desktop":"Budget";
                var kit=combat.roster.Single(k=>k.id==id);
                using var sample=new PoseSample(id,Prefab(id));
                var springs=new PoseSprings(sample.obj.transform,1,id=="Neith");
                var motion=sample.obj.GetComponent<DivineMotion>();
                Require(motion && motion.primary.joint && motion.exit.joint,id+" missing animated socket");
                for(int slot=0;slot<4;slot++)
                {
                    var action=kit.actions[slot];
                    bool flight=action.shape==Shape.Bolt;
                    int release=Mathf.RoundToInt(action.release*30);
                    var target=ground+dir*(flight?4.2f:1.57f)+Vector3.up*.83f;
                    int peak=0;
                    bool pass=true,flyer=false;
                    float exit=0,r=0,l=0;
                    motion.ResetMotion();
                    motion.Charge(0,action.release,slot);
                    for(int f=0;f<=release+10;f++)
                    {
                        int beat=f-release;
                        var clip=Casts[slot];
                        sample.Sample(ground,face,clip,Mathf.Min(.999f,PhaseOf(sample,clip,f)),f==0);
                        springs.Advance(1/30f,f==0,full);
                        if(beat==0)
                        {
                            motion.ConfirmRelease(f/30f,slot,target,flight);
                            springs.Release(slot);
                            if(motion.rightDrum.joint)
                            {
                                r=1000*Vector3.Distance(motion.primary.Point,motion.rightDrum.Point);
                                l=1000*Vector3.Distance(motion.secondary.Point,motion.leftDrum.Point);
                            }
                        }
                        if(beat==6 && flight)motion.Impact(f/30f,target);
                        springs.Apply();
                        ink.Begin();
                        motion.Paint(ink,f/30f,full);
                        if(beat<0)pass&=!motion.HasLaunch;
                        if(beat==0)
                        {
                            exit=1000*Vector3.Distance(motion.exit.Point,motion.Launch);
                            pass&=motion.HasLaunch && motion.Traces>0;
                        }
                        if(beat>=0 && beat<6 && flight)
                        {
                            var distance=beat*combat.boltSpeed/30;
                            flyer|=motion.Projectile(ink,slot,ground+dir*distance+Vector3.up*1.13f,dir,distance,full);
                        }
                        peak=Math.Max(peak,ink.Triangles);
                        bool picture=slot==0 && (beat==0 || (id=="Neith" || id=="Athena" || id=="Raijin" || id=="Poseidon" ||
                            id=="Zeus" || id=="Ra") && (beat==-6 || beat==-1 || beat==1 || beat==3 || beat==6 || beat==8));
                        if(picture)
                        {
                            ink.Contact(sample.fit);
                            ink.Finish();
                            bool sky=beat>=6 && (id=="Zeus" || id=="Ra");
                            float focus=sky?2.44f:flight&&beat>=3?1.37f:0;
                            camera.Place(ground+Vector3.up*(sky?1.94f:1.32f)+dir*focus,sky?3.88f:focus>0?2.25f:1.77f,Iso);
                            Moment(sample,camera.lens,$"Releases/{tier}/{id}_{f:D2}");
                        }
                        springs.Restore();
                    }
                    motion.ResetMotion();ink.Begin();motion.Paint(ink,2.41f,full);
                    int leaked=ink.Triangles;
                    // A cancelled windup has no launch and winds down on its own.
                    motion.Charge(0,action.release,slot);
                    motion.Paint(ink,action.release+.15f,full);
                    pass&=ink.Triangles==0 && !motion.HasLaunch &&
                        !motion.Projectile(ink,slot,target,dir,1,full);
                    motion.ResetMotion();
                    pass&=exit<.01f && r<.5f && l<.5f && leaked==0 && !motion.HasLaunch &&
                        flyer==(flight&&(id=="Neith" || id=="Athena" && slot==0));
                    rows.Add($"{id},{tier},{slot},{release},{flight},{peak},{exit:F4},{r:F4},{l:F4},{leaked},{pass}");
                    if(!pass)issues++;
                }
                if(id=="Anubis" && full)
                {
                    ink.Begin();ink.Finish();
                    for(int j=0;j<18;j++)
                    {
                        var p=ground+dir*(entry.velocity*j/30);
                        sample.Sample(p,face,"Run",j/18f,j==0,1/30f,true);
                        camera.Place(p+Vector3.up*1.19f,1.57f,Quaternion.Euler(22,-64,0));
                        Moment(sample,camera.lens,$"Supports/Anubis_{j:D2}");
                    }
                }
            }
            File.WriteAllLines(Output(Polished+"Releases.csv"),rows);
            return $"{rows.Count-1} socket and reset checks, {issues} flags.";
        }
    }
}

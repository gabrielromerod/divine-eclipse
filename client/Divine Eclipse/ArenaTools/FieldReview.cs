using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using DivineEclipse.Visuals;
using UnityEngine;
using UnityEngine.UIElements;
using Object=UnityEngine.Object;

// Disposable poses in Play Mode. The HUD, camera, telegraphs and animation are the real ones.
public sealed class FieldReview
{
    const string Folder="art/renders/Practice/Field/";
    readonly List<string> log=new List<string>();
    PracticeView view;
    int failures;
    public static string Run()
    {
        var test=new FieldReview{view=Object.FindAnyObjectByType<PracticeView>()};
        if(!Application.isPlaying || !test.view || test.view.Running)throw new Exception("Start at selection");
        test.view.StartCoroutine(test.Frames());
        return "Field review in progress";
    }
    void Check(bool result,string label)
    {
        if(!result)failures++;
        log.Add((result?"pass":"FAIL")+" | "+label);
        File.WriteAllLines(ArtPipeline.Output(ArtPipeline.ProofFolder+"Field.txt"),log);
    }
    void Screenshot(string name)=>ScreenCapture.CaptureScreenshot(ArtPipeline.Output(Folder+name+".png"));
    void Place(Fighter u,GroundPoint point)
    {
        u.position=point;view.Session.Sample(u,false);
    }
    IEnumerator Frames()
    {
        try
        {
            view.Begin("Zeus",11);
            var session=view.Session;
            foreach(var f in session.Units.Skip(1))f.Brain.think=f.rootEnd=f.recovery=555;
            var p=session.Player;
            foreach(var roof in new[]{false,true})
            {
                Place(p,roof?new GroundPoint(-2,73):new GroundPoint(5,41));
                yield return new WaitForSecondsRealtime(.19f);
                var echo=view.GetComponentsInChildren<SkinnedMeshRenderer>().Where(r=>r.name=="Local silhouette").ToArray();
                Check(echo.Length==1,"Local champion is the only subject of the occlusion pass");
                // Compare the silhouette at the same pose, then restore the normal cutaway.
                bool cutaway=view.templeRoof.forceRenderingOff;
                Check(cutaway==roof,roof?"Roof reveals the peristyle":"Roof is present from outside");
                view.templeRoof.forceRenderingOff=false;
                foreach(var renderer in echo)renderer.enabled=false;
                var a=ArtPipeline.Read(view.lens,1280,720);
                foreach(var renderer in echo)renderer.enabled=true;
                var b=ArtPipeline.Read(view.lens,1280,720);
                var cols=a.GetPixels32();var lit=b.GetPixels32();
                int changed=0;
                for(int i=0;i<cols.Length;i++)if(Math.Abs(cols[i].r-lit[i].r)+Math.Abs(cols[i].g-lit[i].g)+Math.Abs(cols[i].b-lit[i].b)>40)changed++;
                if(roof)
                {
                    File.WriteAllBytes(ArtPipeline.Output(Folder+"RoofWithout.png"),a.EncodeToPNG());
                    File.WriteAllBytes(ArtPipeline.Output(Folder+"RoofWith.png"),b.EncodeToPNG());
                }
                view.templeRoof.forceRenderingOff=cutaway;
                Object.Destroy(a);Object.Destroy(b);
                Check(roof?changed>150:changed<100,(roof?"Under roof":"Open ground")+$", {changed} changed pixels at 1280 × 720");
                Screenshot(roof?"Acropolis":"Path");
                yield return null;
            }
            Place(p,new GroundPoint(0,29));
            for(int j=0;j<3;j++)Place(session.Units[j+1],p.position+new GroundPoint(-3+j*.53f,3+j*.74f));
            yield return new WaitForSecondsRealtime(.28f);
            var plates=view.hud.Tags.Children().Where(tag=>tag.resolvedStyle.display==DisplayStyle.Flex).ToArray();
            int overlaps=0;
            for(int j=0;j<plates.Length;j++)
                for(int k=0;k<j;k++)if(plates[j].worldBound.Overlaps(plates[k].worldBound))overlaps++;
            int grouped=plates.Count(q=>q.name=="unit-1"||q.name=="unit-2"||q.name=="unit-3");
            Check(grouped==3 && overlaps==0,$"{grouped} of 3 clustered labels visible, {plates.Length} total, {overlaps} overlaps");
            foreach(var plate in plates)
                foreach(var widget in view.hud.Tags.parent.Children())
                    if(widget!=view.hud.Tags && widget.resolvedStyle.display!=DisplayStyle.None &&
                       widget.worldBound.Overlaps(plate.worldBound))overlaps++;
            Check(overlaps==0,$"{overlaps} intersections with HUD controls");
            Screenshot("Cluster");
            yield return null;
            view.Choose();yield return null;
            Check(!view.templeRoof.forceRenderingOff,"Selecting a different champion restores the roof");
            foreach(var id in new[]{"Zeus","Amaterasu","Inti","Ra"})
            {
                view.Begin(id,3);
                session=view.Session;p=session.Player;
                var boss=session.Units.Single(f=>f.Kind==Camp.Boss&&f.Home.region==p.Team);
                foreach(var f in session.Units.Skip(1))
                    if(f!=boss)f.Brain.think=f.rootEnd=f.recovery=555;
                var delta=new GroundPoint(-3.65f,-2.77f);
                Place(p,boss.position+delta);p.direction=(boss.position-p.position).Unit;
                boss.ready[3]=0;
                int warns=0,impacts=0;
                session.OnNotice+=e=>{
                    if(e.subject!=boss.Id)return;
                    if(e.kind==Signal.Warning)warns++;
                    if(e.kind==Signal.Impact)impacts++;
                };
                yield return new WaitForSecondsRealtime(.49f);
                Check(boss.slot==3 && warns==1 && impacts==0 && session.Sees(p,boss),
                    $"{boss.Name} special in progress with target area at {boss.aim.x:F2}, {boss.aim.z:F2}");
                Screenshot(boss.Name);
                ArtPipeline.Capture(view.lens,1440,840,Folder+boss.Name+"Scene.png");
                yield return new WaitForSecondsRealtime(boss.Creature.warning);
                Check(impacts==1 && p.hp<p.MaxHp,$"{boss.Name} single impact, {p.MaxHp-p.hp:F2} HP lost");
                view.Choose();yield return null;
            }
        }
        finally
        {
            if(view.Running)view.Choose();
            Check(failures==0,$"Field review completed, {failures} failures");
        }
    }
}

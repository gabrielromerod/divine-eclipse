using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// Run with the CLI against the saved, open arena. Only the two reports are written.
public static class RidgeReview
{
    static void Check(bool ok,string message)
    {
        if(!ok)throw new InvalidOperationException(message);
    }
    static string Row(FormattableString s)=>s.ToString(CultureInfo.InvariantCulture);

    public static string Run()
    {
        var scene=SceneManager.GetActiveScene();
        Check(!Application.isPlaying && !scene.isDirty && scene.path==ArtPipeline.ArenaPath,"Open the saved Arena_MVP in Edit Mode.");
        var world=UnityEngine.Object.FindAnyObjectByType<ArenaWorld>();
        var cfg=ArtPipeline.PracticeAsset();
        var map=world.Map;
        var cases=new List<string>{"selection,observer,control,site,x,z,y,high,sightM,visibleAt19,visibleAt21,visibleAt24,visibleAt25,visibleInCoverAt1,basicM,h1M,h2M,ultimateM,speedMps"};
        var cover=map.sites.First(s=>s.kind=="Cover");
        var markers=new[]{"Inca.Gate.L","Inca.Junction.a","Inca.Junction.c","Inca.Pass.pass1","Inca.Junction.e","Inca.Sanctuary.shrine"};
        var seen=new HashSet<string>();
        foreach(var kit in cfg.combat.roster)
        {
            var g=new PracticeSession(map,new UnitySurface(),cfg.climate,cfg.progression,cfg.combat,kit.id,11,world.Passes());
            var concealed=g.Terrain.Sample(cover.point,g.Surface.Height(cover.point),g.Clock);
            foreach(int index in new[]{0,1})
            {
                Fighter observer=g.Units[index],other=g.Units[1-index];
                string role=index==0?"human":"AI";
                seen.Add(role+observer.Name);
                Check(g.Rival(observer,other),"Needs a rival");
                float speed=observer.Speed;
                var ranges=Enumerable.Range(0,4).Select(i=>g.Reach(observer,i)).ToArray();
                foreach(var id in markers)
                {
                    var site=map.sites.Single(s=>s.id==id);
                    observer.position=site.point;
                    g.Sample(observer,false);
                    var f=observer.ground;
                    float y=g.Surface.Height(site.point);
                    bool raised=y>=1.25f;
                    Check(f.region==2 && raised==f.high && f.sight==(raised?24:19),id+" height and sight");
                    Check(observer.Speed==speed && ranges.SequenceEqual(Enumerable.Range(0,4).Select(i=>g.Reach(observer,i))),id+" stats");
                    // Sees checks planar range and cover independently of cast obstruction.
                    bool At(int metres)
                    {
                        other.position=site.point+new GroundPoint(metres,0);
                        g.Sample(other,false);
                        Check(other.ground.cover==0,id+" covered target");
                        return g.Sees(observer,other);
                    }
                    bool a=At(19),b=At(21),c=At(24),d=At(25);
                    // Move the sampled cover condition into the sight radius to distinguish it from distance rejection.
                    bool hidden=TerrainRules.Visible(f,concealed,1,0,0);
                    Check(a && b==raised && c==raised && !d && !hidden,id+" visibility");
                    cases.Add(Row($"{kit.id},{observer.Name},{role},{id},{site.point.x},{site.point.z},{y:F4},{raised},{f.sight},{a},{b},{c},{d},{hidden},{ranges[0]},{ranges[1]},{ranges[2]},{ranges[3]},{speed}"));
                }
            }
        }
        Check(cases.Count==193 && seen.Count==32,"Expected all sixteen observers under both controls");
        string path=ArtPipeline.Polished+"HighGround.csv";
        File.WriteAllLines(ArtPipeline.Output(path),cases);
        ArtPipeline.Record("Presentation · Terrace vision","192 positions passed",path);
        return "192 player and rival observations. All four ranges and movement speed preserved.";
    }

    public static string Keys()
    {
        var results=new List<string>{"actor,clip,compression,rotationError,positionError,scaleError,fps,frames,floatCurves,denseReferenceKeys,storedKeys,sourceBytes"};
        foreach(var kit in ArtPipeline.PracticeAsset().combat.roster)
        {
            string id=kit.id;
            var importer=(ModelImporter)AssetImporter.GetAtPath(ArtPipeline.Model(id));
            Check(importer.animationCompression==ModelImporterAnimationCompression.KeyframeReduction,id+" FBX import mode");
            foreach(string move in ArtPipeline.Moves)
            {
                string file=ArtPipeline.Character(id)+"/Animations/DE_"+id+"_Anim_"+move+".anim";
                var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(file);
                Check(clip && clip.humanMotion && Mathf.Approximately(clip.frameRate,30f),file+" sampling");
                var curves=AnimationUtility.GetCurveBindings(clip);
                int frames=Mathf.RoundToInt(clip.length*clip.frameRate)+1;
                int stored=curves.Sum(b=>AnimationUtility.GetEditorCurve(clip,b).length);
                int dense=frames*curves.Length;
                Check(stored>0 && stored<=dense,file+" key count "+stored+" vs "+dense);
                long bytes=new FileInfo(Path.Combine(Application.dataPath,"..",file)).Length;
                results.Add(Row($"{id},{move},{importer.animationCompression},{importer.animationRotationError},{importer.animationPositionError},{importer.animationScaleError},{clip.frameRate},{frames},{curves.Length},{dense},{stored},{bytes}"));
            }
        }
        Check(results.Count==161,"Expected 160 clips");
        string path=ArtPipeline.Polished+"AnimationKeys.csv";
        File.WriteAllLines(ArtPipeline.Output(path),results);
        ArtPipeline.Record("Presentation · Animation keys","160 clips inspected",path);
        return "160 clips. Dense reference uses each imported float curve at every frame, including endpoints.";
    }
}

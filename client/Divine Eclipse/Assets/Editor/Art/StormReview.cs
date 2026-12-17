using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using DivineEclipse.Arena;
using DivineEclipse.Visuals;
using UnityEngine;
using Object=UnityEngine.Object;

namespace DivineEclipse.Art
{
    public static partial class ArtPipeline
    {
        static void WriteThunder(List<string> results)
        {
            const int rate=24000;
            var samples=OlympusStorm.ThunderSamples(rate);
            using var file=new BinaryWriter(File.Create(Output(Polished+"Thunder.wav")));
            file.Write("RIFF".ToCharArray());file.Write(36+rate*2);
            file.Write("WAVEfmt ".ToCharArray());file.Write(16);file.Write((short)1);
            file.Write((short)1);file.Write(rate);file.Write(rate*2);file.Write((short)2);
            file.Write((short)16);file.Write("data".ToCharArray());file.Write(rate*2);
            foreach(var f in samples)file.Write((short)(f*32767));
            float peak=samples.Max(v=>Mathf.Abs(v));
            double rms=Math.Sqrt(samples.Average(v=>v*v));
            Require(peak<.99f && rms>.01 && samples[0]==0,"thunder PCM amplitude");
            results.Add($"Thunder · {rate} Hz mono, peak {peak:F4}, RMS {rms:F4}");
        }

        public static string StormReview()
        {
            using var camera=new FrameCamera();
            var world=Object.FindAnyObjectByType<ArenaWorld>();
            var book=Load<PracticeCatalog>(CatalogPath);
            var tuning=book.settings;
            var game=new PracticeSession(world.Map,new UnitySurface(),tuning.climate,tuning.progression,tuning.combat,
                "Athena",3,world.Passes());
            foreach(var u in game.Units.Skip(1))u.rootEnd=u.recovery=u.Brain.think=999;
            var p=game.Player;
            var at=world.Map.sites.Where(s=>s.kind=="Lightning").OrderBy(s=>Math.Abs(s.point.x-12)).First();
            var live=at.point+new GroundPoint(.86f,-.91f);
            if(world.Map.OnTrail(live))live=at.point;
            var road=world.Map.sites.Where(s=>s.region==0 && s.kind=="Junction" && world.Map.OnTrail(s.point))
                .OrderBy(s=>s.point.Distance(live)).First().point;
            // Include a sheltered position in a charged zone if the site overlaps a road.
            foreach(var site in game.Map.sites.Where(s=>s.kind=="Lightning"))
            for(int x=-20;x<=20;x++)
            for(int z=-20;z<=20;z++)
            {
                var q=site.point+new GroundPoint(.2f*x,.2f*z);
                if(q.Distance(site.point)<site.radius-.01f && game.Map.OnTrail(q) && q.Distance(live)<road.Distance(live))road=q;
            }
            var clock=game.Clock;
            using var subject=new PoseSample("Athena",Prefab("Athena"));
            using var pen=new ArenaStrokes(null,book.arc);
            using var storm=new OlympusStorm(null,game.Units.Length);
            var results=new List<string>();
            var view=camera.lens;
            var feed=new List<string>{"tick,x,z,charged,trail,hp,phase,triangles,thunder"};
            void Position(GroundPoint q)
            {
                p.position=q;game.Sample(p,false);storm.Observe(game);
            }
            void Show(string capture="")
            {
                var here=SitePoint(p.position.x,p.position.z);
                subject.Sample(here,Quaternion.Euler(0,178,0),"Idle",Mathf.Repeat((float)clock.Now/2.4f,1));
                pen.Begin();storm.Begin(clock.Now,here);
                storm.Paint(0,here,clock.Now,pen,false);
                storm.Finish(clock.Now);
                int shown=pen.Triangles;
                feed.Add($"{clock.Ticks},{p.position.x:F3},{p.position.z:F3},{p.ground.charged},{p.ground.trail},{p.hp:F4},{storm.State(0)},{shown},{storm.ThunderCount}");
                if(capture=="")return;
                pen.Contact(subject.fit);pen.Finish();
                bool wide=capture=="Boundary" || capture=="Trail";
                camera.Place(here+Vector3.up*(wide?.83f:2.83f),wide?9.2f:4.04f,Iso);
                Moment(subject,view,"Storm/"+capture);
            }
            Position(live);
            Require(p.ground.charged && !p.ground.trail,"exposed storm");
            float max=p.MaxHp;
            Show("Boundary");
            for(int j=1;j<=tuning.climate.ticksPerSecond;j++)
            {
                game.Tick(default);storm.Observe(game);
                Show(j switch { 3=>"Flash", 6=>"Strike", 8=>"Fork", 13=>"Sparks", 23=>"Wind", _=>""});
                if(j==6)
                {
                    int count=storm.ThunderCount;
                    Require(storm.State(0)==OlympusStorm.Phase.Contact && count==1,"strike and one cue");
                    for(int n=0;n<4;n++)Show();
                    Require(storm.State(0)==OlympusStorm.Phase.Contact && count==storm.ThunderCount,"pause must not repeat the hit");
                }
            }
            float loss=max-p.hp;
            Require(Mathf.Abs(loss/max-.02f)<.00005f,"continuous exposure");
            results.Add($"Continuous · {loss:F4} / {max:F1} HP in 1 s ({100*loss/max:F4}%). One cue through four paused samples.");
            Position(road);
            float safe=p.hp;
            for(int i=0;i<30;i++){game.Tick(default);storm.Observe(game);Show(i==0?"Trail":"");}
            Require(p.ground.trail && p.hp==safe && storm.State(0)==OlympusStorm.Phase.Clear,"road shelter");
            results.Add($"Road · ({p.position.x:F2}, {p.position.z:F2}) charged {p.ground.charged}, trail {p.ground.trail}, loss {safe-p.hp:F4}, display {storm.State(0)}.");
            p.hp=1;Position(live);game.Tick(default);storm.Observe(game);Show();
            Require(p.hp==1,"preparation health floor");
            results.Add("Preparation · 1 HP preserved.");
            Position(road);
            while(clock.Now<tuning.climate.eventInterval-clock.Step*1.5f)clock.Advance();
            Require(clock.Event(0)==Weather.Warning,"pre-strike warning");
            Position(live);p.hp=max;game.Tick(default);storm.Observe(game);Show("Scheduled");
            Require(clock.Strike && storm.State(0)==OlympusStorm.Phase.Contact,"scheduled hit");
            var fraction=(max-p.hp)/max-tuning.climate.stormDamage*clock.Step;
            Require(Mathf.Abs(fraction-.08f)<.00005f,"regional damage");
            results.Add($"Regional · {clock.Now:F3} s, {100*fraction:F4}% plus one exposure tick.");
            WriteThunder(results);
            File.WriteAllLines(Output(Polished+"Storm.csv"),feed);
            File.WriteAllLines(Output(Polished+"Storm.txt"),results);
            return string.Join(" ",results);
        }
    }
}

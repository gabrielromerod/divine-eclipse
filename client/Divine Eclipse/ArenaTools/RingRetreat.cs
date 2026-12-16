using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DivineEclipse.Arena;
using DivineEclipse.Art;
using UnityEngine;

// Isolate one rival and a stationary champion at the relic. Advance the clock alone
// to set the initial phase. After placement, every step runs the normal simulation.
public static class RingRetreat
{
    public static string Run()
    {
        var arena = UnityEngine.Object.FindAnyObjectByType<ArenaWorld>();
        var settings = ArtPipeline.PracticeAsset();
        var rows = new List<string> {
            "rival,class,start,second,initialRadius,initialDistance,retreat,ticksToSafety,secondsToSafety,entryRadius,entryDistance,hpLost,firstHitSeconds,pass"
        };
        var names = new HashSet<string>();
        int failures = 0;
        foreach (var hero in settings.combat.roster)
        foreach (var site in arena.Map.sites)
        {
            int second = site.kind == "Boss" ? 540 : site.kind == "Village" ? 660 :
                site.kind == "Altar" ? 780 : site.kind == "Spawn" && site.id.EndsWith("_0") ? 885 : 0;
            if (second == 0) continue;
            var game = new PracticeSession(arena.Map, new UnitySurface(), settings.climate,
                settings.progression, settings.combat, hero.id, 3, arena.Passes());
            var actor = game.Units[1];
            names.Add(actor.Name);
            var clock = game.Clock;
            int rate = game.Climate.ticksPerSecond;
            while (clock.Ticks < second * rate) clock.Advance();
            foreach (var f in game.Units.Skip(2)) f.hp = 0;
            game.Player.position = default;
            actor.position = site.point;
            float originalHP = actor.hp, startRadius = clock.Radius;
            int ticks = 0;
            bool retreated = false;
            while (actor.Alive && actor.position.Length > clock.Radius && ticks < 12 * rate && !game.Finished)
            {
                game.Tick(default);
                if (++ticks == 1) retreated = actor.Brain.intent == Intent.Retreat;
            }
            float distance = actor.position.Length, radius = clock.Radius;
            float lost = originalHP - actor.hp;
            bool ok = retreated && lost > 0 && actor.Alive && distance <= radius;
            string hit = "";
            if (second == 885)
            {
                // At the last approach the rival can see a target inside. It must
                // still get to safety first, then resume combat before time runs out.
                bool held = game.Player.hp == game.Player.MaxHp;
                while (actor.Alive && !game.Finished && game.Player.hp == game.Player.MaxHp)
                    game.Tick(default);
                bool damaged = game.Player.hp < game.Player.MaxHp;
                if (damaged) hit = (clock.Now - second).ToString("F3",System.Globalization.CultureInfo.InvariantCulture);
                ok &= held && damaged && !clock.Finished;
            }
            if (!ok) failures++;
            rows.Add(FormattableString.Invariant($"{actor.Name},{actor.Stats.role},{site.id},{second},{startRadius:F3},{site.point.Length:F3},{retreated},{ticks},{(double)ticks/rate:F3},{radius:F3},{distance:F3},{lost:F3},{hit},{ok}"));
        }
        string file = ArtPipeline.ProofFolder + "RingRetreat.csv";
        File.WriteAllLines(ArtPipeline.Output(file), rows);
        string result = $"{rows.Count-1} approaches with {names.Count} champions and {failures} failures";
        ArtPipeline.Record("Practice · Eclipse retreats", result, file);
        return result;
    }
}

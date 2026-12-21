using System;
using System.Text.Json;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    /// <summary>One unit as a viewer was last told about it, in the groups the protocol 2 field mask names.</summary>
    public struct UnitState
    {
        public const int Position = 1, Facing = 2, Vitals = 4, Status = 8, Stats = 16, Identity = 32, Masked = 64;
        public const int Everything = Position | Facing | Vitals | Status | Stats | Identity;

        public double X, Z, Dx, Dz, Hp, Max, Shield;
        public int Slot, Level, Durability, Team;
        public bool Alive, Hidden, Moving, Hero, Mask;
        public string Name;

        public static UnitState Of(Fighter u, MatchCombat fight) => new UnitState
        {
            X = R(u.position.x), Z = R(u.position.z), Dx = R(u.direction.x), Dz = R(u.direction.z),
            Hp = R(u.hp), Max = R(u.MaxHp), Shield = R(u.shield), Slot = u.slot, Level = u.Xp.Level,
            Durability = u.Id < fight.Wallets.Count ? (int)CombatFrame.Durability(fight, u.Id) : 0,
            Team = u.Team, Alive = u.Alive, Hidden = u.Hidden, Moving = u.moving, Hero = u.Hero, Name = u.Name,
        };

        /// <summary>What a viewer who cannot see the unit is told: that it exists and whether it lives.</summary>
        public UnitState Concealed() => new UnitState { Mask = true, Hero = Hero, Alive = Alive };

        /// <summary>The groups that differ from what the viewer already has. Every field belongs to one group.</summary>
        public int Changes(in UnitState old)
        {
            if (Mask) return old.Mask && old.Alive == Alive ? 0 : Masked;
            // A unit coming back into view is sent whole, identity included.
            if (old.Mask) return Everything;
            int f = 0;
            if (X != old.X || Z != old.Z) f |= Position;
            if (Dx != old.Dx || Dz != old.Dz) f |= Facing;
            if (Hp != old.Hp || Shield != old.Shield) f |= Vitals;
            if (Slot != old.Slot || Moving != old.Moving || Hidden != old.Hidden || Alive != old.Alive) f |= Status;
            // Maximum health, level and armor durability change during a match and are sent when they do.
            if (Max != old.Max || Level != old.Level || Durability != old.Durability) f |= Stats;
            if (Name != old.Name || Hero != old.Hero || Team != old.Team) f |= Identity;
            return f;
        }

        public void Write(Utf8JsonWriter w, int id, int f)
        {
            w.WriteStartObject();
            w.WriteNumber("id", id);
            w.WriteNumber("f", f);
            if ((f & Masked) != 0) { w.WriteBoolean("hero", Hero); w.WriteBoolean("alive", Alive); }
            if ((f & Position) != 0) { w.WriteNumber("x", X); w.WriteNumber("z", Z); }
            if ((f & Facing) != 0) { w.WriteNumber("dx", Dx); w.WriteNumber("dz", Dz); }
            if ((f & Vitals) != 0) { w.WriteNumber("hp", Hp); w.WriteNumber("shield", Shield); }
            if ((f & Status) != 0)
            {
                w.WriteNumber("slot", Slot); w.WriteBoolean("moving", Moving);
                w.WriteBoolean("hidden", Hidden); w.WriteBoolean("alive", Alive);
            }
            if ((f & Stats) != 0) { w.WriteNumber("max", Max); w.WriteNumber("level", Level); w.WriteNumber("durability", Durability); }
            if ((f & Identity) != 0) { w.WriteString("name", Name); w.WriteBoolean("hero", Hero); w.WriteNumber("team", Team); }
            w.WriteEndObject();
        }

        private static double R(float value) => Math.Round(value, 2);
    }
}

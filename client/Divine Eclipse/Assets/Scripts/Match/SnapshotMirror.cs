using DivineEclipse.Arena;
using DivineEclipse.Net;
using UnityEngine;

namespace DivineEclipse.Match
{
    /// <summary>
    /// Copies the server's picture of the arena onto a local session that never simulates. The local
    /// session only exists so the existing visuals and HUD can read it.
    /// </summary>
    public sealed class SnapshotMirror
    {
        readonly PracticeSession game;
        readonly int[] toLocal;
        readonly GroundPoint[] goal;
        int grants;

        /// <param name="toLocal">Local unit index for each server hero index. Creatures keep their index.</param>
        public SnapshotMirror(PracticeSession game, int[] toLocal)
        {
            this.game = game;
            this.toLocal = toLocal;
            goal = new GroundPoint[game.Units.Length];
            for (int i = 0; i < goal.Length; i++) goal[i] = game.Units[i].position;
        }

        public int Local(int server) => server < toLocal.Length ? toLocal[server] : server;

        public void Apply(SnapshotMessage frame)
        {
            foreach (var row in frame.units)
            {
                int index = Local(row.id);
                if (index >= game.Units.Length) continue;
                var unit = game.Units[index];
                bool hiddenBefore = unit.masked;
                unit.masked = row.masked;
                unit.moving = row.moving;
                if (row.masked) { unit.hp = row.alive ? Mathf.Max(1,unit.hp) : 0; continue; }
                unit.revealed = row.hidden ? 0 : game.Clock.Now + .5;
                goal[index] = new GroundPoint(row.x, row.z);
                if (hiddenBefore) unit.position = goal[index];
                if (!unit.Alive && row.hp > 0) unit.position = goal[index];
                unit.direction = new GroundPoint(row.dx, row.dz);
                if(unit.Kind==Camp.Boss && row.max>0)unit.bossHealthScale=row.max/unit.Creature.hp;
                unit.hp = row.hp;
                unit.shield = row.shield;
                unit.slot = row.slot;
                if (row.hero) Level(unit, row.level);
            }
            if (frame.you?.cooldowns != null) Cooldowns(frame.you);
        }

        /// <summary>Glide each unit toward where the server last put it.</summary>
        public void Smooth(float dt)
        {
            float blend = 1 - Mathf.Exp(-18 * dt);
            for (int i = 0; i < goal.Length; i++)
            {
                var unit = game.Units[i];
                var gap = goal[i] - unit.position;
                unit.position = gap.Length > 6 ? goal[i] : unit.position + gap * blend;
                game.Sample(unit, false);
            }
        }

        void Cooldowns(YouRow you)
        {
            var me = game.Player;
            for (int i = 0; i < 4 && i < you.cooldowns.Length; i++) me.ready[i] = game.Clock.Now + you.cooldowns[i];
            if (you.xp > me.Xp.Experience)
                me.Xp.Grant("sync" + (++grants), you.xp - me.Xp.Experience);
        }

        void Level(Fighter unit, int level)
        {
            var steps = game.Awards.thresholds;
            while (unit.Xp.Level < level && unit.Xp.Level < steps.Length)
                unit.Xp.Grant("sync" + (++grants), steps[unit.Xp.Level] - unit.Xp.Experience);
        }


        public void Replay(EventRow row)
        {
            if (!System.Enum.TryParse(row.kind, out Signal kind)) return;
            int subject = Local(row.unit);
            if (subject < 0 || subject >= game.Units.Length) return;
            Fighter other = row.other >= 0 && Local(row.other) < game.Units.Length ? game.Units[Local(row.other)] : null;
            game.Emit(new Notice(kind, game.Units[subject], new GroundPoint(row.x, row.z), row.slot, row.amount, other));
        }
    }
}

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
        GroundPoint steer;
        readonly MotionWindow history=new MotionWindow();
        float latency;
        float interval=.05f, age;
        bool initialized;
        public void Steer(GroundPoint axis)=>steer=axis.Norm2>1?axis.Unit:axis;

        /// <param name="toLocal">Local unit index for each server hero index. Creatures keep their index.</param>
        public SnapshotMirror(PracticeSession game, int[] toLocal)
        {
            this.game = game;
            this.toLocal = toLocal;
            goal = new GroundPoint[game.Units.Length];
            for (int i = 0; i < goal.Length; i++) goal[i] = game.Units[i].position;
        }

        public int Local(int server) => server < toLocal.Length ? toLocal[server] : server;

        public void Apply(SnapshotMessage frame,float pingMs=0)
        {
            bool reset=!initialized||age>.35f;
            if(!reset)interval=Mathf.Lerp(interval,Mathf.Clamp(age,.033f,.12f),.2f);
            age=0;initialized=true;
            if(reset) { history.Clear(); latency=0; }
            if(pingMs>0)latency=latency<=0?pingMs:Mathf.Lerp(latency,pingMs,.22f);
            foreach (var row in frame.units)
            {
                int index = Local(row.id);
                if (index >= game.Units.Length) continue;
                var unit = game.Units[index];
                bool hiddenBefore = unit.masked;
                unit.masked = row.masked;
                unit.visibleArmor=row.masked?-1:row.durability;
                unit.moving = row.moving;
                if (row.masked) { unit.hp = row.alive ? Mathf.Max(1,unit.hp) : 0; continue; }
                unit.revealed = row.hidden ? 0 : game.Clock.Now + .5;
                goal[index] = new GroundPoint(row.x, row.z);
                if (hiddenBefore||reset) unit.position = goal[index];
                if(unit==game.Player)
                {
                    if(!row.alive||!unit.Alive||goal[index].Distance(unit.position)>2)history.Clear();
                    else
                    {
                        var recent=history.Recent(latency*.001f);
                        if(recent.Norm2>0)goal[index]=game.Surface.Move(goal[index],recent);
                    }
                }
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
            float blend=Mathf.Clamp01(dt/Mathf.Max(.001f,interval-age));
            age+=dt;
            for (int i = 0; i < goal.Length; i++)
            {
                var unit = game.Units[i];
                if(unit.masked)continue;
                var prior=unit.position;
                var gap=goal[i]-prior;
                if(unit==game.Player&&unit.Alive&&gap.Length<2)
                {
                    var delta=age<=.20f?steer*(unit.Speed*Mathf.Min(.05f,dt)):default;
                    var moved=delta.Norm2>0?game.Surface.Move(prior,delta)-prior:default;
                    history.Record(moved,dt);
                    unit.position=prior+moved;
                    goal[i]+=moved;
                    if(gap.Norm2>.000625f)
                    {
                        var adjust=MotionWindow.Correction(gap,dt);
                        var corrected=game.Surface.Move(unit.position,adjust);
                        unit.position=corrected;
                    }
                    unit.moving=moved.Norm2>.000001f;
                    if(unit.moving&&!unit.Busy)unit.direction=moved.Unit;
                }
                else unit.position=gap.Length>2?goal[i]:prior+gap*blend;
                if((unit.position-prior).Norm2==0)continue;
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

using System.Collections.Generic;

namespace DivineEclipse.Arena
{
    // Lets a match route damage into armor before health. Returns the damage left for health.
    public interface IDamageFilter
    {
        float Absorb(Fighter from,Fighter victim,float amount);
    }

    // What one human asked for since the last step: where to move and at most one cast.
    public sealed class UnitCommand
    {
        public GroundPoint move,aim;
        public int cast=-1,preferred=-1;
        public bool assist;
    }

    public enum MarkerKind { Loot, Altar, Sanctuary, Relic, LostRelic, Cache, Shop }

    // A place worth showing on the minimap. A networked match fills these from the server.
    public struct Marker
    {
        public MarkerKind kind;
        public GroundPoint at;
        public float radius;
        public bool mine;
    }

    public sealed partial class PracticeSession
    {
        public readonly List<Marker> Markers=new List<Marker>();
        // Intact armor pieces per unit (0 to 3). Only a networked match fills this.
        public int[] Armor=new int[0];
        readonly Dictionary<int,UnitCommand> commands=new Dictionary<int,UnitCommand>();

        UnitCommand Of(int unit)
        {
            if(!commands.TryGetValue(unit,out var c))commands[unit]=c=new UnitCommand();
            return c;
        }

        // Called by verified match objectives. The mirror receives the resulting XP in snapshots.
        public void ObjectiveXp(int unit,string id,int amount)
        {
            if(Versus && unit>=0 && unit<Population && Units[unit].Alive)Grant(Units[unit],id,amount);
        }

        // Where a human unit wants to walk. It repeats every step until changed.
        public void Steer(int unit,GroundPoint move)
        {
            if(Humans.Contains(unit))Of(unit).move=move;
        }

        // A cast request, consumed by the next step.
        public void Order(int unit,int slot,GroundPoint aim,bool assist,int preferred=-1)
        {
            if(!Humans.Contains(unit))return;
            var c=Of(unit);
            c.cast=slot;c.aim=aim;c.preferred=preferred;c.assist=assist;
        }

        // A client mirror of a server match replays what the server reports through the same event.
        public void Emit(Notice notice)=>OnNotice?.Invoke(notice);

        void ApplyCommands()
        {
            foreach(int id in Humans)
            {
                if(!commands.TryGetValue(id,out var c))continue;
                var u=Units[id];
                Move(u,c.move);
                if(c.cast>=0)Cast(u,c.cast,c.aim,c.assist,c.preferred);
                c.cast=-1;
            }
        }
    }
}
using System;
using System.Linq;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    [Serializable]
    public sealed class ArenaData
    {
        public string revision;
        public ArenaMap layout;
        public CombatTuning combat;
        public Climate climate;
        public ProgressionRules progression;
        public ArenaMap Map => layout;
        public Climate Climate => climate;
        public ProgressionRules Progression => progression;
        public CombatTuning Tuning => combat;
    }

    public sealed class CombatEvent
    {
        public readonly long N;
        public readonly string Kind;
        public readonly int Unit, Other, Slot;
        public readonly float Amount, X, Z;
        public CombatEvent(long n, string kind, int unit, int other, int slot, float amount, float x, float z)
        {
            N = n; Kind = kind; Unit = unit; Other = other; Slot = slot; Amount = amount; X = x; Z = z;
        }
    }

    public sealed partial class MatchCombat
    {
        // Advance by exactly one server step. No wall-clock debt is discarded on recovery.
        sealed class ReplayClock
        {
            public long Tick;
            public ReplayClock Elapsed => this;
            public double TotalSeconds => (Tick + 0.00001) / StepsPerSecond;
        }
        public void AdvanceTick()
        {
            _wall.Tick++;
            Update();
        }

    }
}

using System.Linq;
using System.Collections.Generic;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    public sealed partial class MatchCombat
    {
        private AimHistory _history;
        private MatchBot[] _bots = System.Array.Empty<MatchBot>();
        private readonly List<BotDecision> _decisions = new();
        public IReadOnlyList<BotDecision> Decisions => _decisions;
        internal void StartBots(Divine.Core.MatchEntry room)
        {
            _bots = room.Bots.Select(w => new MatchBot(this,room,IndexOf(w),_decisions.Add)).ToArray();
        }

        partial void BeforeStep()
        {
            if (Game.Surface is ServerSurface surface)
                surface.Closed = Game.Clock.Event(2) == Weather.Active;
            foreach (var bot in _bots) bot.Step();
            if (_history == null) (_history = new AimHistory(Game)).Save(Game,Steps);
        }

        partial void AfterStep() => _history.Save(Game,Steps);

        public void Submit(string wallet,int slot,GroundPoint aim,bool assist,long observed)
        {
            int index = IndexOf(wallet);
            if (index < 0 || !Game.Units[index].Alive) return;
            var u = Game.Units[index];
            var spec = u.Kit.actions[slot];
            if (spec.self || spec.shape == Shape.Aid || _history == null) { Order(wallet,slot,aim,assist); return; }
            var command = _history.Resolve(Game,u,aim,observed,Steps);
            Game.Order(index,slot,command.aim,assist || slot == 0,command.target);
        }

        public bool VisibleTo(int observer,int id)
        {
            if (observer < 0 || id < 0 || id >= Game.Units.Length) return false;
            if (observer == id) return true;
            var viewer = Game.Units[observer];
            var target = Game.Units[id];
            if (!viewer.Alive) return !target.Hidden;
            if (!target.Alive)
                return TerrainRules.Visible(viewer.ground,target.ground,viewer.position.Distance(target.position),
                    target.revealed,Game.Clock.Now);
            return Game.Sees(viewer,target);
        }
    }
}

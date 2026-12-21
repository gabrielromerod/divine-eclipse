using System.Linq;
using System.Collections.Generic;
using DivineEclipse.Arena;

namespace Divine.Combat
{
    public sealed partial class MatchCombat
    {
        private AimHistory _history;
        private UnitState[] _rows;
        private long _rowsStep = -1;

        /// <summary>Seconds until the wall clock owes this fight its next step.</summary>
        public double UntilNextStep
        {
            get
            {
                double steps = _wall.Elapsed.TotalSeconds * StepsPerSecond;
                return (System.Math.Floor(steps) + 1 - steps) / StepsPerSecond;
            }
        }

        /// <summary>Every unit's state for the current step, built once and shared by all viewers.</summary>
        public UnitState[] Rows(bool fresh = false)
        {
            if (!fresh && _rowsStep == _steps && _rows != null) return _rows;
            _rows = Game.Units.Select(u => UnitState.Of(u, this)).ToArray();
            _rowsStep = _steps;
            return _rows;
        }
        private int[] _moveSeq;
        private long[] _moveStep;
        public NetcodeOptions Net { get; set; } = new NetcodeOptions();
        public long ClampedRewinds => _history?.Clamped ?? 0;

        /// <summary>Movement with the client's own sequence number, so the reply can say how long it has applied.</summary>
        public void Steer(string wallet, GroundPoint move, int seq)
        {
            int unit = IndexOf(wallet);
            if (unit >= 0 && seq > 0)
            {
                _moveSeq ??= new int[_wallets.Count];
                _moveStep ??= new long[_wallets.Count];
                _moveSeq[unit] = seq;
                _moveStep[unit] = _steps;
            }
            Steer(wallet, move);
        }

        /// <summary>The last movement sequence applied and the steps simulated with it. Movement only, never casts.</summary>
        public (int seq, long held) MoveAck(int unit) =>
            _moveSeq == null || unit < 0 || unit >= _moveSeq.Length ? (0, 0) : (_moveSeq[unit], _steps - _moveStep[unit]);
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

        public void Submit(string wallet,int slot,GroundPoint aim,bool assist,long observed,int target = -1,int cast = 0,int fraction = 0)
        {
            int index = IndexOf(wallet);
            if (index < 0 || !Game.Units[index].Alive) return;
            var u = Game.Units[index];
            var spec = u.Kit.actions[slot];
            int hold = System.Math.Clamp(Net.CastBufferSteps,0,6);
            if (spec.self || spec.shape == Shape.Aid || _history == null)
            { Game.Order(index,slot,aim,assist || slot == 0,-1,cast,hold); return; }
            var command = _history.Resolve(Game,u,aim,observed,Steps,Net.TargetHint ? target : -1,fraction);
            Game.Order(index,slot,command.aim,assist || slot == 0,command.target,cast,hold);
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

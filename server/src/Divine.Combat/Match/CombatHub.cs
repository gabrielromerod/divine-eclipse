using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using Divine.Core;

namespace Divine.Combat
{
    /// <summary>The live fights, one per match. A fight is created when a match enters preparation.</summary>
    public sealed class CombatHub
    {
        private readonly ArenaData _data;
        private readonly Dictionary<string, GameEngine> _fights = new Dictionary<string, GameEngine>();

        public CombatHub(ArenaData data, NetcodeOptions net = null) { _data = data; Net = net ?? new NetcodeOptions(); }

        public NetcodeOptions Net { get; }

        public ArenaData Data => _data;

        private WorldMap _layout;

        /// <summary>Where everything stands in the arena. The layout never changes, so it exists before any fight does.</summary>
        public WorldMap Layout => _layout ??= new WorldMap(_data.Map);

        public MatchCombat Of(string matchId) => _fights.TryGetValue(matchId, out var fight) ? fight.Fight : null;

        private TaskCompletionSource<bool> _stepped = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        public NetStats Stats { get; } = new NetStats();

        private string _lead;

        /// <summary>
        /// Seconds until one live fight owes its next step, or null when none is live. The loop wakes on
        /// that fight's own clock, so its steps run on time. Other rooms keep a fixed offset to it.
        /// </summary>
        public double? UntilNextStep()
        {
            if (_lead == null || !_fights.ContainsKey(_lead)) _lead = _fights.Keys.FirstOrDefault();
            return _lead == null ? (double?)null : _fights[_lead].Fight.UntilNextStep;
        }

        /// <summary>Completes after the next pass over the fights, so a session can send right behind a step.</summary>
        public Task NextStep => _stepped.Task;

        /// <summary>Steps every active fight. Call it many times a second under the match lock.</summary>
        public void Update(IEnumerable<MatchEntry> matches)
        {
            try { Step(matches); }
            // Every session waits for this. A room that fails to step must not stop the frames of the others.
            finally { Signal(); }
        }

        /// <summary>Wakes the sessions. A host that steps fights itself, like the match lab, calls it after each pass.</summary>
        public void Signal()
        {
            var done = _stepped;
            _stepped = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            done.TrySetResult(true);
        }

        private void Step(IEnumerable<MatchEntry> matches)
        {
            foreach (MatchEntry entry in matches)
            {
                MatchState state = entry.Match.State;
                if (state == MatchState.Settled || state == MatchState.Cancelled) { _fights.Remove(entry.Id); continue; }
                if (state == MatchState.Open || state == MatchState.Funding) continue;
                Ensure(entry).Fight.Update();
            }
        }

        public GameEngine Ensure(MatchEntry entry, bool replay = false)
        {
            if (_fights.TryGetValue(entry.Id, out var current)) return current;
            var engine = new GameEngine(_data);
            engine.Start(new MatchStart(entry));
            // A replayed room starts with the earlier rules. Its journal then names the values it ran with.
            engine.Fight.Net = replay ? Net.For(0, false) : Net.For(Net.CastBufferSteps, Net.TargetHint);
            _fights[entry.Id] = engine;
            if (!replay) entry.Record("", "Netcode", engine.Fight.Net.Journal());
            return engine;
        }

        public void Forget(string id) => _fights.Remove(id);
    }
}

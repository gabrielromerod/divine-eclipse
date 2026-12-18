using System;
using System.Linq;
using Divine.Core;

namespace Divine.Combat
{
    public sealed class GameEngine : IGameEngine
    {
        private readonly ArenaData _data;
        private MatchEntry _room;
        public MatchCombat Fight { get; private set; }
        public MatchResult Result => _room?.Match.Result == null ? null : new MatchResult(_room);

        public GameEngine(ArenaData data) => _data = data;
        public void Start(MatchStart start)
        {
            if (_room != null) throw new InvalidOperationException("ALREADY_STARTED");
            _room = start.Room;
            var seats = _room.Match.Roster;
            Fight = new MatchCombat(_data, _room.Match, seats,
                seats.Select(w => _room.Draws[w].Champion).ToArray(), _room.Bots, new ServerSurface(_data.Grid), _data.Grid.Passes);
            Fight.StartBots(_room);
            foreach (var wallet in seats.Where(_room.Match.HasAbandoned)) Fight.Remove(wallet);
        }

        public void AdvanceStep() => Fight.AdvanceStep();
    }
}

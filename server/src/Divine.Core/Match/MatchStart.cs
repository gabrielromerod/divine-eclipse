using System.Linq;

namespace Divine.Core
{
    public sealed class MatchStart
    {
        public MatchEntry Room { get; }
        public string MatchId => Room.Id;
        public long Pot => Room.Match.Roster.Sum(w => Usdc.Ticket + Room.Match.StakeOf(w));
        public MatchStart(MatchEntry room)
        {
            Guard.Require(room.Match.Roster.Count > 0 && room.Match.Paid.Count == room.Match.Roster.Count, "NOT_FUNDED");
            Room = room;
        }
    }
}

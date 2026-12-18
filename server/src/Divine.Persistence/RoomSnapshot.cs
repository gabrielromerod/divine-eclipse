using Divine.Core;

namespace Divine.Persistence
{
    /// <summary>Immutable lobby and checkpoint. Rebuild a live fight from the ordered action stream.</summary>
    public sealed record RoomSnapshot(string Id, string Mode, MatchState State, long Created, long Started, long Now,
        long Steps, string[] Roster, string[] Paid, long[][] Pieces, string[] Champions, string[] Locked, string[] Bots,
        Dictionary<string, long> Remaining, string[] Out, string[] Standings, Dictionary<string, int> Places,
        Dictionary<string, long>? Payouts, long Reserve)
    {
        // Included in the independent snapshot checksum. The normalized journal must match this list.
        public int[]? CheckpointEvents { get; init; }
        public long[]? CheckpointTimes { get; init; }
        public static RoomSnapshot From(MatchEntry entry, long steps)
        {
            var m = entry.Match;
            var time = m.Timeline!;
            return new RoomSnapshot(entry.Id, entry.Mode, m.State, time.FundingAt, time.StartedAt, m.Now,
                steps, m.Roster.ToArray(), m.Paid.ToArray(), m.Roster.Select(m.PiecesOf).ToArray(),
                m.Roster.Select(w => entry.Draws[w].Champion).ToArray(), m.Roster.Where(entry.Picks.IsLocked).ToArray(),
                entry.Bots.ToArray(), entry.Connections.Remaining(m.Now), m.Roster.Where(m.HasAbandoned).ToArray(),
                m.FinalStandings.ToArray(), m.FinalStandings.ToDictionary(w => w, m.PlaceOf),
                m.Result?.Payouts.ToDictionary(), m.Result?.PlatformReserve ?? 0)
            {
                CheckpointEvents=m.Checkpoints.All.Select(c=>c.Events).ToArray(),
                CheckpointTimes=m.Checkpoints.All.Select(c=>c.Elapsed).ToArray()
            };
        }
    }
}

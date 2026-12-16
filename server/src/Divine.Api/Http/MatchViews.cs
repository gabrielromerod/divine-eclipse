using Divine.Core;

namespace Divine.Api.Http
{
    /// <summary>Shapes the JSON the API returns about matches.</summary>
    public static class MatchViews
    {
        public static object Describe(MatchEntry entry) => new
        {
            id = entry.Id,
            state = entry.Match.State.ToString(),
            phaseEndsAt = entry.Match.PhaseEndsAt,
            players = entry.Match.Roster.Select(wallet => new
            {
                wallet,
                champion = entry.Draws[wallet].Champion,
                pantheon = entry.Draws[wallet].Pantheon,
                stake = entry.Match.StakeOf(wallet),
                paid = entry.Match.Paid.Contains(wallet),
                alive = entry.Match.Alive.Contains(wallet),
            }),
        };

        public static object Outcome(MatchEntry entry)
        {
            Settlement result = entry.Match.Result ?? throw new InvalidOperationException("NOT_ENDED");
            return new
            {
                id = entry.Id,
                state = entry.Match.State.ToString(),
                standings = entry.Match.FinalStandings,
                payouts = result.Payouts,
                platformReserve = result.PlatformReserve,
            };
        }

        public static object Ledger(MatchEntry entry, int after) =>
            entry.Ledger.Events.Select((e, i) => new
            {
                seq = i + 1,
                eventId = e.EventId,
                type = e.Type,
                entries = e.Entries.Select(x => new { x.From, x.To, x.Amount }),
            }).Where(e => e.seq > after);

        public static object Detail(MatchEntry entry) => new
        {
            match = Describe(entry),
            balances = entry.Ledger.Snapshot(),
            events = entry.Ledger.Events.Count,
        };
    }
}

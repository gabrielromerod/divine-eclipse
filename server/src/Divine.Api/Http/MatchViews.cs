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

        public static object Outcome(MatchEntry entry, IReadOnlyDictionary<string, string>? transactions = null)
        {
            Settlement result = entry.Match.Result ?? throw new InvalidOperationException("NOT_ENDED");
            return new
            {
                id = entry.Id,
                state = entry.Match.State.ToString(),
                standings = entry.Match.FinalStandings,
                payouts = result.Payouts,
                rows = entry.Match.FinalStandings.Select((wallet, i) => new
                {
                    place = i + 1, wallet,
                    champion = entry.Draws.TryGetValue(wallet, out var d) ? d.Champion : "",
                    pantheon = entry.Draws.TryGetValue(wallet, out var q) ? q.Pantheon : "",
                    payout = result.Payouts.TryGetValue(wallet, out long p) ? p : 0L,
                }),
                platformReserve = result.PlatformReserve,
                transactions = transactions ?? new Dictionary<string, string>(),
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

        /// <summary>The finished matches a wallet played, with its place and payout.</summary>
        public static IEnumerable<object> History(MatchDirector director, string wallet) => director.Matches
            .Where(e => e.Match.Roster.Contains(wallet) && e.Match.Result != null)
            .Select(e => (object)new
            {
                id = e.Id,
                state = e.Match.State.ToString(),
                place = e.Match.FinalStandings.ToList().IndexOf(wallet) + 1,
                payout = e.Match.Result!.Payouts.GetValueOrDefault(wallet),
            });

        public static object Detail(MatchEntry entry) => new
        {
            match = Describe(entry),
            balances = entry.Ledger.Snapshot(),
            events = entry.Ledger.Events.Count,
        };
    }
}

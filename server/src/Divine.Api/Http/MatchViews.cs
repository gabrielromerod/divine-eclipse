using Divine.Core;
using Divine.Persistence;

namespace Divine.Api.Http
{
    /// <summary>Shapes the JSON the API returns about matches.</summary>
    public static class MatchViews
    {
        public static object Describe(MatchEntry entry) => new
        {
            id = entry.Id,
            mode = entry.Mode,
            difficulty = entry.Difficulty,
            now = entry.Match.Now,
            state = entry.Match.State.ToString(),
            phaseEndsAt = entry.Match.PhaseEndsAt,
            players = entry.Match.Roster.Select(wallet => new
            {
                wallet, bot = entry.Bots.Contains(wallet),
                stakeReason = entry.StakeReasons.GetValueOrDefault(wallet),
                champion = entry.Draws[wallet].Champion,
                pantheon = entry.Draws[wallet].Pantheon,
                stake = entry.Match.StakeOf(wallet),
                paid = entry.Match.Paid.Contains(wallet),
                alive = entry.Match.Alive.Contains(wallet),
                abandoned = entry.Match.HasAbandoned(wallet),
            }),
        };

        public static object Outcome(MatchEntry entry, ChainTransferLog? transfers = null)
        {
            Settlement result = entry.Match.Result ?? throw new InvalidOperationException("NOT_ENDED");
            return new
            {
                id = entry.Id,
                state = entry.Match.State.ToString(),
                mode = entry.Mode,
                endedAt = entry.EndedAt,
                standings = entry.Match.FinalStandings,
                payouts = result.Payouts,
                rows = entry.Match.FinalStandings.Select((wallet, i) => new
                {
                    place = entry.Match.PlaceOf(wallet), wallet,
                    champion = entry.Draws.TryGetValue(wallet, out var d) ? d.Champion : "",
                    pantheon = entry.Draws.TryGetValue(wallet, out var q) ? q.Pantheon : "",
                    payout = result.Payouts.TryGetValue(wallet, out long p) ? p : 0L,
                }),
                platformReserve = result.PlatformReserve,
                // A signed attempt may be waiting for confirmation. Only paid entries are receipts.
                transactions = entry.Mode == "solana" && transfers != null
                    ? transfers.Room(entry.Id)
                        .Where(t => t.Status == "paid" && !string.IsNullOrWhiteSpace(t.Signature)
                            && t.Amount > 0 && result.Payouts.GetValueOrDefault(t.Wallet) == t.Amount)
                        .ToDictionary(t => t.Wallet, t => t.Signature)
                    : new Dictionary<string, string>(),
            };
        }

        public static object Ledger(MatchEntry entry, int after) =>
            entry.Ledger.Events.Select((e, i) => new
            {
                seq = i + 1,
                eventId = e.EventId,
                type = e.Type,
                recordedAt = e.RecordedAt,
                entries = e.Entries.Select(x => new { x.From, x.To, x.Amount }),
            }).Where(e => e.seq > after);

        /// <summary>The finished matches a wallet played, with its place and payout.</summary>
        public static IEnumerable<object> History(MatchDirector director, string wallet) => director.Matches
            .Where(e => e.Match.Roster.Contains(wallet) && e.Match.Result != null)
            .OrderBy(e => e.EndedAt)
            .Select(e => (object)new
            {
                id = e.Id,
                state = e.Match.State.ToString(),
                mode = e.Mode,
                endedAt = e.EndedAt,
                abandoned = e.Match.HasAbandoned(wallet),
                champion = e.Draws[wallet].Champion,
                pantheon = e.Draws[wallet].Pantheon,
                place = e.Match.FinalStandings.Contains(wallet) ? e.Match.PlaceOf(wallet) : 0,
                payout = e.Match.Result!.Payouts.GetValueOrDefault(wallet),
            }).ToArray();

        public static object Detail(MatchEntry entry) => new
        {
            match = Describe(entry),
            balances = entry.Ledger.Snapshot(),
            events = entry.Ledger.Events.Count,
        };
    }
}

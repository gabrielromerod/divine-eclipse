using Divine.Core;

namespace Divine.Api.Http
{
    /// <summary>Limits a voluntary exit to the consequences the player actually reviewed.</summary>
    public sealed record DepartureReview(string? Kind, long? Loss, long? ProtectedArmor, long? Ticket, int? Pickups)
    {
        // MatchRoute holds the room lock through the subsequent mutation. Never trust client amounts.
        public void Check(Match game, string wallet)
        {
            if (Kind == "cancel")
            {
                if (game.State == MatchState.Cancelled ||
                    game.State == MatchState.Funding && !game.Paid.Contains(wallet)) return;
                throw new InvalidOperationException("EXIT_CHANGED");
            }

            if (Kind != "abandon" || Loss is not >= 0 || ProtectedArmor is not >= 0 ||
                Ticket != Usdc.Ticket || Pickups is not >= 0) throw new InvalidOperationException("EXIT_CHANGED");
            if (game.HasAbandoned(wallet)) return; // an acknowledged retry cannot move money twice
            if (!game.Live || !game.Alive.Contains(wallet)) throw new InvalidOperationException("EXIT_CHANGED");

            long armor = game.Economy.Balance(Accounts.Armor(wallet));
            long intact = Math.Min(armor, game.StakeOf(wallet));
            long earnings = game.Economy.Balance(Accounts.Earnings(wallet));
            int items = game.Objectives.Loot.Count(x => x.Carrier == wallet && x.State == LootState.Carried);
            if (ProtectedArmor != intact || Loss != earnings + (armor - intact) || Pickups != items)
                throw new InvalidOperationException("EXIT_CHANGED");
        }
    }
}

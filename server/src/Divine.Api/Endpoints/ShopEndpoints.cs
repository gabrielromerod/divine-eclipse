using Divine.Api.Http;
using Divine.Combat;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>The shop as one player sees it right now: what is for sale, where, and whether they can buy.</summary>
    public static class ShopEndpoints
    {
        public static void MapShop(this IEndpointRouteBuilder app)
        {
            app.MapGet("/matches/{id}/shop", (string id, HttpContext http, AuthService auth, MatchDirector director, CombatHub hub) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) =>
                {
                    long earnings = entry.Ledger.Balance(Accounts.Earnings(wallet));
                    long armor = entry.Match.Economy.ArmorValue(wallet);
                    bool atShop = ShopRule.IsAtShop(hub, id, wallet);
                    return Results.Ok(new
                    {
                        atShop,
                        earnings,
                        armor,
                        armorCap = Lamports.MaxArmor,
                        pantheon = entry.Draws[wallet].Pantheon,
                        items = Shop.Items.Select(i => new
                        {
                            id = i.Id, name = ShopCatalog.NameFor(entry.Draws[wallet].Pantheon, i.Id), price = i.Price,
                            canBuy = atShop && earnings >= i.Price && armor + i.Price <= Lamports.MaxArmor,
                            why = !atShop ? "NOT_AT_SHOP" : earnings < i.Price ? "BALANCE_SHORT" : armor + i.Price > Lamports.MaxArmor ? "CAP_REACHED" : "",
                        }),
                        locations = hub.Layout.Shops.Select(s => new { id = s.Id, x = s.Point.x, z = s.Point.z, radius = s.Radius + 3f }),
                    });
                }));
        }
    }
}

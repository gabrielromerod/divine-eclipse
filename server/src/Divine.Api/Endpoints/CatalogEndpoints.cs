using Divine.Api.Http;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>What exists in the game and what the armor screen shows. The catalogs are public; the armor preview is the caller's own.</summary>
    public static class CatalogEndpoints
    {
        public static void MapCatalog(this IEndpointRouteBuilder app)
        {
            app.MapGet("/catalog/armor", () => Results.Ok(ArmorCatalog.Items.Select(i => new
                { id = i.Id, pantheon = i.Pantheon, piece = i.Piece.ToString(), name = i.Name, lore = i.Lore })));

            app.MapGet("/catalog/plates", () => Results.Ok(ShopCatalog.Items.Select(p => new
                { id = p.Id, pantheon = p.Pantheon, tier = p.Tier, name = p.Name, price = p.Price })));
        }
    }
}

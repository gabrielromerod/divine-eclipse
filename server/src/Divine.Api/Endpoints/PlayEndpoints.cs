using Divine.Api.Http;
using Divine.Api.Realtime;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>What a player does and sees during play: forge, contracts, split talks, loot and relic.</summary>
    public static class PlayEndpoints
    {
        public static void MapPlay(this IEndpointRouteBuilder app)
        {
            app.MapPost("/matches/{id}/armor/buy", (string id, BuyArmorRequest body, HttpContext http, AuthService auth, MatchDirector director, Divine.Combat.CombatHub hub) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) =>
                {
                    if (string.IsNullOrWhiteSpace(body.PurchaseId)) throw new ArgumentException("purchaseId");
                    Divine.Combat.ShopRule.Require(hub, id, wallet);
                    entry.Match.BuyArmor(body.PurchaseId, wallet, body.Amount);
                    RoomCommand.Save(entry, wallet, "ForgeStart", new { purchaseId = body.PurchaseId, amount = body.Amount });
                    return Results.Ok(new
                    {
                        armor = entry.Match.Economy.ArmorValue(wallet),
                        earnings = entry.Ledger.Balance(Accounts.Earnings(wallet)),
                    });
                }));

            app.MapGet("/matches/{id}/contracts", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) =>
                    Results.Ok(entry.Match.Objectives.ContractsFor(wallet).Select(ObjectiveViews.Contract))));

            app.MapPost("/matches/{id}/contracts/{contractId}/accept", (string id, string contractId, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) =>
                {
                    entry.Match.Objectives.Accept(contractId, wallet);
                    RoomCommand.Save(entry, wallet, "ContractAccept", new { contractId });
                    return Results.Ok(ObjectiveViews.Contract(entry.Match.Objectives.Contracts.Single(c => c.Id == contractId)));
                }));

            app.MapPost("/matches/{id}/contracts/{contractId}/coop/propose", (string id, string contractId, ProposeSplitRequest body,
                HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) =>
                {
                    entry.Match.Objectives.ProposeSplit(contractId, wallet, body.Shares);
                    RoomCommand.Save(entry, wallet, "CoopPropose", new { contractId, shares = body.Shares });
                    return Results.Ok(new { status = "proposed" });
                }));

            app.MapPost("/matches/{id}/contracts/{contractId}/coop/respond", (string id, string contractId, RespondSplitRequest body,
                HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, wallet) =>
                {
                    var status = entry.Match.Objectives.RespondSplit(contractId, wallet, body.Agree);
                    RoomCommand.Save(entry, wallet, "CoopRespond", new { contractId, agree = body.Agree });
                    return Results.Ok(new { status = status.ToString() });
                }));

            app.MapGet("/matches/{id}/loot", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, _) =>
                    Results.Ok(entry.Match.Objectives.Loot.Select(ObjectiveViews.Loot))));

            app.MapGet("/matches/{id}/relic", (string id, HttpContext http, AuthService auth, MatchDirector director) =>
                MatchRoute.AsPlayer(http, auth, director, id, (entry, _) =>
                    Results.Ok(ObjectiveViews.Relic(entry.Match.Objectives))));
        }
    }
}

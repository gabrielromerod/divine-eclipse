using Divine.Api.Chain;
using Divine.Api.Http;
using Divine.Core;
using Divine.Persistence;

namespace Divine.Api.Endpoints
{
    public static class ProofEndpoints
    {
        public static void MapProofs(this IEndpointRouteBuilder app)
        {
            app.MapGet("/matches/{id}/proof",(string id,HttpContext http,AuthService auth,MatchDirector director,ProofView views)=>
                MatchRoute.AsPlayer(http,auth,director,id,(e,w)=>Results.Ok(views.Describe(id,w,
                    e.Match.Result?.Payouts.GetValueOrDefault(w)??0))));
            app.MapGet("/operator/settlements/alerts",(HttpContext http,IConfiguration config,ProofStore proofs)=>
            {
                http.RequireOperator(config);
                return Results.Ok(proofs.Alerts());
            });
            app.MapPost("/operator/settlements/{id}/{action}",(string id,string action,HttpContext http,
                IConfiguration config,ProofPolicy policy)=>
            {
                http.RequireOperator(config);
                if(action is not ("release" or "cancel"))throw new ArgumentException("action");
                policy.Review(id,action=="cancel",DateTimeOffset.UtcNow.ToUnixTimeSeconds());
                return Results.Accepted(value:new {id,action,state="rechecking"});
            });
        }
    }
}

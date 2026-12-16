using Divine.Core;

namespace Divine.Api.Http
{
    /// <summary>Runs an action for a signed-in player inside their own match, under the director lock.</summary>
    public static class MatchRoute
    {
        public static IResult AsPlayer(HttpContext http, AuthService auth, MatchDirector director, string id,
            Func<MatchEntry, string, IResult> action)
        {
            string wallet = http.Wallet(auth);
            return director.Run(() => action(RequestContext.MemberMatch(director, id, wallet), wallet));
        }

        /// <summary>Runs an action on any match with the operator key.</summary>
        public static IResult AsOperator(HttpContext http, IConfiguration config, MatchDirector director, string id,
            Func<MatchEntry, IResult> action)
        {
            http.RequireOperator(config);
            return director.Run(() => action(director.Get(id)));
        }
    }
}

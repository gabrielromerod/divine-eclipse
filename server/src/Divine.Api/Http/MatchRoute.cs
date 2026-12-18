using Divine.Core;

namespace Divine.Api.Http
{
    /// <summary>Runs an action for a signed-in player inside their own match, under the director lock.</summary>
    public static class MatchRoute
    {
        public static IResult AsPlayer(HttpContext http, AuthService auth, MatchDirector director, string id,
            Func<MatchEntry, string, IResult> action)
        {
            var user = http.Player(auth);
            return director.Run(() =>
            {
                var entry = RequestContext.MemberMatch(director, id, user.Wallet);
                if (entry.Mode != user.Mode || entry.Bots.Contains(user.Wallet)) throw new InvalidOperationException("FORBIDDEN");
                return action(entry, user.Wallet);
            });
        }

        /// <summary>Runs an action on any match with the operator key.</summary>
        public static IResult AsOperator(HttpContext http, IConfiguration config, MatchDirector director, string id,
            Func<MatchEntry, IResult> action)
        {
            http.RequireOperator(config);
            return director.Run(() => {
                var room=director.Get(id);
                if(room.Mode=="solana")throw new InvalidOperationException("FORBIDDEN");
                return action(room);
            });
        }
    }
}

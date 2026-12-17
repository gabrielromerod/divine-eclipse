using Divine.Core;

namespace Divine.Api.Http
{
    /// <summary>Reads who is calling and finds the match they ask about.</summary>
    public static class RequestContext
    {
        public static string Wallet(this HttpContext context, AuthService auth) => context.Player(auth).Wallet;

        public static StoredSession Player(this HttpContext context, AuthService auth)
        {
            string header = context.Request.Headers.Authorization.ToString();
            const string prefix = "Bearer ";
            if (!header.StartsWith(prefix, StringComparison.Ordinal)) throw new InvalidOperationException("UNAUTHORIZED");
            return auth.Identity(header.Substring(prefix.Length)) ?? throw new InvalidOperationException("UNAUTHORIZED");
        }

        public static void RequireOperator(this HttpContext context, IConfiguration config)
        {
            string expected = config["OperatorKey"] ?? "";
            string given = context.Request.Headers["X-Operator-Key"].ToString();
            if (expected.Length == 0 || given != expected) throw new InvalidOperationException("UNAUTHORIZED");
        }

        /// <summary>The match, only if the caller plays in it.</summary>
        public static MatchEntry MemberMatch(MatchDirector director, string id, string wallet)
        {
            MatchEntry entry = director.Get(id);
            if (!entry.Match.Roster.Contains(wallet)) throw new InvalidOperationException("FORBIDDEN");
            return entry;
        }
    }
}

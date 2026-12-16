using Divine.Api.Http;
using Divine.Core;

namespace Divine.Api.Endpoints
{
    /// <summary>Wallet login: issue a challenge, then exchange a signature for a session.</summary>
    public static class AuthEndpoints
    {
        public static void MapAuth(this IEndpointRouteBuilder app)
        {
            app.MapPost("/auth/challenge", (ChallengeRequest request, AuthService auth) =>
            {
                Challenge challenge = auth.Issue(request.Wallet);
                return Results.Ok(new { challenge = challenge.Text, expiresAt = challenge.ExpiresAt });
            });

            app.MapPost("/auth/verify", (VerifyRequest request, AuthService auth) =>
            {
                Session session = auth.Verify(request.Wallet, request.Challenge, request.Signature)
                    ?? throw new InvalidOperationException("BAD_SIGNATURE");
                return Results.Ok(new { token = session.Token, expiresAt = session.ExpiresAt });
            });
        }
    }
}

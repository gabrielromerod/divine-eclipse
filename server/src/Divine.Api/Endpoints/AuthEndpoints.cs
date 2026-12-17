using Divine.Api.Logging;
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

            app.MapPost("/auth/verify", (VerifyRequest request, AuthService auth, ILogger<AuthService> log) =>
            {
                Session? session = auth.Verify(request.Wallet, request.Challenge, request.Signature);
                if (session == null) { log.LogWarning("Login refused for {Wallet}: bad signature", request.Wallet.Tag()); throw new InvalidOperationException("BAD_SIGNATURE"); }
                log.LogInformation("Login ok for {Wallet}", request.Wallet.Tag());
                return Results.Ok(new { token = session.Token, expiresAt = session.ExpiresAt });
            });
        }
    }
}

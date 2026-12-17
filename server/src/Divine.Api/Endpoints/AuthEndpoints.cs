using Divine.Api.Logging;
using Divine.Api.Http;
using Divine.Core;
using Divine.Api.Composition;
using Divine.Solana;

namespace Divine.Api.Endpoints
{
    /// <summary>Wallet login: issue a challenge, then exchange a signature for a session.</summary>
    public static class AuthEndpoints
    {
        public static void MapAuth(this IEndpointRouteBuilder app)
        {
            app.MapPost("/auth/challenge", (ChallengeRequest request, AuthService auth, ChainGate gate) =>
            {
                string wallet = request.Wallet;
                if (string.IsNullOrWhiteSpace(wallet) || wallet.Length > 64 || BotRoster.IsBot(wallet)
                    || wallet.Any(c => !char.IsAsciiLetterOrDigit(c) && !"-_.".Contains(c)))
                    throw new InvalidOperationException("BAD_WALLET");
                string mode = request.Mode ?? (gate.Chain != null && SolanaSignatureVerifier.IsAddress(wallet) ? "solana" : "simulated");
                if ((mode == "solana") != SolanaSignatureVerifier.IsAddress(wallet))
                    throw new InvalidOperationException("WALLET_MODE");
                Challenge challenge = auth.Issue(wallet, mode);
                return Results.Ok(new { challenge = challenge.Text, expiresAt = challenge.ExpiresAt, mode });
            });

            app.MapPost("/auth/verify", (VerifyRequest request, AuthService auth, ILogger<AuthService> log) =>
            {
                if (string.IsNullOrEmpty(request.Wallet) || request.Wallet.Length > 64 ||
                    string.IsNullOrEmpty(request.Signature) || request.Signature.Length > 256 ||
                    string.IsNullOrEmpty(request.Challenge) || request.Challenge.Length > 128)
                    throw new InvalidOperationException("BAD_SIGNATURE");
                Session? session = auth.Verify(request.Wallet, request.Challenge, request.Signature, request.Mode);
                if (session == null) { log.LogWarning("Login refused for {Wallet}: bad signature", request.Wallet.Tag()); throw new InvalidOperationException("BAD_SIGNATURE"); }
                log.LogInformation("Login ok for {Wallet}", request.Wallet.Tag());
                return Results.Ok(new { token = session.Token, expiresAt = session.ExpiresAt });
            });
        }
    }
}

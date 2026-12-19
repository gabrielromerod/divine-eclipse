using System;

namespace Divine.Core
{
    /// <summary>
    /// Wallet login: the server issues a one-time challenge, the wallet signs it, and a valid
    /// signature earns a session token. Only the signature check is a port, so a real Solana
    /// check replaces the simulated one without touching this class.
    /// </summary>
    public sealed class AuthService
    {
        public const long ChallengeSeconds = 300;
        public const long SessionSeconds = 24 * 3600;

        private readonly IClock _clock;
        private readonly ISessionStore _store;
        private readonly ISignatureVerifier _verifier;
        private readonly RateLimiter _limiter;
        private readonly ISignatureVerifier? _devnet;

        public AuthService(IClock clock, ISessionStore store, ISignatureVerifier verifier, ISignatureVerifier? devnet = null)
        {
            _clock = clock;
            _store = store;
            _verifier = verifier;
            _devnet = devnet;
            _limiter = new RateLimiter(clock, 10, 60);
        }

        public Challenge Issue(string wallet, string mode = "simulated")
        {
            _limiter.Hit(wallet);
            if (mode != "simulated" && (mode != "solana" || _devnet == null)) throw new InvalidOperationException("MODE_UNAVAILABLE");
            string text = "Sign in to Divine Eclipse: " + Guid.NewGuid().ToString("N") +
                (mode == "solana" ? " (Solana Devnet only)" : " (simulated)");
            long expires = _clock.NowSeconds + ChallengeSeconds;
            _store.SaveChallenge(text, wallet, expires, mode);
            return new Challenge(text, expires);
        }

        /// <summary>Returns a session, or null when the challenge, wallet or signature is invalid.</summary>
        public Session? Verify(string wallet, string challenge, string signature, string? mode = null)
        {
            StoredChallenge? issued = _store.TakeChallenge(challenge);
            if (issued == null || issued.Wallet != wallet) return null;
            if (issued.ExpiresAt <= _clock.NowSeconds) throw new InvalidOperationException("CHALLENGE_EXPIRED");
            if (mode != null && issued.Mode != mode) return null;
            var proof = issued.Mode == "solana" ? _devnet : issued.Mode == "simulated" ? _verifier : null;
            if (proof == null || !proof.Verify(wallet, challenge, signature)) return null;

            string token = Guid.NewGuid().ToString("N");
            long expires = _clock.NowSeconds + SessionSeconds;
            _store.SaveSession(token, wallet, expires, issued.Mode);
            return new Session(token, expires);
        }

        /// <summary>The wallet behind a session token, or null.</summary>
        public string? Resolve(string token) => Identity(token)?.Wallet;

        public StoredSession? Identity(string token)
        {
            StoredSession? session = _store.FindSession(token);
            if (session == null || session.ExpiresAt <= _clock.NowSeconds) return null;
            if (session.Mode != "simulated" && (session.Mode != "solana" || _devnet == null)) return null;
            return session;
        }
    }
}

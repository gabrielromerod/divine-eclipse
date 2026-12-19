using System;
using System.Linq;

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

        public AuthService(IClock clock, ISessionStore store, ISignatureVerifier verifier)
        {
            _clock = clock;
            _store = store;
            _verifier = verifier;
            _limiter = new RateLimiter(clock, 10, 60);
        }

        /// <summary>An account name is 3 to 64 letters, digits, dashes or underscores. A Solana address fits the same rule.</summary>
        public static bool IsValidName(string? wallet) =>
            wallet != null && wallet.Length >= 3 && wallet.Length <= 64 && wallet.All(c => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-' || c == '_');

        public Challenge Issue(string wallet)
        {
            if (!IsValidName(wallet)) throw new ArgumentException("wallet");
            _limiter.Hit(wallet);
            string text = "Sign in to Divine Eclipse: " + Guid.NewGuid().ToString("N");
            long expires = _clock.NowSeconds + ChallengeSeconds;
            _store.SaveChallenge(text, wallet, expires);
            return new Challenge(text, expires);
        }

        /// <summary>Returns a session, or null when the challenge, wallet or signature is invalid.</summary>
        public Session? Verify(string wallet, string challenge, string signature)
        {
            StoredChallenge? issued = _store.TakeChallenge(challenge);
            if (issued == null || issued.Wallet != wallet) return null;
            if (issued.ExpiresAt < _clock.NowSeconds) throw new InvalidOperationException("CHALLENGE_EXPIRED");
            if (!_verifier.Verify(wallet, challenge, signature)) return null;

            string token = Guid.NewGuid().ToString("N");
            long expires = _clock.NowSeconds + SessionSeconds;
            _store.SaveSession(token, wallet, expires);
            return new Session(token, expires);
        }

        /// <summary>Checks a signed challenge without opening a session: used to prove the player holds a wallet.</summary>
        public bool Prove(string wallet, string challenge, string signature)
        {
            StoredChallenge? issued = _store.TakeChallenge(challenge);
            if (issued == null || issued.Wallet != wallet) return false;
            if (issued.ExpiresAt < _clock.NowSeconds) throw new InvalidOperationException("CHALLENGE_EXPIRED");
            return _verifier.Verify(wallet, challenge, signature);
        }

        /// <summary>The wallet behind a session token, or null.</summary>
        public string? Resolve(string token)
        {
            StoredSession? session = _store.FindSession(token);
            return session == null || session.ExpiresAt < _clock.NowSeconds ? null : session.Wallet;
        }
    }
}

namespace Divine.Core
{
    /// <summary>Port that stores login challenges and sessions so they survive a restart.</summary>
    public interface ISessionStore
    {
        void SaveChallenge(string challenge, string wallet, long expiresAt);

        /// <summary>Remove and return a challenge so it works once. Null when unknown.</summary>
        StoredChallenge? TakeChallenge(string challenge);

        void SaveSession(string token, string wallet, long expiresAt);

        StoredSession? FindSession(string token);
    }

    public sealed class StoredChallenge
    {
        public string Wallet { get; }
        public long ExpiresAt { get; }

        public StoredChallenge(string wallet, long expiresAt)
        {
            Wallet = wallet;
            ExpiresAt = expiresAt;
        }
    }

    public sealed class StoredSession
    {
        public string Wallet { get; }
        public long ExpiresAt { get; }

        public StoredSession(string wallet, long expiresAt)
        {
            Wallet = wallet;
            ExpiresAt = expiresAt;
        }
    }
}

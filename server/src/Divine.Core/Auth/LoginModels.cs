namespace Divine.Core
{
    /// <summary>A one-time text the wallet must sign to prove ownership.</summary>
    public sealed class Challenge
    {
        public string Text { get; }
        public long ExpiresAt { get; }

        public Challenge(string text, long expiresAt)
        {
            Text = text;
            ExpiresAt = expiresAt;
        }
    }

    /// <summary>A logged-in session.</summary>
    public sealed class Session
    {
        public string Token { get; }
        public long ExpiresAt { get; }

        public Session(string token, long expiresAt)
        {
            Token = token;
            ExpiresAt = expiresAt;
        }
    }
}

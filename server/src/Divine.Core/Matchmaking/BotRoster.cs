using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>
    /// Bots fill empty seats so a match can start without four people. A bot is an ordinary roster
    /// entry whose ticket the house pays from the test faucet, so the pot and the settlement stay exact.
    /// </summary>
    public static class BotRoster
    {
        public const string Prefix = "bot-";

        public static bool IsBot(string wallet) => wallet.StartsWith(Prefix, System.StringComparison.Ordinal);

        public static List<string> Names(string matchId, int count)
        {
            var names = new List<string>();
            for (int i = 1; i <= count; i++) names.Add($"{Prefix}{matchId}-{i}");
            return names;
        }
    }
}

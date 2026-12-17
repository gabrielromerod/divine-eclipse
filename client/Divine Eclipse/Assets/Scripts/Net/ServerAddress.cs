using UnityEngine;

namespace DivineEclipse.Net
{
    /// <summary>
    /// Where the game server is. It is chosen on the first screen and remembered, so a player on
    /// another computer can point the game at the computer that hosts the server.
    /// </summary>
    public static class ServerAddress
    {
        const string Key = "divine.server";
        public const string Default = "http://localhost:5199";

        public static string Http
        {
            get => PlayerPrefs.GetString(Key, Default).TrimEnd('/');
            set => PlayerPrefs.SetString(Key, Normalize(value));
        }

        public static string Socket(string matchId) =>
            Http.Replace("https://", "wss://").Replace("http://", "ws://") + "/ws/matches/" + matchId;

        public static string Normalize(string typed)
        {
            string text = (typed ?? "").Trim().TrimEnd('/');
            if (text.Length == 0) return Default;
            return text.Contains("://") ? text : "http://" + text;
        }
    }
}

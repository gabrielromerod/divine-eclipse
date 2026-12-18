using System;
using UnityEngine;

namespace DivineEclipse.Net
{
    public static class ServerAddress
    {
        const string Key = "divine.server";
        public const string Default = "http://127.0.0.1:5199";

        public static string Http
        {
            get => Normalize(PlayerPrefs.GetString(Key, Default));
            set => PlayerPrefs.SetString(Key, Normalize(value));
        }

        public static string Socket(string matchId)
        {
            string server=Http;
            return (server.StartsWith("https://",StringComparison.Ordinal)?"wss":"ws")+
                server.Substring(server.IndexOf(':'))+"/ws/matches/"+Uri.EscapeDataString(matchId);
        }

        // Restrict USB HTTP to loopback even on transports that bypass Android's network policy.
        public static string Normalize(string typed)
        {
            string text=(typed??"").Trim().TrimEnd('/');
            if(text.Length==0)return Default;
            bool implicitScheme=!text.Contains("://");
            if(implicitScheme)text="https://"+text;
            if(text.Contains("\\")||!Uri.TryCreate(text,UriKind.Absolute,out var u)||
               u.Scheme!="https"&&u.Scheme!="http"||u.Port<1||u.AbsolutePath!="/"||
               u.UserInfo.Length>0||u.Query.Length>0||u.Fragment.Length>0)
                throw new ArgumentException("BAD_ADDRESS");
            bool loopback=u.Host=="localhost"||u.Host=="127.0.0.1";
            if(!loopback&&u.Scheme!="https")throw new ArgumentException("BAD_ADDRESS");
            if(implicitScheme&&loopback)
                return new UriBuilder(u){Scheme="http",Port=u.IsDefaultPort?-1:u.Port}.Uri.GetLeftPart(UriPartial.Authority);
            return u.GetLeftPart(UriPartial.Authority);
        }
    }
}

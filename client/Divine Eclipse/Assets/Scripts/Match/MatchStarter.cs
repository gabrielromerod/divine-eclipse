using System.Collections.Generic;
using System.Linq;
using DivineEclipse.Net;
using DivineEclipse.Visuals;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DivineEclipse.Match
{
    /// <summary>
    /// Hands a paid match from the menu to the arena scene. The menu calls <see cref="Enter"/>; once
    /// the arena has loaded, a starter builds the mirror, opens the socket and begins the view.
    /// </summary>
    public static class MatchHandoff
    {
        public const string ArenaScene = "Arena_MVP";
        static string matchId;
        static List<PlayerRow> roster;

        public static void Enter(string id, PlayerRow[] players)
        {
            matchId = id;
            DivineEclipse.Net.Session.PendingResult = id;
            roster = players.ToList();
            SceneManager.sceneLoaded += OnLoaded;
            SceneManager.LoadScene(ArenaScene);
        }

        static void OnLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != ArenaScene || matchId == null) return;
            SceneManager.sceneLoaded -= OnLoaded;
            new GameObject("Match starter").AddComponent<MatchStarter>().Init(matchId, roster);
            matchId = null;
        }
    }

    public sealed class MatchStarter : MonoBehaviour
    {
        string id;
        List<PlayerRow> players;

        public void Init(string matchId, List<PlayerRow> roster) { id = matchId; players = roster; }

        async void Start()
        {
            var view = FindFirstObjectByType<PracticeView>();
            while (view.hud.Root == null) await Awaitable.NextFrameAsync();
            int mine = players.FindIndex(p => p.wallet == Session.Wallet);
            // Put the local player first, because the HUD always shows the first unit.
            var lineup = new List<string> { players[mine].champion };
            var toLocal = new int[players.Count];
            toLocal[mine] = 0;
            for (int s = 0, next = 1; s < players.Count; s++)
            {
                if (s == mine) continue;
                lineup.Add(players[s].champion);
                toLocal[s] = next++;
            }
            var shop = await Calls.Shop();
            var game = view.OpenMatch(lineup);
            var socket = new MatchSocket();
            await socket.Open(id, Api.Token);
            var mirror = new SnapshotMirror(game, toLocal);
            view.Link = new MatchLink(socket, game, mirror, buy => new MatchHud(view.hud.Root, buy, shop), Session.Wallet);
        }
    }
}

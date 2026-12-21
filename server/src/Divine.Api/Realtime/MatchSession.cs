using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Divine.Combat;
using Divine.Core;

namespace Divine.Api.Realtime
{
    /// <summary>
    /// One player's WebSocket on one match. The player must send Resume with a session token first.
    /// After that, client messages are applied through the match rules and the server pushes every
    /// change twice a second until the match ends.
    /// </summary>
    public sealed partial class MatchSession
    {
        private readonly WebSocket _socket;
        private readonly MatchDirector _director;
        private readonly AuthService _auth;
        private readonly CombatHub _hub;
        private long _lastEvent;
        private CombatFrame.Stream? _compact;
        private readonly string _matchId;
        private readonly SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);
        private ServerFeed? _feed;
        private string? _wallet;

        public MatchSession(WebSocket socket, MatchDirector director, AuthService auth, CombatHub hub, string matchId)
        {
            _hub = hub;
            _socket = socket;
            _director = director;
            _auth = auth;
            _matchId = matchId;
        }

        private async Task Receive(string text)
        {
            string type = "";
            try
            {
                using JsonDocument doc = JsonDocument.Parse(text);
                JsonElement message = doc.RootElement;
                type = message.GetProperty("type").GetString() ?? "";
                if (type == "Resume") await Resume(message);
                else await Apply(type, message);
            }
            catch (Exception error)
            {
                string code = error is InvalidOperationException ? error.Message.Split(':')[0] : "BAD_REQUEST";
                if (code.Length > 48 || !code.All(c => char.IsAsciiLetterUpper(c) || c == '_')) code = "BAD_REQUEST";
                await Send(new { type = "Error", code, replyTo = type, message = code });
            }
        }

        private async Task Resume(JsonElement message)
        {
            if (_wallet != null) throw new InvalidOperationException("ALREADY_CONNECTED");
            var user = _auth.Identity(message.GetProperty("token").GetString() ?? "") ?? throw new InvalidOperationException("UNAUTHORIZED");
            string wallet = user.Wallet;
            int lastSeq = message.TryGetProperty("lastSeq", out JsonElement s) ? s.GetInt32() : 0;

            var replies = _director.Run(() =>
            {
                MatchEntry entry = _director.Get(_matchId);
                if (entry.Mode != user.Mode || entry.Bots.Contains(wallet) || !entry.Match.Roster.Contains(wallet)) throw new InvalidOperationException("FORBIDDEN");
                if (entry.Match.HasAbandoned(wallet)) throw new InvalidOperationException("RESUME_EXPIRED");
                _lease = entry.Connections.Attach(wallet, entry.Match.Now);
                var feed = new ServerFeed(wallet, Math.Clamp(lastSeq, 0, entry.Ledger.Events.Count));
                // A restored room can run with other simulation values than new rooms do.
                var room = _hub.Of(_matchId)?.Net ?? _hub.Net;
                var all = new List<object> { feed.Welcome(entry, _hub.Net.For(room.CastBufferSteps, room.TargetHint)) };
                all.AddRange(feed.Poll(entry));
                if (message.TryGetProperty("compact",out var compact) && compact.ValueKind == JsonValueKind.True)
                    _compact = new CombatFrame.Stream();
                _wallet = wallet;
                _feed = feed;
                return all;
            });
            foreach (object reply in replies) await Send(reply);
        }

        private async Task Apply(string type, JsonElement message)
        {
            if (_wallet == null) throw new InvalidOperationException("UNAUTHORIZED");
            object? reply = _director.Run(() =>
            {
                var e = _director.Get(_matchId);
                if (!e.Connections.Owns(_wallet, _lease)) throw new InvalidOperationException("SESSION_REPLACED");
                return RoomCommand.Apply(type, message, e, _wallet, _hub);
            });
            if (reply != null) await Send(reply);
        }

        private async Task Pump(CancellationToken stop)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(50));
            int round = 0;
            try
            {
                while (await timer.WaitForNextTickAsync(stop) && _socket.State == WebSocketState.Open)
                {
                    if (_feed == null) continue;
                    try
                    {
                        if (!_director.Run(() => _director.Get(_matchId).Connections.Owns(_wallet!, _lease)))
                        {
                            _socket.Abort();
                            return;
                        }
                        round++;
                        if (_compact == null && round % 2 != 0) continue;
                        object? frame = _director.Run(Frame);
                        if (frame != null) await Send(frame);
                        if (round % 10 != 0) continue;
                        var news = _director.Run(() => _feed.Poll(_director.Get(_matchId)));
                        foreach (object message in news) await Send(message);
                    }
                    catch (Exception error) when (error is not OperationCanceledException && error is not WebSocketException)
                    {
                        // One bad frame must not silence the player's connection.
                        Console.Error.WriteLine("Realtime frame failed: " + error);
                    }
                }
            }
            catch (OperationCanceledException) { }
            catch (WebSocketException) { }
        }

        private object? Frame()
        {
            MatchCombat? fight = _hub.Of(_matchId);
            if (fight == null || _wallet == null) return null;
            object frame = CombatFrame.For(fight, _director.Get(_matchId).Match, _wallet, _lastEvent, _compact);
            _lastEvent = fight.Events.Count == 0 ? _lastEvent : fight.Events[^1].N;
            return frame;
        }

        private async Task Send(object message)
        {
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(message, JsonSerializerOptions.Web);
            await _sendLock.WaitAsync(_lifetime);
            try { if (_socket.State == WebSocketState.Open) await _socket.SendAsync(bytes, WebSocketMessageType.Text, true, _lifetime); }
            finally { _sendLock.Release(); }
        }
    }
}

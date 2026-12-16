using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Divine.Core;

namespace Divine.Api.Realtime
{
    /// <summary>
    /// One player's WebSocket on one match. The player must send Resume with a session token first.
    /// After that, client messages are applied through the match rules and the server pushes every
    /// change twice a second until the match ends.
    /// </summary>
    public sealed class MatchSession
    {
        private readonly WebSocket _socket;
        private readonly MatchDirector _director;
        private readonly AuthService _auth;
        private readonly string _matchId;
        private readonly SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);
        private ServerFeed? _feed;
        private string? _wallet;

        public MatchSession(WebSocket socket, MatchDirector director, AuthService auth, string matchId)
        {
            _socket = socket;
            _director = director;
            _auth = auth;
            _matchId = matchId;
        }

        public async Task Run(CancellationToken stop)
        {
            Task pump = Pump(stop);
            var buffer = new byte[16 * 1024];
            while (_socket.State == WebSocketState.Open && !stop.IsCancellationRequested)
            {
                WebSocketReceiveResult read = await _socket.ReceiveAsync(buffer, stop);
                if (read.MessageType == WebSocketMessageType.Close) break;
                await Receive(Encoding.UTF8.GetString(buffer, 0, read.Count));
            }
            await Task.WhenAny(pump, Task.Delay(1));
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
                await Send(new { type = "Error", code, replyTo = type, message = error.Message });
            }
        }

        private async Task Resume(JsonElement message)
        {
            string? wallet = _auth.Resolve(message.GetProperty("token").GetString() ?? "");
            if (wallet == null) throw new InvalidOperationException("UNAUTHORIZED");
            int lastSeq = message.TryGetProperty("lastSeq", out JsonElement s) ? s.GetInt32() : 0;

            var replies = _director.Run(() =>
            {
                MatchEntry entry = _director.Get(_matchId);
                if (!entry.Match.Roster.Contains(wallet)) throw new InvalidOperationException("FORBIDDEN");
                var feed = new ServerFeed(wallet, lastSeq);
                var all = new List<object> { feed.Welcome(entry) };
                all.AddRange(feed.Poll(entry));
                _wallet = wallet;
                _feed = feed;
                return all;
            });
            foreach (object reply in replies) await Send(reply);
        }

        private async Task Apply(string type, JsonElement message)
        {
            if (_wallet == null) throw new InvalidOperationException("UNAUTHORIZED");
            object reply = _director.Run(() => ClientMessages.Handle(type, message, _director.Get(_matchId), _wallet));
            await Send(reply);
        }

        private async Task Pump(CancellationToken stop)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(500));
            try
            {
                while (await timer.WaitForNextTickAsync(stop) && _socket.State == WebSocketState.Open)
                {
                    if (_feed == null) continue;
                    var news = _director.Run(() => _feed.Poll(_director.Get(_matchId)));
                    foreach (object message in news) await Send(message);
                }
            }
            catch (OperationCanceledException) { }
            catch (WebSocketException) { }
        }

        private async Task Send(object message)
        {
            byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(message);
            await _sendLock.WaitAsync();
            try { if (_socket.State == WebSocketState.Open) await _socket.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None); }
            finally { _sendLock.Release(); }
        }
    }
}

using System;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace DivineEclipse.Net
{
    /// <summary>
    /// The WebSocket of one match. Reading happens on a background task and every message waits in
    /// a queue, so the game thread picks them up in its own Update and never blocks.
    /// </summary>
    #if !UNITY_WEBGL || UNITY_EDITOR
    public sealed class MatchSocket : IDisposable
    {
        readonly SemaphoreSlim writing = new SemaphoreSlim(1,1);
        readonly ClientWebSocket socket = new ClientWebSocket();
        readonly ConcurrentQueue<string> inbox = new ConcurrentQueue<string>();
        readonly CancellationTokenSource stop = new CancellationTokenSource();
        public string Failure { get; private set; }
        public int Received { get; private set; }
        public string State => socket.State.ToString();
        public bool Connected => socket.State == WebSocketState.Open;

        public async Task Open(string matchId, string token, int lastSeq=0)
        {
            await socket.ConnectAsync(new Uri(ServerAddress.Socket(matchId)), stop.Token);
            _ = Listen();
            Send("{\"type\":\"Resume\",\"token\":\"" + token + "\",\"lastSeq\":"+lastSeq+"}");
        }

        public bool TryRead(out string message) => inbox.TryDequeue(out message);

        public async void Send(string json)
        {
            if (!Connected) return;
            try
            {
                await writing.WaitAsync(stop.Token);
                try { await socket.SendAsync(Encoding.UTF8.GetBytes(json), WebSocketMessageType.Text, true, stop.Token); }
                finally { writing.Release(); }
            }
            catch (Exception error) { Failure = error.Message; }
        }

        async Task Listen()
        {
            var buffer = new byte[64 * 1024];
            var text = new StringBuilder();
            try
            {
                while (!stop.IsCancellationRequested && socket.State == WebSocketState.Open)
                {
                    var read = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), stop.Token);
                    if (read.MessageType == WebSocketMessageType.Close) break;
                    text.Append(Encoding.UTF8.GetString(buffer, 0, read.Count));
                    if (!read.EndOfMessage) continue;
                    Received++;
                    inbox.Enqueue(text.ToString());
                    text.Clear();
                }
            }
            catch (Exception error) when (!(error is OperationCanceledException)) { Failure = error.Message; }
            if (Failure == null && !stop.IsCancellationRequested) Failure = "NO_CONNECTION";
        }

        public void Dispose()
        {
            stop.Cancel();
            try { socket.Dispose(); } catch (Exception) { }
        }
    }
#endif
}

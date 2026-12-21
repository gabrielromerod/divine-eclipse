using System;
using System.Collections.Concurrent;
using System.IO;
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
        int retiring;
        public bool Connected => Volatile.Read(ref retiring)==0 && socket.State == WebSocketState.Open;

        public async Task Open(string matchId, string token, int lastSeq=0,bool compact=false,int net=0)
        {
            using(var connect=CancellationTokenSource.CreateLinkedTokenSource(stop.Token))
            {
                connect.CancelAfter(TimeSpan.FromSeconds(10));
                await socket.ConnectAsync(new Uri(ServerAddress.Socket(matchId)),connect.Token);
            }
            _ = Listen();
            Send("{\"type\":\"Resume\",\"token\":\"" + token + "\",\"lastSeq\":"+lastSeq+",\"compact\":"+(compact?"true":"false")+(net>0?",\"net\":"+net:"")+"}");
        }

        public bool TryRead(out string message) => inbox.TryDequeue(out message);

        public async void Send(string json)
        {
            if (!Connected) return;
            try
            {
                await writing.WaitAsync(stop.Token);
                try { if (Connected) await socket.SendAsync(Encoding.UTF8.GetBytes(json), WebSocketMessageType.Text, true, stop.Token); }
                finally { writing.Release(); }
            }
            catch (Exception error) { Failure = error.Message; }
        }

        async Task Listen()
        {
            var buffer = new byte[64 * 1024];
            using var text = new MemoryStream();
            try
            {
                while (!stop.IsCancellationRequested && socket.State == WebSocketState.Open)
                {
                    var read = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), stop.Token);
                    if (read.MessageType == WebSocketMessageType.Close) break;
                    if(read.MessageType!=WebSocketMessageType.Text||text.Length+read.Count>1024*1024)
                        throw new InvalidDataException("BAD_RESPONSE");
                    text.Write(buffer, 0, read.Count);
                    if (!read.EndOfMessage) continue;
                    Received++;
                    inbox.Enqueue(Encoding.UTF8.GetString(text.GetBuffer(),0,(int)text.Length));
                    text.SetLength(0);
                }
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
            catch (Exception error) { Failure = error.Message; }
            if (Failure == null && Volatile.Read(ref retiring)==0) Failure = "NO_CONNECTION";
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref retiring,1)==0) _ = Retire();
        }

        async Task Retire()
        {
            // Serialize the close frame with gameplay writes and bound teardown on a lost link.
            stop.CancelAfter(1000);
            try
            {
                await writing.WaitAsync(stop.Token).ConfigureAwait(false);
                try
                {
                    if (socket.State == WebSocketState.Open || socket.State == WebSocketState.CloseReceived)
                        await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", stop.Token).ConfigureAwait(false);
                }
                finally { writing.Release(); }
            }
            catch (Exception error) when (error is WebSocketException || error is OperationCanceledException || error is InvalidOperationException) { }
            finally
            {
                stop.Cancel();
                socket.Dispose();
            }
        }
    }
#endif
}

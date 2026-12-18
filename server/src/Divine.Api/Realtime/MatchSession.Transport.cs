using System.Net.WebSockets;
using System.Text;

namespace Divine.Api.Realtime
{
    public sealed partial class MatchSession
    {
        private long _lease;
        private CancellationToken _lifetime;

        public async Task Run(CancellationToken stop)
        {
            using var life = CancellationTokenSource.CreateLinkedTokenSource(stop);
            _lifetime = life.Token;
            var pump = Pump(life.Token);
            try
            {
                var buffer = new byte[16 * 1024];
                while (_socket.State == WebSocketState.Open && !life.IsCancellationRequested)
                {
                    using var readDeadline = CancellationTokenSource.CreateLinkedTokenSource(life.Token);
                    if (_wallet == null) readDeadline.CancelAfter(TimeSpan.FromSeconds(10));
                    int length = 0;
                    while (true)
                    {
                        var read = await _socket.ReceiveAsync(buffer.AsMemory(length), readDeadline.Token);
                        if (read.MessageType != WebSocketMessageType.Text) return;
                        length += read.Count;
                        if (read.EndOfMessage) break;
                        if (length == buffer.Length) return;
                    }
                    await Receive(Encoding.UTF8.GetString(buffer, 0, length));
                }
            }
            catch (Exception ex) when (ex is OperationCanceledException or WebSocketException) { }
            finally
            {
                life.Cancel();
                if (_wallet is string w)
                    _director.Run(() =>
                    {
                        var e = _director.Get(_matchId);
                        if (e.Connections.Detach(w, _lease, e.Match.Now, e.Match.Live) && e.Match.Live)
                        {
                            _hub.Of(_matchId)?.Steer(w, default);
                            e.Record(w, "Stop", "");
                        }
                        return 0;
                    });
                await pump;
            }
        }
    }
}

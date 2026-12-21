using System.Buffers;
using System.Diagnostics;
using System.Net.WebSockets;
using System.Text.Json;
using Divine.Combat;
using Divine.Core;

namespace Divine.Api.Realtime
{
    public sealed partial class MatchSession
    {
        private readonly ArrayBufferWriter<byte> _bytes = new ArrayBufferWriter<byte>(4096);
        private Utf8JsonWriter? _json;
        private long _sentStep = -1, _began;
        private (int move, int cast, int state) _answered;

        private T Locked<T>(Func<T> read) => _hub.Net.ReadPath ? _director.Read(read) : _director.Run(read);

        private async Task Pump(CancellationToken stop)
        {
            bool aligned = _hub.Net.StepAlignedPump;
            using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(50));
            int round = 0;
            try
            {
                while (_socket.State == WebSocketState.Open)
                {
                    // Aligned, a frame leaves right behind the step it shows instead of up to 50 ms later.
                    if (aligned) await Stepped(stop);
                    else if (!await timer.WaitForNextTickAsync(stop)) break;
                    if (_feed == null) continue;
                    try
                    {
                        round++;
                        int turn = round;
                        // One lock for the lease check, the frame and the room news. None of them writes.
                        var (owns, frame, raw, news) = Locked(() => Turn(aligned, turn));
                        if (!owns) { _socket.Abort(); return; }
                        // The first protocol is still serialized outside the lock, as it always was.
                        ReadOnlyMemory<byte> built = raw ? _bytes.WrittenMemory : frame != null ? JsonSerializer.SerializeToUtf8Bytes(frame, JsonSerializerOptions.Web) : default;
                        if (built.Length > 0)
                        {
                            _hub.Stats.Frame(Stopwatch.GetTimestamp() - _began, built.Length);
                            await SendBytes(built);
                        }
                        if (news != null) foreach (object message in news) await Send(message);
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

        // The lease check and room news must go on even if no loop is stepping, so the wait is bounded.
        private async Task Stepped(CancellationToken stop)
        {
            try { await _hub.NextStep.WaitAsync(TimeSpan.FromMilliseconds(100), stop); }
            catch (TimeoutException) { }
        }

        private (bool owns, object? frame, bool raw, List<object>? news) Turn(bool aligned, int round)
        {
            MatchEntry entry = _director.Get(_matchId);
            if (!entry.Connections.Owns(_wallet!, _lease)) return (false, null, false, null);
            MatchCombat? fight = _hub.Of(_matchId);
            object? frame = null;
            bool raw = false;
            if (fight != null && Due(fight, aligned, round))
            {
                _began = Stopwatch.GetTimestamp();
                if (_v2 != null) { Compose(fight, entry); raw = true; }
                else frame = CombatFrame.For(fight, entry.Match, _wallet!, _lastEvent, _compact);
                _lastEvent = fight.Events.Count == 0 ? _lastEvent : fight.Events[^1].N;
                _sentStep = fight.Steps;
            }
            // Ledger, phase and objective news twice a second, as before.
            return (true, frame, raw, round % (aligned ? 15 : 10) == 0 ? _feed!.Poll(entry) : null);
        }

        // Twenty frames a second from thirty steps: two of every three. The third is sent too when it
        // answers this player's own input or cast, or carries an event, so those never wait a step.
        private bool Due(MatchCombat fight, bool aligned, int round)
        {
            bool slim = _compact != null || _v2 != null;
            if (!aligned) return slim || round % 2 == 0;
            long step = fight.Steps;
            if (step == _sentStep) return false;
            if (!slim) return step / 3 != _sentStep / 3;
            int mine = fight.IndexOf(_wallet!);
            var answer = mine < 0 ? (0, 0, 0) : (fight.MoveAck(mine).seq, fight.Game.CastOf(mine).id, (int)fight.Game.CastOf(mine).state);
            bool urgent = answer != _answered || fight.Events.Count > 0 && fight.Events[^1].N > _lastEvent;
            _answered = answer;
            return step % 3 != 2 || urgent || step - _sentStep >= 2;
        }

        private void Compose(MatchCombat fight, MatchEntry entry)
        {
            _bytes.ResetWrittenCount();
            if (_json == null) _json = new Utf8JsonWriter(_bytes); else _json.Reset(_bytes);
            FrameWriter.Write(_json, fight, entry.Match, _wallet!, _lastEvent, _v2!);
        }

        private async Task SendBytes(ReadOnlyMemory<byte> bytes)
        {
            await _sendLock.WaitAsync(_lifetime);
            try { if (_socket.State == WebSocketState.Open) await _socket.SendAsync(bytes, WebSocketMessageType.Text, true, _lifetime); }
            finally { _sendLock.Release(); }
        }
    }
}

using Divine.Combat;
using Divine.Core;
using Divine.Persistence;

namespace Divine.Tests
{
    public sealed partial class RoomRestoreTests
    {
        [Fact]
        public void ARestoredRoomKeepsTheCastBufferAndTargetHintItStartedWith()
        {
            Advance(120);
            _rooms.Run(() => { _hub.Update(_rooms.Matches); return 0; });
            Assert.Equal(3, _hub.Of("m1")!.Net.CastBufferSteps);
            Assert.Single(new MatchStore(_db).Actions("m1"), a => a.Kind == "Netcode");
            // The operator turns both off and restarts while the room is live.
            _net = new NetcodeOptions { CastBufferSteps = 0, TargetHint = false, InputAck = false };
            Boot();
            var fight = _hub.Of("m1")!;
            Assert.Equal(3, fight.Net.CastBufferSteps);
            Assert.True(fight.Net.TargetHint);
            // A switch that only changes what is sent applies at once.
            Assert.False(fight.Net.InputAck);
            Assert.Single(new MatchStore(_db).Actions("m1"), a => a.Kind == "Netcode");
        }

        [Fact]
        public void ARoomJournaledBeforeTheLatencyWorkReplaysWithTheEarlierRules()
        {
            Advance(120);
            _rooms.Run(() => { _hub.Update(_rooms.Matches); return 0; });
            _db.Execute("DELETE FROM room_actions WHERE kind='Netcode'");
            Boot();
            Assert.Equal(0, _hub.Of("m1")!.Net.CastBufferSteps);
            Assert.False(_hub.Of("m1")!.Net.TargetHint);
            Assert.Equal(MatchState.Combat, Seat.Match.State);
        }

        [Fact]
        public void ARoomThatFailsToStepDoesNotHoldBackTheFramesOfOthers()
        {
            var waiting = _hub.NextStep;
            IEnumerable<MatchEntry> Broken() { yield return Seat; throw new InvalidOperationException("BROKEN_ROOM"); }
            Assert.Throws<InvalidOperationException>(() => _hub.Update(Broken()));
            Assert.True(waiting.IsCompletedSuccessfully);
            Assert.False(_hub.NextStep.IsCompleted);
        }
    }
}

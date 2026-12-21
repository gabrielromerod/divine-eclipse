using Divine.Api.Recovery;
using Divine.Combat;
using Divine.Core;
using Divine.Fakes;
using Divine.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace Divine.Tests
{
    public sealed partial class RoomRestoreTests : IDisposable
    {
        private readonly SqliteDatabase _db = TestKit.Database();
        private readonly ManualClock _time = new(500);
        private readonly string[] _wallets = ["one", "two", "three", "four"];
        private MatchDirector _rooms = null!;
        private CombatHub _hub = null!;
        private SqliteCustody _bank = null!;
        private MatchEntry Seat => _rooms.Get("m1");

        private NetcodeOptions _net = new();

        private void Boot()
        {
            _bank = new SqliteCustody(_db);
            _hub = new CombatHub(ArenaData.Load(), _net);
            var store = new MatchStore(_db);
            var history = new SqliteMatchHistory(_db);
            _rooms = new MatchDirector(_time, _bank, id => new SqliteLedger(_db, id), new SqliteProfileStore(_db),
                _bank, 0, store.NextAfter, history);
            _rooms.UseStore(new RoomRuntime(store, _hub, _time, new ConfigurationBuilder().Build()));
            new RoomRestore(store, _db, _bank, _hub, _time, history, NullLogger<RoomRestore>.Instance).Load(_rooms);
        }

        public RoomRestoreTests()
        {
            Boot();
            _rooms.Run(() =>
            {
                foreach (var w in _wallets) { _bank.Grant(w, 10_000_000, "test"); _rooms.Enqueue(w, 0); }
                Seat.Match.SetLoadout("one", [0, 3_000_000, 0]);
                Seat.Picks.Pick("one", "Athena");
                foreach (var w in _wallets.Reverse()) Seat.Match.Pay(w);
                foreach (var w in _wallets) Seat.Connections.Attach(w, Seat.Match.Now);
                return 0;
            });
        }

        private void Advance(int seconds)
        {
            _time.Advance(seconds);
            _rooms.Run(() => { _rooms.Tick(); return 0; });
        }
        [Fact]
        public void OldSocketCannotEraseTheReplacement()
        {
            var c = Seat.Connections;
            long old = c.Attach("two", 500);
            long current = c.Attach("two", 501);
            Assert.False(c.Detach("two", old, 502));
            Assert.True(c.Owns("two", current));
            Assert.True(c.Detach("two", current, 503));
            Assert.Equal("RESUME_EXPIRED", Assert.Throws<InvalidOperationException>(() => c.Attach("two", 563)).Message);
        }
        [Fact]
        public void CombatStartsWithThreeConnectedAndOneOfflineAtCrash()
        {
            Advance(120);
            var game = Seat.Match;
            var c = Seat.Connections;
            c.Detach("one", c.Attach("one", game.Now), game.Now);
            Advance(19);
            long remaining = game.Objectives.Contracts[0].ExpiresAt - game.Now;
            var initial = Seat.Ledger.Events.Select(e => e.EventId).ToList();
            _time.Advance(600);
            Boot();
            game = Seat.Match;
            Assert.Equal(139, game.Elapsed);
            Assert.Equal(remaining, game.Objectives.Contracts[0].ExpiresAt - game.Now);
            Assert.Equal("Athena", Seat.Draws["one"].Champion);
            Assert.True(Seat.Picks.IsLocked("one"));
            Assert.Equal(5_000_000, _bank.WalletBalance("one"));
            Assert.Equal(initial, Seat.Ledger.Events.Select(e => e.EventId));
            var left = Seat.Connections.Remaining(game.Now);
            Assert.Equal(41, left["one"]);
            Assert.Equal(60, left["three"]);
            Advance(40);
            Assert.False(game.HasAbandoned("one"));
            Advance(1);
            Assert.True(game.HasAbandoned("one"));
            Seat.Connections.Attach("two", game.Now);
            Advance(19);
            Assert.Equal(MatchState.Settled, game.State);
            Assert.Equal("two", game.FinalStandings.Single());
            Assert.Equal(3_000_000, game.Result!.Payouts["one"]);
            game.Economy.AssertClosed();
            long sum = _bank.TotalInWallets();
            Boot();
            Assert.Equal(sum, _bank.TotalInWallets());
            Assert.Equal(MatchState.Settled, Seat.Match.State);
            Assert.Equal(1, new SqliteProfileStore(_db).Wins("two"));
        }
        [Theory]
        [InlineData(601, false)]
        [InlineData(9, true)]
        public void TooLongOrUnsafeCancelsWithoutForfeitAndReturnsAllStakes(int down, bool mismatch)
        {
            Advance(120);
            if (mismatch) _db.Execute("UPDATE ledger_events SET type='unexpected' WHERE seq=1");
            _time.Advance(down);
            Boot();
            Assert.Equal(MatchState.Cancelled, Seat.Match.State);
            Assert.Equal(0, Seat.Match.Result!.PlatformReserve);
            Assert.DoesNotContain(Seat.Ledger.Events, e => e.Type == "forfeit");
            var summary = new SqliteMatchHistory(_db).Recent("one",10).Single();
            Assert.Equal("Cancelled", summary.State);
            Assert.All(summary.Seats, s => Assert.Equal(0,s.Place));
            Assert.Equal(summary.EndedAt, Seat.EndedAt);
            Assert.Equal(0, new SqliteMatchHistory(_db).Stats("one").Matches);
            Assert.All(_wallets, w => Assert.Equal(10_000_000, _bank.WalletBalance(w)));
            Seat.Match.Economy.AssertClosed();
            _time.Advance(19);
            Boot();
            Assert.Equal(summary.EndedAt, Seat.EndedAt);
            Assert.Equal(40_000_000, _bank.TotalInWallets());
            Assert.Single(Seat.Ledger.Events, e => e.Type == "cancel");
        }
        [Fact] public void MissingPrimaryRestoresOnlyTheVerifiedCopy()
        {
            Advance(36);
            _db.Execute("UPDATE room_snapshots SET snapshot='{'");
            Boot();
            Assert.Equal(MatchState.Preparation,Seat.Match.State);
            Assert.Equal(36,Seat.Match.Elapsed);
            Assert.Equal(4,Seat.Match.Paid.Count);
        }
        [Fact] public void TwoBrokenCopiesUseExactPaidManifestWithoutForfeiting()
        {
            Advance(16);
            _db.Execute("UPDATE room_snapshots SET snapshot='{}'; UPDATE room_backup SET snapshot='{}'");
            Boot();
            Assert.Equal(MatchState.Cancelled,Seat.Match.State);
            Assert.DoesNotContain(Seat.Ledger.Events,e=>e.Type=="forfeit");
            Assert.All(_wallets,w=>Assert.Equal(10_000_000,_bank.WalletBalance(w)));
            Boot();
            Assert.Equal(40_000_000,_bank.TotalInWallets());
        }

        public void Dispose() => _db.Dispose();
    }
}

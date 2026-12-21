using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>
    /// One match from the open lobby to settlement. It owns the phase clock and decides what each
    /// phase allows. Money moves only through <see cref="MatchEconomy"/> and the custody port.
    /// Play actions live in Match.Play.cs.
    /// </summary>
    public sealed partial class Match
    {
        private readonly IClock _clock;
        private readonly MatchRoster _roster;
        private readonly MatchStandings _standings;
        private readonly MatchCloser _closer;
        private readonly MatchFunding _funding;
        private readonly PhaseClock _phases = new PhaseClock();

        public Match(string id, int rosterSize, IClock clock, ICustodyPort custody, ILedgerPort ledger)
        {
            _clock = clock;
            _roster = new MatchRoster(rosterSize);
            _standings = new MatchStandings(_roster);
            Economy = new MatchEconomy(id, ledger);
            Objectives = new Objectives(Economy, ObjectiveWiring());
            Checkpoints = new CheckpointLog(ledger);
            _closer = new MatchCloser(id, custody, Economy, _standings, Objectives);
            _funding = new MatchFunding(id, custody, Economy, _roster);
        }

        public MatchState State { get; private set; }
        public MatchEconomy Economy { get; }
        public Objectives Objectives { get; }
        public CheckpointLog Checkpoints { get; }
        public Settlement? Result => _closer.Last?.Settlement;
        public IReadOnlyList<string> FinalStandings => _closer.Last?.Standings ?? new List<string>();
        public IReadOnlyList<string> Roster => _roster.Players;
        public IReadOnlyCollection<string> Paid => _roster.Paid;
        public IReadOnlyList<string> Alive => _standings.Alive;
        public long Elapsed => _phases.Elapsed(_clock.NowSeconds);
        public long PhaseEndsAt => _phases.EndsAt(State);
        public bool HasAbandoned(string player) => _standings.HasAbandoned(player);
        public bool CanFinish => State == MatchState.Ending && (Alive.Count <= 1 || _standings.Ranked);
        public int PlaceOf(string player) => _standings.Place(player, FinalStandings);
        public long StakeOf(string player) => _roster.StakeOf(player);

        /// <summary>The value on each armor slot of a player.</summary>
        public long[] PiecesOf(string player) => _roster.PiecesOf(player);

        /// <summary>Chooses the item on each slot before paying. The stake becomes the sum of the three.</summary>
        public void SetLoadout(string player, long[] pieces)
        {
            Guard.Require(State == MatchState.Funding, "WRONG_STATE");
            Guard.Require(_roster.Contains(player), "NOT_IN_ROSTER");
            Guard.Require(!_roster.HasPaid(player), "ALREADY_PAID");
            ArmorTiers.Validate(pieces);
            _roster.SetLoadout(player, pieces);
        }

        // Absolute deadline from room creation, never extended by retries.
        public void FundingWindow(long seconds)
        {
            Guard.Require(State == MatchState.Funding, "WRONG_STATE");
            _phases.FundingWindow(seconds);
        }

        public void Join(string player, long stake)
        {
            Guard.Require(State == MatchState.Open, "WRONG_STATE");
            if (_roster.Contains(player)) return;
            _roster.Add(player, stake);
            if (!_roster.IsFull) return;
            State = MatchState.Funding;
            _phases.StartFunding(_clock.NowSeconds);
        }

        /// <summary>The player pays the ticket plus the stake. Returns the custody result.</summary>
        public CollectStatus Pay(string player)
        {
            Guard.Require(State == MatchState.Funding, "WRONG_STATE");
            Guard.Require(_roster.Contains(player), "NOT_IN_ROSTER");
            CollectStatus status = _funding.Pay(player);
            if (status != CollectStatus.Collected && status != CollectStatus.AlreadyCollected) return status;
            if (_roster.AllPaid) BeginPreparation();
            return status;
        }

        private void BeginPreparation()
        {
            Economy.StartMatch(Roster);
            State = MatchState.Preparation;
            _phases.StartMatch(_clock.NowSeconds);
            Timeline?.Started();
        }

        /// <summary>Advance the phase and the objectives from the clock. Safe to repeat.</summary>
        public void Tick()
        {
            MatchState next = _phases.Next(State, _clock.NowSeconds, _standings.Alive.Count);
            if (next == MatchState.Cancelled) { Cancel(); return; }
            if (next != State) EnterPhase(next);
            if (!IsPlaying) return;
            Objectives.Tick();
            Checkpoints.Tick(_phases.Elapsed(_clock.NowSeconds));
        }

        /// <summary>Compute standings, settle the ledger once and pay the wallets.</summary>
        public Settlement Finish()
        {
            if (State == MatchState.Settled && Result != null) return Result;
            Guard.Require(State == MatchState.Ending || (InCombat && _standings.Alive.Count <= 1), "NOT_ENDED");

            Settlement result = _closer.Settle().Settlement;
            State = MatchState.Settled;
            return result;
        }

        /// <summary>A verified failure, or a player who did not pay in time. Refund everything.</summary>
        public Settlement Cancel()
        {
            if (State == MatchState.Settled || State == MatchState.Cancelled)
                return Result ?? new Settlement(new Dictionary<string, long>(), 0);
            Settlement result = _closer.Cancel().Settlement;
            State = MatchState.Cancelled;
            return result;
        }
    }
}

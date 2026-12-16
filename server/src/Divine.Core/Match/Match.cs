using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>
    /// One match from the open lobby to settlement. It owns the phase clock and decides what each
    /// phase allows. Money moves only through <see cref="MatchEconomy"/> and the custody port.
    /// </summary>
    public sealed class Match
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
            _closer = new MatchCloser(id, custody, Economy, _standings);
            _funding = new MatchFunding(id, custody, Economy, _roster);
            State = MatchState.Open;
        }

        public MatchState State { get; private set; }
        public MatchEconomy Economy { get; }
        public Settlement? Result => _closer.Last?.Settlement;
        public IReadOnlyList<string> FinalStandings => _closer.Last?.Standings ?? new List<string>();
        public IReadOnlyList<string> Roster => _roster.Players;
        public IReadOnlyCollection<string> Paid => _roster.Paid;
        public IReadOnlyList<string> Alive => _standings.Alive;
        public long PhaseEndsAt => _phases.EndsAt(State);
        public long StakeOf(string player) => _roster.StakeOf(player);

        private bool InCombat => State == MatchState.Combat || State == MatchState.SuddenDeath;
        private bool IsPlaying => State == MatchState.Preparation || InCombat;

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
            Economy.StartMatch();
            State = MatchState.Preparation;
            _phases.StartMatch(_clock.NowSeconds);
        }

        /// <summary>Advance the phase from the clock. Call it often. It is safe to repeat.</summary>
        public void Tick()
        {
            MatchState next = _phases.Next(State, _clock.NowSeconds, _standings.Alive.Count);
            if (next == State) return;
            if (next == MatchState.Cancelled) { Cancel(); return; }

            State = next;
            if (next != MatchState.Combat) return;
            _standings.EliminateAbandoned();
            CheckForWinner();
        }

        public void BreakArmor(string victim, ArmorPiece piece, IReadOnlyList<Attacker> attackers)
        {
            Guard.Require(InCombat, "NOT_COMBAT");
            Economy.BreakPiece(victim, piece, attackers);
        }

        public void Eliminate(string victim, string eliminator)
        {
            Guard.Require(InCombat, "NOT_COMBAT");
            if (_standings.IsOut(victim)) return;
            Economy.Eliminate(victim, eliminator);
            _standings.MarkEliminated(victim);
            CheckForWinner();
        }

        public void BuyArmor(string purchaseId, string player, long amount)
        {
            Guard.Require(IsPlaying, "WRONG_STATE");
            Economy.BuyArmor(purchaseId, player, amount);
        }

        public void CreditContract(string sourceId, string player, long amount)
        {
            Guard.Require(IsPlaying, "WRONG_STATE");
            Economy.CreditEarning(sourceId, Accounts.Contracts, player, amount);
        }

        /// <summary>Voluntary exit or a missed 60-second reconnect window.</summary>
        public void Abandon(string player)
        {
            Guard.Require(IsPlaying, "WRONG_STATE");
            if (_standings.HasAbandoned(player)) return;
            Economy.Forfeit(player);
            _standings.MarkAbandoned(player);
            if (!InCombat) return;
            _standings.MarkEliminated(player);
            CheckForWinner();
        }

        public void SetTiebreak(IReadOnlyList<string> survivorsBestFirst) => _standings.SetTiebreak(survivorsBestFirst);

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

        private void CheckForWinner()
        {
            if (InCombat && _standings.Alive.Count <= 1) State = MatchState.Ending;
        }
    }
}

using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>The actions players and the server perform while a match is being played.</summary>
    public sealed partial class Match
    {
        private bool InCombat => State == MatchState.Combat || State == MatchState.SuddenDeath;
        private bool IsPlaying => State == MatchState.Preparation || InCombat;

        private ObjectiveContext ObjectiveWiring() => new ObjectiveContext
        {
            Now = () => _clock.NowSeconds,
            Elapsed = () => _phases.Elapsed(_clock.NowSeconds),
            IsPlaying = () => IsPlaying,
            CanAct = player => _roster.Contains(player) && !_standings.IsOut(player),
            RosterOrder = () => _roster.Players,
        };

        private void EnterPhase(MatchState next)
        {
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

        public void Eliminate(string victim, string? eliminator)
        {
            Guard.Require(InCombat, "NOT_COMBAT");
            if (_standings.IsOut(victim)) return;
            Economy.Eliminate(victim, eliminator);
            _standings.MarkEliminated(victim);
            Objectives.PlayerOut(victim);
            CheckForWinner();
        }

        /// <summary>Spend earnings on armor. Armor is bought at a sanctuary forge during play.</summary>
        public void BuyArmor(string purchaseId, string player, long amount)
        {
            Guard.Require(IsPlaying, "WRONG_STATE");
            Guard.Require(_roster.Contains(player) && !_standings.IsOut(player), "FORBIDDEN");
            Economy.BuyArmor(purchaseId, player, amount);
        }

        /// <summary>Voluntary exit or a missed 60-second reconnect window.</summary>
        public void Abandon(string player)
        {
            Guard.Require(IsPlaying, "WRONG_STATE");
            if (_standings.HasAbandoned(player)) return;
            Economy.Forfeit(player);
            _standings.MarkAbandoned(player);
            Objectives.PlayerOut(player);
            if (!InCombat) return;
            _standings.MarkEliminated(player);
            CheckForWinner();
        }

        public void SetTiebreak(IReadOnlyList<string> survivorsBestFirst) => _standings.SetTiebreak(survivorsBestFirst);

        private void CheckForWinner()
        {
            if (InCombat && _standings.Alive.Count <= 1) State = MatchState.Ending;
        }
    }
}

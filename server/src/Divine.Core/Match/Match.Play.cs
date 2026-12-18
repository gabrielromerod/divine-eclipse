using System.Collections.Generic;
using System.Linq;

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
            Guard.Require(_roster.Contains(player), "NOT_IN_ROSTER");
            if (_standings.IsOut(player)) return;
            Economy.Forfeit(player);
            _standings.MarkAbandoned(player);
            Objectives.PlayerOut(player);
            if (!InCombat) return;
            _standings.MarkEliminated(player);
            CheckForWinner();
        }

        /// <summary>Resolve one simulation step as a group, before testing for a winner.</summary>
        public void EliminateTogether(IReadOnlyDictionary<string, string?> victims, System.Func<string, double> damage)
        {
            Guard.Require(InCombat, "NOT_COMBAT");
            var active = _standings.Alive;
            foreach (var group in active.Where(victims.ContainsKey).GroupBy(damage).OrderBy(g => g.Key))
            {
                string first = group.First();
                foreach (var victim in group.Reverse())
                {
                    if (first != victim) _standings.Tie(first, victim);
                    Economy.Eliminate(victim, victims[victim]);
                    _standings.MarkEliminated(victim);
                    Objectives.PlayerOut(victim);
                }
            }
            CheckForWinner();
        }

        public void Tie(string first, string next) => _standings.Tie(first, next);

        public void SetTiebreak(IReadOnlyList<string> survivorsBestFirst) => _standings.SetTiebreak(survivorsBestFirst);

        private void CheckForWinner()
        {
            if (InCombat && _standings.Alive.Count <= 1) State = MatchState.Ending;
        }
    }
}

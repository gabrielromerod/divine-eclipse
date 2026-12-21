namespace Divine.Core
{
    /// <summary>The phase timings of a match and the rule for moving from one phase to the next.</summary>
    internal sealed class PhaseClock
    {
        private long _fundingStart;
        private long _fundingDuration = MatchTiming.FundingSeconds;

        public void FundingWindow(long seconds) => _fundingDuration = seconds;
        private long _matchStart;
        private long _suddenDeathStart;

        public void StartFunding(long now) => _fundingStart = now;

        public void StartMatch(long now) => _matchStart = now;

        public long Elapsed(long now) => now - _matchStart;

        /// <summary>The state that follows <paramref name="state"/> at time <paramref name="now"/>.</summary>
        public MatchState Next(MatchState state, long now, int alive)
        {
            switch (state)
            {
                case MatchState.Funding:
                    return now - _fundingStart >= _fundingDuration ? MatchState.Cancelled : state;
                case MatchState.Preparation:
                    return now - _matchStart >= MatchTiming.PreparationSeconds ? MatchState.Combat : state;
                case MatchState.Combat:
                    return CombatEnded(now, alive, state);
                case MatchState.SuddenDeath:
                    return now - _suddenDeathStart >= MatchTiming.SuddenDeathSeconds ? MatchState.Ending : state;
                default:
                    return state;
            }
        }

        /// <summary>Second at which the phase ends, or 0 when no timer is running.</summary>
        public long EndsAt(MatchState state)
        {
            switch (state)
            {
                case MatchState.Funding: return _fundingStart + _fundingDuration;
                case MatchState.Preparation: return _matchStart + MatchTiming.PreparationSeconds;
                case MatchState.Combat: return _matchStart + MatchTiming.CombatEndSeconds;
                case MatchState.SuddenDeath: return _suddenDeathStart + MatchTiming.SuddenDeathSeconds;
                default: return 0;
            }
        }

        private MatchState CombatEnded(long now, int alive, MatchState state)
        {
            if (now - _matchStart < MatchTiming.CombatEndSeconds) return state;
            if (alive <= 1) return MatchState.Ending;
            _suddenDeathStart = now;
            return MatchState.SuddenDeath;
        }
    }
}

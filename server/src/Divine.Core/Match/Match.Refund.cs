using System.Collections.Generic;

namespace Divine.Core
{
    public sealed partial class Match
    {
        // Server recovery only. The caller reconciles the atomic settlement signature before entering.
        public void RefundUnsettled(string? lateSeat)
        {
            Guard.Require(State == MatchState.Cancelled || State == MatchState.Settled, "WRONG_STATE");
            if (lateSeat != null)
            {
                Guard.Require(State == MatchState.Cancelled && _roster.Contains(lateSeat), "BAD_LATE_RECEIPT");
                _roster.MarkPaid(lateSeat);
            }
            var refunds = new Dictionary<string,long>();
            foreach (string wallet in Paid) refunds[wallet] = Usdc.Ticket + StakeOf(wallet);
            _closer.Restore(new Settlement(refunds, 0), new List<string>());
            State = MatchState.Cancelled;
        }
    }
}

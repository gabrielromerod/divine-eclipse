using System;
using System.Collections.Generic;
using Divine.Core;
using Xunit;

namespace Divine.Tests
{
    public class CoopSplitTests
    {
        private static (MatchRig rig, Contract alliance) Seated()
        {
            var rig = new MatchRig();
            rig.JoinAll();
            rig.PayAll();
            Contract alliance = rig.Match.Objectives.Issue(ContractKind.DivineAlliance);
            rig.Match.Objectives.Accept(alliance.Id, "zeus");
            rig.Match.Objectives.Accept(alliance.Id, "rah");
            return (rig, alliance);
        }

        private static IReadOnlyDictionary<string, int> Shares(int zeus, int ra) =>
            new Dictionary<string, int> { { "zeus", zeus }, { "rah", ra } };

        [Fact]
        public void AnAgreedSixtyFortySplitCreditsEightyHundredAndThreeTwenty()
        {
            var (rig, alliance) = Seated();
            Objectives objectives = rig.Match.Objectives;
            objectives.ProposeSplit(alliance.Id, "zeus", Shares(60, 40));
            Assert.Equal(CoopOutcome.Locked, objectives.RespondSplit(alliance.Id, "rah", true));

            objectives.Complete(alliance.Id, "zeus");

            Assert.Equal(480_000, rig.Ledger.Balance(Accounts.Earnings("zeus")));
            Assert.Equal(320_000, rig.Ledger.Balance(Accounts.Earnings("rah")));
            Assert.Equal(0, rig.Ledger.Balance(Accounts.ContractReserve));
        }

        [Fact]
        public void SplitsMustBeTenPercentStepsThatTotalOneHundred()
        {
            var (rig, alliance) = Seated();
            foreach (var bad in new[] { Shares(55, 45), Shares(70, 40), Shares(100, 0) })
                Assert.Equal("SPLIT_INVALID", Assert.Throws<InvalidOperationException>(() =>
                    rig.Match.Objectives.ProposeSplit(alliance.Id, "zeus", bad)).Message);
        }

        [Fact]
        public void ARejectionClearsTheProposalAndNothingPaysWithoutALockedSplit()
        {
            var (rig, alliance) = Seated();
            Objectives objectives = rig.Match.Objectives;
            objectives.ProposeSplit(alliance.Id, "zeus", Shares(50, 50));
            Assert.Equal(CoopOutcome.Rejected, objectives.RespondSplit(alliance.Id, "rah", false));
            Assert.Empty(alliance.Proposal);
            Assert.Equal("SPLIT_INVALID", Assert.Throws<InvalidOperationException>(() =>
                objectives.Complete(alliance.Id, "zeus")).Message);
        }

        [Fact]
        public void EveryPartyMustHaveAcceptedTheContractAndOnlyPartiesMayAnswer()
        {
            var (rig, alliance) = Seated();
            var withStranger = new Dictionary<string, int> { { "zeus", 50 }, { "inti", 50 } };
            Assert.Equal("NOT_ACCEPTED", Assert.Throws<InvalidOperationException>(() =>
                rig.Match.Objectives.ProposeSplit(alliance.Id, "zeus", withStranger)).Message);

            rig.Match.Objectives.ProposeSplit(alliance.Id, "zeus", Shares(50, 50));
            Assert.Equal("FORBIDDEN", Assert.Throws<InvalidOperationException>(() =>
                rig.Match.Objectives.RespondSplit(alliance.Id, "inti", true)).Message);
        }
    }
}

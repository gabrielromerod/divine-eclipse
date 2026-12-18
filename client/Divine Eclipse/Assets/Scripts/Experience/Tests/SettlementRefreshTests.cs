using System;
using System.Collections.Generic;
using Divine.Core;
using NUnit.Framework;
using DivineEclipse.Net;

namespace DivineEclipse.Experience.Tests
{
    public sealed class SettlementRefreshTests
    {
        static ProofReply Confirmed()
        {
            string signature=new string('A',86);
            string url=ReceiptProof.Transaction(signature);
            return new ProofReply{status="confirmed",anchored=true,settlement=signature,settlementUrl=url,
                payout=signature,payoutUrl=url,ledgerUrl=ReceiptProof.Transaction(new string('B',87),true)};
        }

        [TestCase(Page.Results)]
        [TestCase(Page.Settlement)]
        public void AProvisionalPageCanExplainTheUpdatedRefund(Page page)
        {
            var flow=new AppFlow();
            flow.Go(Page.Home);flow.Go(page);
            Assert.That(flow.Allows(Page.Cancelled),Is.True);
            flow.Go(Page.Cancelled);
            Assert.That(flow.Here,Is.EqualTo(Page.Cancelled));
        }

        [Test]public void AConfirmedReceiptNeverHasAnOutstandingAmount()
        {
            var row=new Receipt{mode="solana",payout=450000};
            var proof=Confirmed();
            proof.pendingAmount=450000;
            Assert.Throws<InvalidOperationException>(()=>ReceiptProof.Apply(row,proof));
            Assert.That(row.complete,Is.False);
        }

        [Test]public void AZeroCreditCannotHaveAnIndividualTransfer()
        {
            var row=new Receipt{mode="solana",payout=0};
            Assert.Throws<InvalidOperationException>(()=>ReceiptProof.Apply(row,Confirmed()));
            Assert.That(row.complete,Is.False);
        }

        static Receipt Original(long stake=1000000)=>new Receipt{id="m1",mode="solana",state="Settled",
            payout=1800000+stake,price=2000000,stake=stake,breakdown=true};
        static Receipt Reviewed(long stake=1000000)
        {
            var r=Original(stake);
            r.state="Cancelled";
            r.payout=r.refund=r.price+stake;
            var p=Confirmed();p.transferId="m1:payout:player";
            ReceiptProof.Apply(r,p,"player");
            return r;
        }

        [TestCase(1000000,2800000,3000000)]
        [TestCase(0,1800000,2000000)]
        public void ReviewReplacesTheProvisionalOutcomeAndNeverTheConfirmedRefund(int stake,int before,int after)
        {
            var room=new MatchModel{Id="m1"};
            room.InstallResult(Original(stake));
            Assert.That(room.Result.payout,Is.EqualTo(before));
            Assert.Throws<InvalidOperationException>(()=>room.Transition(Phase.Cancelled,true));
            var refund=Reviewed(stake);
            room.InstallResult(refund);
            Assert.AreEqual(Phase.Cancelled,room.Phase);
            Assert.AreEqual(after,room.Result.refund);
            Assert.AreEqual(0,room.Result.Net);
            Assert.AreEqual("SERVER_FAILURE",room.Result.reason);
            Assert.Throws<InvalidOperationException>(()=>room.InstallResult(Original(stake)));
            Assert.AreSame(refund,room.Result);
        }

        [Test]public void IgnoreOldLobbyRepliesAfterConfirmedRefund()
        {
            var user=new Account{wallet="player"};
            var r=Reviewed();
            user.history.Add(r);
            user.MergeHistory(new[]{new HistoryRow{id="m1",mode="solana",state="Settled",payout=2800000}},"solana");
            Assert.AreSame(r,user.history[0]);
            Assert.AreEqual(3000000,user.history[0].refund);
        }

        [Test]public void ProofMustBelongToTheExpectedTicketAndWallet()
        {
            var r=Original();
            var p=Confirmed();p.transferId="another:payout:player";
            Assert.Throws<InvalidOperationException>(()=>ReceiptProof.Apply(r,p,"player"));
            p.transferId="m1:payout:other";
            Assert.Throws<InvalidOperationException>(()=>ReceiptProof.Apply(r,p,"player"));
            p.transferId="m1:payout:player";
            r.state="Cancelled";r.refund=r.payout;
            Assert.Throws<InvalidOperationException>(()=>ReceiptProof.Apply(r,p,"player"));
            Assert.IsFalse(r.complete);
        }

        [Test]public void PendingNumbersAreRefreshedOnlyWhenTheServerReportChanges()
        {
            var r=Original();
            var p=new ProofReply{status="held",pendingAmount=r.payout,reason="ANCHOR_MISMATCH_9"};
            Assert.IsTrue(ReceiptProof.NeedsRefresh(r,p));
            ReceiptProof.Apply(r,p);
            Assert.IsFalse(ReceiptProof.NeedsRefresh(r,p));
            Assert.IsTrue(ReceiptProof.NeedsRefresh(r,new ProofReply{pendingAmount=3000000,status="held",reason=p.reason}));
            Assert.IsTrue(ReceiptProof.NeedsRefresh(r,new ProofReply{pendingAmount=r.payout,status="delayed"}));
            Assert.IsTrue(ReceiptProof.NeedsRefresh(r,Confirmed()));
            Assert.Throws<InvalidOperationException>(()=>ReceiptProof.Apply(r,
                new ProofReply{status="delayed",pendingAmount=r.payout,payout=Confirmed().payout,payoutUrl=Confirmed().payoutUrl}));
        }

        [Test]public void NoCancellationOverrideForWrongMatchUnverifiedSimulatedOrFinal()
        {
            var room=new MatchModel{Id="m1"};
            var r=Original();
            room.InstallResult(r);
            var other=Reviewed();other.id="m2";
            Assert.Throws<InvalidOperationException>(()=>room.InstallResult(other));
            other=Reviewed();other.proof=null;
            Assert.Throws<InvalidOperationException>(()=>room.InstallResult(other));
            ReceiptProof.Apply(r,Confirmed());
            Assert.Throws<InvalidOperationException>(()=>room.InstallResult(Reviewed()));
            var mock=new MatchModel{Id="m1"};
            r=Original();r.mode="simulated";mock.InstallResult(r);
            other=Reviewed();other.mode="simulated";
            Assert.Throws<InvalidOperationException>(()=>mock.InstallResult(other));
        }

        [Test]public void ActivityShowsOnlyTheActualTransferAsPaidAfterReview()
        {
            var user=new Account{wallet="player"};
            var view=new LedgerView("player","m1","v1");
            view.Apply(1,"m1:join:player","join",new[]{
                new LedgerEntry(Accounts.External,Accounts.Pot,2000000),
                new LedgerEntry(Accounts.External,Accounts.Armor("player"),1000000)},123);
            view.Apply(2,"m1:pay","settle_payout",new[]{
                new LedgerEntry(Accounts.Earnings("player"),Accounts.External,2800000)},456);
            var old=view.Rows.Find(a=>a.type=="settlement");
            user.history.Add(Original());
            Assert.AreEqual("provisional",user.DisplayType(old));
            var r=view.Receipt(Array.Empty<string>(),new Dictionary<string,long>{{"player",3000000}},"Cancelled",457);
            r.mode="solana";
            ReceiptProof.Apply(r,Reviewed().proof,"player");
            user.history[0]=r;
            user.RecordReviewedRefund(r,"v1");user.RecordReviewedRefund(r,"v1");
            Assert.AreEqual("voided",user.DisplayType(old));
            Assert.AreEqual(1,user.activity.Count);
            Assert.AreEqual("m1:payout:player",user.activity[0].eventId);
            Assert.AreEqual("refund",user.DisplayType(user.activity[0]));
            Assert.AreEqual(3000000,user.activity[0].amount);
        }

        [Test]public void HeldEarningsAreExcludedFromProfileUntilTheWalletCreditConfirms()
        {
            var player=new Account {wallet="player"};
            var row=Original();row.place=2;row.champion="Ra";
            player.history.Add(row);
            ReceiptProof.Apply(row,new ProofReply{status="held",pendingAmount=row.payout});
            var pending=new Career(player,4);
            Assert.AreEqual(0,pending.matches);
            Assert.AreEqual(0,pending.payouts);
            Assert.AreEqual(0,pending.places[1]);
            Assert.IsNull(pending.champion);
            ReceiptProof.Apply(row,Confirmed());
            var paid=new Career(player,4);
            Assert.AreEqual(1,paid.matches);
            Assert.AreEqual(2800000,paid.payouts);
            Assert.AreEqual(-200000,paid.net);
            Assert.AreEqual(1,paid.places[1]);
        }

        [Test]public void SimulatedProfilesKeepResultsDuringAnAnchoringDelay()
        {
            var player=new Account {wallet="player"};
            var row=Original();row.mode="simulated";
            ReceiptProof.Apply(row,new ProofReply{status="delayed"});
            player.history.Add(row);
            Assert.AreEqual(1,new Career(player,4).matches);
        }
    }
}

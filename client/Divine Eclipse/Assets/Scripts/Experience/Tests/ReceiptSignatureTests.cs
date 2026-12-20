using System;
using DivineEclipse.Net;
using NUnit.Framework;

namespace DivineEclipse.Experience.Tests
{
    public sealed class ReceiptSignatureTests
    {
        const string Wallet="north";
        static readonly string Signature=new string('A',86);
        static Receipt Result(long amount=100000)=>new Receipt{id="m1",mode="solana",state="Settled",payout=amount};
        static ProofReply Confirmed(bool paid=true)=>new ProofReply{
            status="confirmed",anchored=true,settlement=Signature,settlementUrl=ReceiptProof.Transaction(Signature),
            ledgerUrl=ReceiptProof.Transaction(new string('B',87),true),
            transferId=paid?"m1:payout:"+Wallet:null,payout=paid?Signature:null,
            payoutUrl=paid?ReceiptProof.Transaction(Signature):null};

        [TestCase(null)]
        [TestCase("")]
        [TestCase("same")]
        public void VerifiedSettlementSurvivesAnOptionalMapEntry(string entry)
        {
            var r=Result();
            ReceiptProof.ApplyOutcome(r,Confirmed(),Wallet,entry=="same"?Signature:entry);
            Assert.AreEqual(Signature,r.transaction);
            Assert.IsTrue(r.complete);
            var next=Result();
            ReceiptProof.ApplyOutcome(next,Confirmed(),Wallet,null);
            Assert.DoesNotThrow(()=>ReceiptProof.Protect(r,next));
        }

        [Test]public void NoPayoutStillHasASettlement()
        {
            var r=Result(0);
            ReceiptProof.ApplyOutcome(r,Confirmed(false),Wallet,null);
            Assert.AreEqual(Signature,r.transaction);
            Assert.IsNull(r.proof.payout);
        }

        [Test]public void LateMapCannotConfirmBeforeProofArrives()
        {
            var r=Result();
            var wait=new ProofReply{status="delayed",pendingAmount=r.payout};
            ReceiptProof.ApplyOutcome(r,wait,Wallet,null);
            Assert.IsNull(r.transaction);
            ReceiptProof.ApplyOutcome(r,wait,Wallet,Signature);
            Assert.AreEqual(Signature,r.transaction);
            Assert.IsFalse(r.complete);
            Assert.IsFalse(r.proof.anchored);
            ReceiptProof.ApplyOutcome(r,Confirmed(),Wallet,null);
            Assert.IsTrue(r.complete);
            Assert.AreEqual(Signature,r.transaction);
        }

        [Test]public void ConflictingOrInvalidMapCannotReplaceVerifiedProof()
        {
            var r=Result();
            ReceiptProof.ApplyOutcome(r,Confirmed(),Wallet,null);
            foreach(var value in new[]{new string('C',86),"bad/link"})
                Assert.Throws<InvalidOperationException>(()=>ReceiptProof.ApplyOutcome(r,Confirmed(),Wallet,value));
            Assert.AreEqual(Signature,r.transaction);
        }

        [Test]public void SimulatedMapCannotIndicatePayment()
        {
            var r=Result();r.mode="simulated";
            Assert.Throws<InvalidOperationException>(()=>ReceiptProof.ApplyOutcome(r,null,Wallet,Signature));
        }
    }
}

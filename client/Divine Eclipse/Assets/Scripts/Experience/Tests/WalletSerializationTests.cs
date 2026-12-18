using System;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using DivineEclipse.Chain;
using Solana.Unity.SDK;
using Solana.Unity.Rpc.Models;
using Solana.Unity.Wallet;
using SigningAccount=Solana.Unity.Wallet.Account;

namespace DivineEclipse.Experience.Tests
{
    // Run the two public WalletBase wrappers that precede and follow Android's actual
    // MWA transport. The response was signed offline with an expired zero blockhash.
    public sealed class WalletSerializationTests
    {
        sealed class Adapter : WalletBase
        {
            readonly Adapter next;
            public byte[] Offered;
            public Adapter(Adapter child=null):base(RpcCluster.DevNet){next=child;}
            protected override Task<SigningAccount> _Login(string password=null)=>
                next?.Login()??Task.FromResult(new SigningAccount(string.Empty,new PublicKey(OnlineWalletTests.Player)));
            protected override Task<SigningAccount> _CreateAccount(string mnemonic=null,string password=null)=>
                throw new NotSupportedException();
            protected override Task<Transaction> _SignTransaction(Transaction transaction)
            {
                Offered=transaction.Serialize();
                if(next!=null)return next.SignTransaction(transaction);
                byte[] answer=Convert.FromBase64String(OnlineWalletTests.Wire);
                Convert.FromBase64String("cFzdAgSRhyWT2a2U7h/l3Dlf4eSNADJYwzkZ/HjwO94huar8B3pJVeF/YrgEzPMdD46bEuC++8mJOAYBdigbAw==").CopyTo(answer,1);
                return Task.FromResult(Transaction.Deserialize(answer));
            }
            protected override Task<Transaction[]> _SignAllTransactions(Transaction[] transactions)=>
                throw new NotSupportedException();
            public override Task<byte[]> SignMessage(byte[] message)=>throw new NotSupportedException();
        }
        [Test]public async Task MobileWrapperKeepsTheFeePayerSlotAndTreasurySignature()
        {
            byte[] wire=Convert.FromBase64String(OnlineWalletTests.Wire);
            var inner=new Adapter();
            var outer=new Adapter(inner);
            var account=await outer.Login();
            var signed=await outer.SignTransaction(Transaction.Deserialize(wire));
            Assert.IsTrue(outer.Offered.SequenceEqual(wire));
            Assert.IsTrue(inner.Offered.SequenceEqual(wire));
            Assert.IsNotEmpty(TicketPayment.VerifyResponse(wire,signed.Serialize(),account.PublicKey.Key));
        }
    }
}

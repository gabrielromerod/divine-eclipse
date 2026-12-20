using System;
using DivineEclipse.Chain;
using NUnit.Framework;

namespace DivineEclipse.Experience.Tests
{
    public sealed class AndroidWalletReturnTests
    {
        [TestCase(true,false,1)]
        [TestCase(false,false,0)]
        [TestCase(true,true,0)]
        public void ReturnToGameChecksSessionAndFocusWhenAndroidRunsTheCallback(
            bool stillCurrent, bool focused, int expected)
        {
            Action queued=null;
            int launches=0,session=1;
            SolanaWallet.ReturnToGame(action=>queued=action,()=>session==1,()=>focused,()=>launches++);
            Assert.IsNotNull(queued);
            Assert.AreEqual(0,launches);
            if(!stillCurrent)session++;
            queued();
            Assert.AreEqual(expected,launches);
        }

        [Test]public void ReturnToGameDoesNotInvalidatePaymentIfAndroidRefusesTheRequest()
        {
            int attempts=0;
            void Denied(){attempts++;throw new InvalidOperationException();}
            Assert.DoesNotThrow(()=>SolanaWallet.ReturnToGame(action=>action(),()=>true,()=>false,Denied));
            Assert.DoesNotThrow(()=>SolanaWallet.ReturnToGame(_=>Denied(),()=>true,()=>false,Denied));
            Assert.AreEqual(2,attempts);
        }
    }
}

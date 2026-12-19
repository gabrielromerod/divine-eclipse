using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

namespace Divine.Solana
{
    // The player may fill exactly signature slot zero. Preserve the treasury signature and message.
    public static class TicketWire
    {
        public static (string Signature,string Wire) Complete(string quote,string wallet,string? wire,string? signature)
        {
            try
            {
                var expected=Convert.FromBase64String(quote);
                if (expected.Length is <200 or >1232 || expected[0]!=2 || expected[129]!=2)throw new FormatException();
                if(wire?.Length>1644||signature?.Length>90)throw new FormatException();
                byte[]? proof;
                if(!string.IsNullOrEmpty(wire))
                {
                    var signed=Convert.FromBase64String(wire);
                    if(signed.Length!=expected.Length||signed[0]!=2||!signed.AsSpan(65).SequenceEqual(expected.AsSpan(65)))
                        throw new FormatException();
                    proof=signed[1..65];
                }
                else proof=Base58.Decode(signature??"");
                var address=Base58.Decode(wallet);
                if(address?.Length!=32||proof?.Length!=64||!expected.AsSpan(133,32).SequenceEqual(address))
                    throw new FormatException();
                Verify(expected,address,proof);
                var encoded=Base58.Encode(proof);
                if(!string.IsNullOrEmpty(signature)&&signature!=encoded)throw new FormatException();
                proof.CopyTo(expected,1);
                return (encoded,Convert.ToBase64String(expected));
            }
            catch(Exception e) when(e is ArgumentException or FormatException or IndexOutOfRangeException)
            {throw new InvalidOperationException("PAYMENT_MISMATCH");}
        }

        // A retry is a lookup of the accepted signature. It never creates or replaces an offer.
        public static void CheckRetry(string wallet,string accepted,string pendingWire,string? wire,string? signature)
        {
            if(accepted.Length==0 || (!string.IsNullOrEmpty(signature) && signature!=accepted) ||
               (string.IsNullOrEmpty(wire) && string.IsNullOrEmpty(signature)))
                throw new InvalidOperationException("PAYMENT_MISMATCH");
            if(string.IsNullOrEmpty(wire))return;
            if(wire.Length>1644)throw new InvalidOperationException("PAYMENT_MISMATCH");

            // After confirmation we discard the wire. The recorded player signature authenticates
            // the exact message, including signer two's public key. Check the second signature too.
            var signed=Complete(pendingWire.Length>0?pendingWire:wire,wallet,wire,accepted);
            if(pendingWire.Length>0)return;
            try
            {
                var bytes=Convert.FromBase64String(signed.Wire);
                Verify(bytes,bytes[165..197],bytes[65..129]);
            }
            catch(Exception e) when(e is ArgumentException or FormatException)
            {throw new InvalidOperationException("PAYMENT_MISMATCH");}
        }

        static void Verify(byte[] message,byte[] key,byte[] signature)
        {
            var verifier=new Ed25519Signer();
            verifier.Init(false,new Ed25519PublicKeyParameters(key,0));
            verifier.BlockUpdate(message,129,message.Length-129);
            if(!verifier.VerifySignature(signature))throw new FormatException();
        }
    }
}

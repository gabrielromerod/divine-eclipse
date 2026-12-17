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
                var verifier=new Ed25519Signer();
                verifier.Init(false,new Ed25519PublicKeyParameters(address,0));
                verifier.BlockUpdate(expected,129,expected.Length-129);
                if(!verifier.VerifySignature(proof))throw new FormatException();
                proof.CopyTo(expected,1);
                return (Base58.Encode(proof),Convert.ToBase64String(expected));
            }
            catch(Exception e) when(e is ArgumentException or FormatException or IndexOutOfRangeException)
            {throw new InvalidOperationException("PAYMENT_MISMATCH");}
        }
    }
}

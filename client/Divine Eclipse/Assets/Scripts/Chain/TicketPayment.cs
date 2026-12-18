using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using DivineEclipse.Net;
using Solana.Unity.Programs;
using Solana.Unity.Rpc.Models;
using Solana.Unity.Wallet;
using Solana.Unity.Wallet.Utilities;
using UnityEngine;

namespace DivineEclipse.Chain
{
    // The only acceptable wire is one legacy Anchor deposit with two signer slots.
    // Do not trust the wire, the displayed amount, or wallet callbacks independently.
    public static class TicketPayment
    {
        const string Token="TokenkegQfeZyiNwAJbNbGKPFXCWuBvf9Ss623VQ5DA";
        // Pin the release identity. The actual program, treasury, cluster and mint arrive through /config.
        const string Deployment="50106e3ba2bbe4f05bf3ef82118b58adeb98165b733c24aada56faa98f44c589";
        static void Require(bool ok)
        {
            if(!ok)throw new InvalidOperationException("PAYMENT_MISMATCH");
        }
        static byte[] Hash(string text)
        {
            using var sha=SHA256.Create();
            return sha.ComputeHash(Encoding.UTF8.GetBytes(text));
        }
        public static bool Trusted(ConfigReply c)=>c!=null&&c.ledger=="magicblock"&&c.cluster=="devnet"&&
            c.mint==ChainBalances.DevnetUsdc&&c.ticket==2000000&&c.maxEntryStake==15000000&&
            BitConverter.ToString(Hash(c.program+"/"+c.treasury)).Replace("-","").ToLowerInvariant()==Deployment;
        public static void Bind(IntentReply q,ConfigReply cfg,int seat)
        {
            var info=q?.chain;
            Require(Trusted(cfg)&&info!=null&&info.treasury==cfg.treasury&&info.program==cfg.program&&
                info.cluster==cfg.cluster&&info.mint==cfg.mint&&seat>=0&&seat<4&&info.seat==seat&&
                q.ticket==cfg.ticket&&q.stake>=0&&q.stake<=cfg.maxEntryStake&&q.amount==q.ticket+q.stake&&
                q.stake%1000000==0&&info.matchKey?.Length==64&&info.matchKey.All(Uri.IsHexDigit));
        }
        static long Unsigned(byte[] wire,int offset)
        {
            long value=0;
            for(int i=7;i>=0;i--)value=checked(value*256+wire[offset+i]);
            return value;
        }
        public static byte[] Inspect(IntentReply quote,ConfigReply cfg,string player,int seat,long utc)
        {
            Bind(quote,cfg,seat);
            return InspectWire(quote,cfg,player,seat,utc);
        }
#if UNITY_EDITOR
        public static byte[] InspectOfflineFixture(IntentReply quote,ConfigReply cfg,string player,int seat,long utc)
        {
            Require(quote.chain.until==55&&quote.chain.treasury==cfg.treasury&&!Trusted(cfg));
            return InspectWire(quote,cfg,player,seat,utc);
        }
#endif
        static byte[] InspectWire(IntentReply quote,ConfigReply cfg,string player,int seat,long utc)
        {
            var c=quote.chain;
            if(c.until<=utc)throw new InvalidOperationException("PAYMENT_EXPIRED");
            Require(c.until<=utc+62&&c.state=="offered"&&c.wire?.Length==612);
            try
            {
                var p=new PublicKey(player);
                var treasury=new PublicKey(cfg.treasury);
                var program=new PublicKey(cfg.program);
                var mint=new PublicKey(cfg.mint);
                byte[] key=Enumerable.Range(0,32).Select(i=>Convert.ToByte(c.matchKey.Substring(i*2,2),16)).ToArray();
                Require(PublicKey.TryFindProgramAddress(new[]{Encoding.UTF8.GetBytes("match"),key},program,
                    out var room,out _)&&room.Key==c.room);
                byte[] b=Convert.FromBase64String(c.wire);
                Require(b.Length==457&&b[0]==2&&b.Skip(1).Take(64).All(n=>n==0));
                Require(b[129]==2&&b[130]==1&&b[131]==3&&b[132]==8&&b[421]==1&&b[423]==7&&b[431]==25);
                // All compact lengths in this single-instruction message have exactly one byte.
                var accounts=Enumerable.Range(0,8).Select(i=>new PublicKey(b.Skip(133+32*i).Take(32).ToArray()).Key).ToArray();
                Require(accounts.Distinct().Count()==8&&accounts[0]==player&&accounts[1]==c.treasury&&
                    b[422]>=5&&b[422]<8&&accounts[b[422]]==c.program);
                var expected=new[]{player,c.treasury,c.room,c.mint,
                    AssociatedTokenAccountProgram.DeriveAssociatedTokenAccount(p,mint).Key,
                    AssociatedTokenAccountProgram.DeriveAssociatedTokenAccount(treasury,mint).Key,Token};
                for(int i=0;i<7;i++)
                {
                    int at=b[424+i];
                    Require(at<8&&accounts[at]==expected[i]&&(i==2||i==4||i==5?at>=2&&at<=4:i==3||i==6?at>=5:at==i));
                }
                Require(b.Skip(432).Take(8).SequenceEqual(Hash("global:deposit").Take(8))&&
                    b[440]==seat&&Unsigned(b,441)==quote.amount&&Unsigned(b,449)==c.until);
                Require(Chaos.NaCl.Ed25519.Verify(b.Skip(65).Take(64).ToArray(),b.Skip(129).ToArray(),treasury.KeyBytes));
                Require(Transaction.Deserialize(b).Serialize().SequenceEqual(b));
                return b;
            }
            catch(Exception){throw new InvalidOperationException("PAYMENT_MISMATCH");}
        }
        public static string VerifyResponse(byte[] wire,byte[] signed,string player)
        {
            Require(wire?.Length==457&&signed?.Length==457&&signed[0]==2&&wire.Skip(65).SequenceEqual(signed.Skip(65)));
            byte[] sig=signed.Skip(1).Take(64).ToArray();
            Require(Chaos.NaCl.Ed25519.Verify(sig,wire.Skip(129).ToArray(),new PublicKey(player).KeyBytes));
            return Encoders.Base58.EncodeData(sig);
        }
        internal static async Awaitable<string> Authorize(byte[] wire,string player)
        {
            Require(SolanaWallet.External&&SolanaWallet.Address==player);
            var signed=await SolanaWallet.SignTicket((byte[])wire.Clone());
            Require(SolanaWallet.Address==player);
            return VerifyResponse(wire,signed,player);
        }
    }
}

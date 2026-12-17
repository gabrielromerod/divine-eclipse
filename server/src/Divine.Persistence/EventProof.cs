using Divine.Core;
using System.Security.Cryptography;
using System.Text;

namespace Divine.Persistence
{
    public sealed record EventProof(string Id,string Digest)
    {
        // Length-prefixed UTF-8, fixed little-endian integers. JSON property order is irrelevant.
        public static EventProof From(LedgerEvent e)
        {
            using var data=new MemoryStream();
            using var w=new BinaryWriter(data,Encoding.UTF8,true);
            Write(w,"divine:event:v1");
            Write(w,e.Type);
            w.Write(e.Entries.Count);
            foreach (var m in e.Entries) { Write(w,m.From); Write(w,m.To); w.Write(m.Amount); }
            return new(e.EventId,Sha(data.ToArray()));
        }

        private static void Write(BinaryWriter w,string s)
        {
            byte[] bytes=Encoding.UTF8.GetBytes(s);
            w.Write(bytes.Length);
            w.Write(bytes);
        }

        private static string Sha(byte[] b)=>Convert.ToHexStringLower(SHA256.HashData(b));

        public static string[] Roots(string key,string mode,EventProof[] rows)
        {
            var input=Encoding.UTF8.GetBytes("divine:journal:v1").Concat(Convert.FromHexString(key))
                .Append((byte)(mode=="simulated"?1:0)).ToArray();
            var roots=new string[rows.Length+1];
            roots[0]=Sha(input);
            var ids=new HashSet<string>(StringComparer.Ordinal);
            for(int i=0;i<rows.Length;i++)
            {
                var e=rows[i];
                if (!ids.Add(e.Id)||Encoding.UTF8.GetByteCount(e.Id) is 0 or >180)
                    throw new InvalidDataException("EVENT_ID_"+(i+1));
                using var data=new MemoryStream();
                using var w=new BinaryWriter(data);
                w.Write(Convert.FromHexString(roots[i]));
                w.Write(i+1);
                Write(w,e.Id);
                w.Write(Convert.FromHexString(e.Digest));
                roots[i+1]=Sha(data.ToArray());
            }
            return roots;
        }
    }
}

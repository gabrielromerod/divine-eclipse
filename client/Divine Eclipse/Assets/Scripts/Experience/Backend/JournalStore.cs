using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace DivineEclipse.Experience
{
    public interface IJournalStore
    {
        Account Read(string wallet);
        void Save(Account account);
    }

    // Two generations tolerate interruption while writing. Save a complete
    // account and the active run together, including any terminal receipt.
    public sealed class JournalStore : IJournalStore
    {
        readonly string root;
        public JournalStore(string folder)
        {
            root=folder;
            Directory.CreateDirectory(folder);
        }
        public static string Hash(string value)
        {
            using var sha=SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-","");
        }
        string PathFor(string wallet)=>Path.Combine(root,Hash(wallet)+".json");
        public Account Read(string wallet)
        {
            string path=PathFor(wallet);
            bool found=false;
            foreach(var candidate in new[]{path,path+".bak"})
            {
                if(!File.Exists(candidate)) continue;
                found=true;
                try
                {
                    var raw=File.ReadAllText(candidate);
                    int p=raw.IndexOf('\n');
                    if(p<0||Hash(raw.Substring(p+1))!=raw.Substring(0,p)) continue;
                    var account=JsonUtility.FromJson<Account>(raw.Substring(p+1));
                    if(account!=null&&account.wallet==wallet)
                    {
                        if(string.IsNullOrEmpty(account.run?.id))account.run=null;
                        if(string.IsNullOrEmpty(account.openMatchId))account.openMatchId=null;
                        account.history??=new System.Collections.Generic.List<Receipt>();
                        account.activity??=new System.Collections.Generic.List<Activity>();
                        return account;
                    }
                }
                catch(ArgumentException) { }
            }
            if(found)throw new InvalidDataException("SAVE_DAMAGED");
            return new Account{wallet=wallet};
        }
        public void Save(Account account)
        {
            var path=PathFor(account.wallet);
            var json=JsonUtility.ToJson(account);
            File.WriteAllText(path+".tmp",Hash(json)+"\n"+json);
            if(File.Exists(path))
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                File.Copy(path,path+".bak",true);
                File.Copy(path+".tmp",path,true);
#else
                File.Replace(path+".tmp",path,path+".bak");
#endif
            }
            else File.Move(path+".tmp",path);
#if UNITY_WEBGL && !UNITY_EDITOR
            JourneySync();
#endif
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void JourneySync();
#endif
    }
}

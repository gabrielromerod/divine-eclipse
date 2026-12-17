using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace DivineEclipse.Arena
{
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public static partial class Words
    {
        static Dictionary<string,string> strings;
        public static bool Has(string key)
        {
            if(strings==null)
            {
                strings=new Dictionary<string,string>(StringComparer.Ordinal);
                foreach(string line in Resources.Load<TextAsset>("Journey/English").text.Split('\n'))
                {
                    int i=line.IndexOf('\t');
                    if(i>0)strings.Add(line.Substring(0,i),line.Substring(i+1).TrimEnd('\r').Replace("\\n","\n"));
                }
            }
            return strings.ContainsKey(key);
        }
        public static string T(string key,params object[] values)
        {
            if(!Has(key))
            {
                Debug.LogError("Missing English text "+key);
                return "["+key+"]";
            }
            return values.Length==0?strings[key]:string.Format(CultureInfo.InvariantCulture,strings[key],values);
        }
        public static string Describe(string code)
        {
            if(string.IsNullOrEmpty(code))return T("error.UNKNOWN");
            return Has("error."+code)?T("error."+code):T("error.CODE",T("error.UNKNOWN"),
                System.Text.RegularExpressions.Regex.IsMatch(code,"^[A-Z0-9_]+$")?code:"UNKNOWN");
        }
        public static string TitleFor(Fighter unit)=>T((unit.Hero?"hero.":"wild.")+unit.Name);
        public static string Timer(long seconds)
        {
            seconds=Math.Max(0,seconds);
            return T("common.time",seconds/60,seconds%60);
        }
    }
}

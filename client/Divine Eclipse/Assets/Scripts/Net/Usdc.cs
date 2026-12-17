using System;
using System.Globalization;
using static DivineEclipse.Arena.Words;

namespace DivineEclipse.Net
{
    public static class Usdc
    {
        public const long PerUsdc=1_000_000;
        public static string Digits(long units)
        {
            long n=Math.Abs(units);
            var fraction=(n%PerUsdc).ToString("D6",CultureInfo.InvariantCulture).TrimEnd('0').PadRight(2,'0');
            return (units<0?"−":"")+(n/PerUsdc).ToString(CultureInfo.InvariantCulture)+"."+fraction;
        }
        public static string Show(long units)=>T("money.amount",Digits(units));
        public static string Delta(long units)=>T("money.delta",units>0?"+":"",Digits(units));
        public static bool Parse(string text,out long value)
        {
            value=0;
            string[] pair=(text??"").Trim().Split('.');
            if(pair.Length>2||pair[0].Length>10||pair[0].Length==0)return false;
            string decimals=pair.Length==1?"":pair[1];
            if(decimals.Length>6)return false;
            return long.TryParse(pair[0]+decimals.PadRight(6,'0'),NumberStyles.None,CultureInfo.InvariantCulture,out value);
        }
    }
}

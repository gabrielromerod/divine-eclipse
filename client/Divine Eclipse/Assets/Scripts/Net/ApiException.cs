using System;

namespace DivineEclipse.Net
{
    public sealed class ApiException : Exception
    {
        public readonly string Code;
        public ApiException(string code,string message):base(message){Code=code;}
        public string Friendly=>Arena.Words.Describe(Code);
    }
}

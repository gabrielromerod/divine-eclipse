using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>The countries a player can choose at sign-up, as ISO code and Spanish name.</summary>
    public static class Countries
    {
        public static readonly IReadOnlyList<KeyValuePair<string, string>> All = new[]
        {
            Pair("PE", "Perú"), Pair("AR", "Argentina"), Pair("BO", "Bolivia"), Pair("BR", "Brasil"), Pair("CL", "Chile"),
            Pair("CO", "Colombia"), Pair("CR", "Costa Rica"), Pair("CU", "Cuba"), Pair("EC", "Ecuador"), Pair("SV", "El Salvador"),
            Pair("ES", "España"), Pair("US", "Estados Unidos"), Pair("GT", "Guatemala"), Pair("HN", "Honduras"), Pair("MX", "México"),
            Pair("NI", "Nicaragua"), Pair("PA", "Panamá"), Pair("PY", "Paraguay"), Pair("DO", "República Dominicana"),
            Pair("UY", "Uruguay"), Pair("VE", "Venezuela"), Pair("OT", "Otro país"),
        };

        public static bool Exists(string code) { foreach (var c in All) if (c.Key == code) return true; return false; }

        private static KeyValuePair<string, string> Pair(string code, string name) => new KeyValuePair<string, string>(code, name);
    }
}

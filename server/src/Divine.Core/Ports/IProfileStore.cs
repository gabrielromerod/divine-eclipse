using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>Port to player history and the global pantheon score.</summary>
    public interface IProfileStore
    {
        int Wins(string wallet);

        void RecordWin(string wallet, string pantheon);

        IReadOnlyDictionary<string, int> PantheonWins();
    }
}

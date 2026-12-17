using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>Port to player history and the global pantheon score.</summary>
    public interface IProfileStore
    {
        int Wins(string wallet);

        /// <summary>The nickname and country the player chose, or empty strings before sign-up is completed.</summary>
        (string Name, string Country) Info(string wallet);

        void SetInfo(string wallet, string name, string country);

        void RecordWin(string wallet, string pantheon);

        IReadOnlyDictionary<string, int> PantheonWins();
    }
}

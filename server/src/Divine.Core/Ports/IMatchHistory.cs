using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>Port to the record of finished matches and the totals per player.</summary>
    public interface IMatchHistory
    {
        /// <summary>Keeps a finished match. Recording the same match again changes nothing.</summary>
        void Record(MatchRecord record);

        PlayerStats Stats(string wallet);

        /// <summary>The player's latest matches, newest first.</summary>
        IReadOnlyList<MatchRecord> Recent(string wallet, int take);
    }
}

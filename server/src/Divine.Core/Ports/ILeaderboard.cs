using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>Port to the rankings built from finished matches.</summary>
    public interface ILeaderboard
    {
        /// <summary>The best players, most wins first, then most USDC won.</summary>
        IReadOnlyList<Leader> Top(int take);

        /// <summary>Wins added up per country, most wins first.</summary>
        IReadOnlyList<CountryWins> Countries(int take);
    }
}

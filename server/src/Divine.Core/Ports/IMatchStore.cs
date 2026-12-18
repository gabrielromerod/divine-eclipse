using System;
using System.Collections.Generic;

namespace Divine.Core
{
    /// <summary>Make a director operation atomic with the roster, clock and economic side effects.</summary>
    public interface IMatchStore
    {
        T Execute<T>(Func<T> action, IEnumerable<MatchEntry> rooms);
        void Attach(MatchEntry entry);
        void Advance(MatchEntry entry, long actual);
    }
}

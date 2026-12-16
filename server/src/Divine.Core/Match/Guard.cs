using System;

namespace Divine.Core
{
    /// <summary>Refuses an action with a stable error code when its precondition fails.</summary>
    internal static class Guard
    {
        public static void Require(bool condition, string code)
        {
            if (!condition) throw new InvalidOperationException(code);
        }
    }
}

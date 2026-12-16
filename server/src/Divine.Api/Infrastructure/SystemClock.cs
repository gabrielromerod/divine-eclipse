using System;
using Divine.Core;

namespace Divine.Api.Infrastructure
{
    /// <summary>The real clock, in Unix seconds.</summary>
    public sealed class SystemClock : IClock
    {
        public long NowSeconds => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }
}

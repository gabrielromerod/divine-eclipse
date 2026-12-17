using Divine.Core;

namespace Divine.Api.Composition
{
    // Absence of a recent observation never authorizes a funded seat.
    public sealed class BotFunds
    {
        private readonly object _gate = new();
        private DateTimeOffset _at;
        private long _reserve;
        private Dictionary<string,long> _balances = new();
        private bool Fresh => (DateTimeOffset.UtcNow - _at).TotalSeconds < 30;
        public void Refresh(long reserve, IDictionary<string,long> balances)
        {
            lock (_gate) { _at = DateTimeOffset.UtcNow; _reserve = reserve; _balances = new(balances); }
        }
        public long Reserve { get { lock (_gate) return Fresh ? _reserve : 0; } }
        public long Balance(string wallet) { lock (_gate) return Fresh ? _balances.GetValueOrDefault(wallet) : 0; }
        public List<string> Candidates(int count)
        {
            lock (_gate)
                return !Fresh || _reserve < MatchDirector.RoomSize * Usdc.Ticket ? new() :
                    _balances.Where(p => p.Value >= Usdc.Ticket).OrderByDescending(p => p.Value)
                        .ThenBy(p => p.Key, StringComparer.Ordinal).Select(p => p.Key).Take(count).ToList();
        }
    }
}

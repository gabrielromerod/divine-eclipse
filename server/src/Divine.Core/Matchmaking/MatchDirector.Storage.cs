using System;
using System.Linq;

namespace Divine.Core
{
    public sealed partial class MatchDirector
    {
        private IMatchStore? _store;

        public void UseStore(IMatchStore store) => _store = store;

        public void Restore(MatchEntry entry)
        {
            _matches.Add(entry.Id, entry);
            if (!IsLive(entry)) _recorded.Add(entry.Id);
            else
            {
                _running.Add(entry);
                foreach (string wallet in entry.Match.Roster) _openMatchOf[wallet] = entry.Id;
            }
            _store?.Attach(entry);
        }

        private T Execute<T>(Func<T> action)
        {
            if (_store == null) return action();
            return _store.Execute(() =>
            {
                T output = action();
                foreach (var entry in _running.Where(e => e.Match.State == MatchState.Cancelled))
                    if (_recorded.Add(entry.Id)) _history?.Record(MatchRecorder.Build(entry, _clock.NowSeconds));
                return output;
            }, _running);
        }
    }
}

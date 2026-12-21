using System;
using System.Diagnostics;
using System.Threading;

namespace Divine.Combat
{
    /// <summary>Cheap counters for the realtime path. CombatLoop writes one log line from them every ten seconds.</summary>
    public sealed class NetStats
    {
        private long _steps, _stepTicks, _stepWorst, _waitTicks, _waitWorst, _frames, _frameTicks, _bytes, _commands;
        private int _gen0 = GC.CollectionCount(0);

        public void Step(long waited, long ran)
        {
            _steps++; _stepTicks += ran; _waitTicks += waited;
            if (ran > _stepWorst) _stepWorst = ran;
            if (waited > _waitWorst) _waitWorst = waited;
        }

        public void Frame(long ticks, int bytes)
        {
            Interlocked.Increment(ref _frames);
            Interlocked.Add(ref _frameTicks, ticks);
            Interlocked.Add(ref _bytes, bytes);
        }

        public void Command() => Interlocked.Increment(ref _commands);

        /// <summary>The totals since the last call, or null when no frame was sent.</summary>
        public string Take()
        {
            long frames = Interlocked.Exchange(ref _frames, 0), ticks = Interlocked.Exchange(ref _frameTicks, 0);
            long bytes = Interlocked.Exchange(ref _bytes, 0), commands = Interlocked.Exchange(ref _commands, 0);
            long steps = _steps, ran = _stepTicks, worst = _stepWorst, waited = _waitTicks, longest = _waitWorst;
            _steps = _stepTicks = _stepWorst = _waitTicks = _waitWorst = 0;
            int gen0 = GC.CollectionCount(0), collected = gen0 - _gen0;
            _gen0 = gen0;
            if (frames == 0 || steps == 0) return null;
            return FormattableString.Invariant($"passes={steps} stepMsAvg={Ms(ran) / steps:0.000} stepMsMax={Ms(worst):0.000} lockWaitMsAvg={Ms(waited) / steps:0.000} lockWaitMsMax={Ms(longest):0.000} frames={frames} frameMsAvg={Ms(ticks) / frames:0.0000} bytesPerFrame={bytes / frames} commands={commands} gen0={collected}");
        }

        private static double Ms(long ticks) => ticks * 1000.0 / Stopwatch.Frequency;
    }
}

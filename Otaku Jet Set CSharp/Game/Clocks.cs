using System;
using System.Diagnostics;

namespace OtakuJetSet.Game
{
    public interface ITimeSource
    {
        TimeSpan Now { get; }
    }

    /// <summary>Real time. Not affected by changes to the PC clock.</summary>
    public sealed class SystemTimeSource : ITimeSource
    {
        private readonly Stopwatch stopwatch = Stopwatch.StartNew();
        public TimeSpan Now { get { return stopwatch.Elapsed; } }
    }

    /// <summary>Time that the operator can freeze. Every game clock runs on this; the show clock does not.</summary>
    public sealed class PausableTimeSource : ITimeSource
    {
        private readonly ITimeSource inner;
        private TimeSpan pausedTotal;
        private TimeSpan? pausedAt;

        public PausableTimeSource(ITimeSource inner) { this.inner = inner; }

        public bool IsPaused { get { return pausedAt.HasValue; } }
        public TimeSpan Now { get { return (pausedAt ?? inner.Now) - pausedTotal; } }

        public void Pause()
        {
            if (!IsPaused) pausedAt = inner.Now;
        }

        public void Resume()
        {
            if (!IsPaused) return;
            pausedTotal += inner.Now - pausedAt.Value;
            pausedAt = null;
        }
    }

    public sealed class CountdownClock
    {
        private readonly ITimeSource time;
        private TimeSpan remainingAtStart;
        private TimeSpan startedAt;

        public CountdownClock(ITimeSource time) { this.time = time; }

        public bool IsRunning { get; private set; }

        public TimeSpan Remaining
        {
            get
            {
                if (!IsRunning) return remainingAtStart;
                TimeSpan left = remainingAtStart - (time.Now - startedAt);
                return left > TimeSpan.Zero ? left : TimeSpan.Zero;
            }
        }

        /// <summary>True once a running clock has reached zero. A stopped clock never expires.</summary>
        public bool HasExpired { get { return IsRunning && Remaining == TimeSpan.Zero; } }

        public void Start(TimeSpan duration)
        {
            SetRemaining(duration);
            IsRunning = true;
        }

        public void Stop()
        {
            remainingAtStart = Remaining;
            IsRunning = false;
        }

        /// <summary>Changes the time left without starting or stopping the clock.</summary>
        public void SetRemaining(TimeSpan remaining)
        {
            remainingAtStart = remaining;
            startedAt = time.Now;
        }
    }
}

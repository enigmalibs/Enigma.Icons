using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Enigma.Icons.AppIconStudio.UnitTests.TestSupport;

/// <summary>A clock that moves only when the test says so, for asserting a debounce without sleeping.</summary>
/// <remarks>One-shot timers only, which is all <c>Task.Delay</c> creates.</remarks>
public sealed class ManualTimeProvider : TimeProvider
{
    private readonly List<ManualTimer> _timers = [];
    private TimeSpan _now;

    /// <summary>When true, a timer fires as soon as it is created. For tests that are not about time.</summary>
    public bool FiresImmediately { get; init; }

    /// <summary>Moves the clock and fires every timer that has become due.</summary>
    public void Advance(TimeSpan by)
    {
        _now += by;

        foreach (ManualTimer timer in _timers.Where(t => t.DueAt <= _now).ToArray())
        {
            timer.Fire();
        }
    }

    /// <inheritdoc />
    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        var timer = new ManualTimer(this, callback, state, _now + dueTime);
        _timers.Add(timer);

        if (FiresImmediately)
        {
            timer.Fire();
        }

        return timer;
    }

    private sealed class ManualTimer(ManualTimeProvider owner, TimerCallback callback, object? state, TimeSpan dueAt) : ITimer
    {
        public TimeSpan DueAt => dueAt;

        public void Fire()
        {
            owner._timers.Remove(this);
            callback(state);
        }

        public bool Change(TimeSpan dueTime, TimeSpan period) => throw new NotSupportedException();

        public void Dispose() => owner._timers.Remove(this);

        public ValueTask DisposeAsync()
        {
            Dispose();
            return ValueTask.CompletedTask;
        }
    }
}

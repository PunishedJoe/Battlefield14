using System.Threading;
using Robust.Shared.Exceptions;
using Timer = Robust.Shared.Timing.Timer;

namespace Content.Server.Timers;

[RegisterComponent, ComponentProtoName("Timer"), Access(typeof(EntityTimerSystem))]
public sealed partial class EntityTimerComponent : Component
{
    internal readonly List<(Timer Timer, CancellationToken Cancellation)> Timers = new();
}

/// <summary>
/// Runs callbacks on the game thread while their entities are active and unpaused.
/// </summary>
public sealed class EntityTimerSystem : EntitySystem
{
    [Dependency] private readonly IRuntimeLog _runtimeLog = default!;

    private readonly List<Entity<EntityTimerComponent>> _active = new();

    public void Start(EntityUid uid, TimeSpan delay, Action callback, CancellationToken cancellation = default)
    {
        EnsureComp<EntityTimerComponent>(uid).Timers.Add(
            (new Timer((int) delay.TotalMilliseconds, false, callback), cancellation));
    }

    public void StartRepeating(EntityUid uid, TimeSpan interval, Action callback, CancellationToken cancellation)
    {
        EnsureComp<EntityTimerComponent>(uid).Timers.Add(
            (new Timer((int) interval.TotalMilliseconds, true, callback), cancellation));
    }

    public override void Update(float frameTime)
    {
        _active.Clear();
        var query = EntityQueryEnumerator<EntityTimerComponent>();
        while (query.MoveNext(out var uid, out var component))
            _active.Add((uid, component));

        foreach (var (owner, component) in _active)
        {
            if (component.Deleted || TerminatingOrDeleted(owner))
                continue;

            var timers = component.Timers;
            var count = timers.Count;
            for (var i = 0; i < count; i++)
            {
                var (timer, cancellation) = timers[i];
                if (!cancellation.IsCancellationRequested)
                    timer.Update(frameTime, _runtimeLog);
            }

            timers.RemoveAll(static entry => !entry.Timer.IsActive || entry.Cancellation.IsCancellationRequested);
            if (timers.Count == 0 && !component.Deleted)
                RemComp<EntityTimerComponent>(owner);
        }
    }
}

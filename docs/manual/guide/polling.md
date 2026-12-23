# Poll at an interval

`PollAsync` collects a snapshot at once, and then one at every interval:

```csharp
var collector = new MachineSnapshotCollector(new() { Types = SnapshotTypes.Processes });

await foreach (var snapshot in collector.PollAsync(TimeSpan.FromSeconds(2), cancellationToken))
{
    if (snapshot.Processes is { Success: true } processes)
        Console.WriteLine($"{processes.CollectedAtUtc:T}  {processes.Data.Length} processes");
}
```

## Different intervals

Use one collector for each interval and run the loops side by side:

```csharp
await Task.WhenAll(
    Poll(SnapshotTypes.Processes, TimeSpan.FromSeconds(2)),
    Poll(SnapshotTypes.Storage | SnapshotTypes.Network, TimeSpan.FromMinutes(1)));

async Task Poll(SnapshotTypes types, TimeSpan interval)
{
    var collector = new MachineSnapshotCollector(new() { Types = types });
    await foreach (var snapshot in collector.PollAsync(interval, cancellationToken))
        Handle(snapshot); // Your code. Different polls can call it at the same time.
}
```

## Good to know

- **Snapshots of one poll never overlap.** If one takes longer than the interval, the missed ticks become
  one, and the next snapshot starts at once.
- **Errors do not end the poll.** A failed type is reported in its result, as with `CollectAsync`.
- **Cancelling** the token throws `OperationCanceledException`. Leaving the loop with `break` ends the poll
  without an exception. A read that is blocked at that moment ends later, in the background.
- **The caller is not blocked.** Collection runs on other threads, so a user interface can consume the poll.
- **Time zone changes** appear in the next snapshot. The `DateTime` values stay in the local time of the
  application, which .NET updates only after `TimeZoneInfo.ClearCachedData()`.
- **Elevated rights** cannot be requested while polling, because every snapshot would ask the user again.
  `PollAsync` throws `InvalidOperationException` if `RequestElevation` is set, unless the application
  already runs as administrator or root.

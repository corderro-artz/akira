# IMachineSnapshotCollector

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/IMachineSnapshotCollector.cs)

```csharp
public interface IMachineSnapshotCollector
```

Collects the snapshots available on the current platform into one [`MachineSnapshot`](MachineSnapshot.md). Each platform package provides an implementation.

## Methods

### CollectAsync(CancellationToken) { #collectasync-cancellationtoken }

```csharp
Task<MachineSnapshot> CollectAsync(CancellationToken cancellationToken = default)
```

Collects one snapshot of the selected [`MachineSnapshotOptions.Types`](MachineSnapshotOptions.md#properties). A type that fails or is unsupported is reported in its own [`SnapshotResult<T>`](SnapshotResult.md) and does not stop the others.

**Parameters**

- `cancellationToken` - Cancels the collection. A read that is blocked at that moment ends later, in the background.

**Returns**

The snapshot.

**Exceptions**

- `OperationCanceledException` - The token was cancelled.
- `InvalidOperationException` - [`MachineSnapshotOptions.RequestElevation`](MachineSnapshotOptions.md#properties) is set, but [`TryRunHelperAsync`](#tryrunhelperasync-cancellationtoken) was not called first.

### PollAsync(TimeSpan, CancellationToken) { #pollasync-timespan-cancellationtoken }

```csharp
IAsyncEnumerable<MachineSnapshot> PollAsync(TimeSpan interval, CancellationToken cancellationToken = default)
```

Collects a snapshot at once, and then one every <code class="paramref">interval</code>, until the token is cancelled or the caller leaves the loop. Failed and unsupported types are reported as in [`CollectAsync`](#collectasync-cancellationtoken) and do not end the poll.

**Parameters**

- `interval` - The time from the start of one snapshot to the start of the next: 1 millisecond to 49 days.
- `cancellationToken` - Ends the poll.

**Returns**

The snapshots. The caller's thread is not blocked while they are collected.

**Exceptions**

- `ArgumentOutOfRangeException` - The interval is too short or too long.
- `InvalidOperationException` - [`MachineSnapshotOptions.RequestElevation`](MachineSnapshotOptions.md#properties) is set and the application does not run as administrator or root, so every snapshot would ask the user again.
- `OperationCanceledException` - The token was cancelled.

Snapshots never overlap. If collecting one, or the work of the caller between two, takes longer than the interval, the missed ticks become one, and the next snapshot starts at once. Every enumeration is a poll of its own, and polls can run side by side.

### TryRunHelperAsync(CancellationToken) { #tryrunhelperasync-cancellationtoken }

```csharp
Task<bool> TryRunHelperAsync(CancellationToken cancellationToken = default)
```

Lets the application act as its own elevated helper. Applications that set [`MachineSnapshotOptions.RequestElevation`](MachineSnapshotOptions.md#properties) must call this before anything else, and exit if it returns `true`.

**Parameters**

- `cancellationToken` - Cancels the collection.

**Returns**

`true` if this process was started as the helper and has done its work, or `false` if it is the application itself.

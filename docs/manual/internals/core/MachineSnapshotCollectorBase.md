# MachineSnapshotCollectorBase

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/MachineSnapshotCollectorBase.cs)

The internal and private members of [`MachineSnapshotCollectorBase`](../../reference/core/MachineSnapshotCollectorBase.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `_helperChecked` | `bool` | Whether the application called `TryRunHelperAsync`. Without that call, a helper would start the application again. |
| `_options` | [`MachineSnapshotOptions`](../../reference/core/MachineSnapshotOptions.md) | What to collect. |
| `LongestInterval` | `TimeSpan` | The longest interval that `PeriodicTimer` accepts. |
| `ShortestInterval` | `TimeSpan` | The shortest interval that `PeriodicTimer` accepts. |
| `Version` | `string?` | The version of the library, for [`MachineSnapshot.AkiraVersion`](../../reference/core/MachineSnapshot.md#properties). |

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `NeedsElevation` | `bool` | Whether the user has to be asked for elevated rights. |
| `Providers` | [`MachineSnapshotProviders`](../../reference/core/MachineSnapshotProviders.md) | The providers, created once, because a poll needs them for every snapshot. |

## Methods

### CollectAsync(MachineSnapshot?, CancellationToken) { #collectasync-machinesnapshot-cancellationtoken }

```csharp
internal Task<MachineSnapshot> CollectAsync(MachineSnapshot? elevated, CancellationToken cancellationToken)
```

Collects everything that the elevated helper has not collected already.

**Parameters**

- `elevated` - What the helper collected, or `null` if it did not run.
- `cancellationToken` - Cancels the snapshot.

**Returns**

The complete snapshot.

### PollAsync(TimeSpan, TimeProvider, CancellationToken) { #pollasync-timespan-timeprovider-cancellationtoken }

```csharp
internal IAsyncEnumerable<MachineSnapshot> PollAsync(TimeSpan interval, TimeProvider time, CancellationToken cancellationToken)
```

Collects a snapshot now and at each interval. Tests replace the clock.

**Parameters**

- `interval` - The time between two snapshots.
- `time` - The clock.
- `cancellationToken` - Stops the poll.

**Returns**

The snapshots.

### RequestHelperAsync(CancellationToken) { #requesthelperasync-cancellationtoken }

```csharp
internal virtual Task<MachineSnapshot?> RequestHelperAsync(CancellationToken cancellationToken)
```

Asks the user for elevated rights. Tests replace it, so that they never ask.

**Parameters**

- `cancellationToken` - Stops waiting for the helper.

**Returns**

The snapshot of the helper, or `null` if the user declined.

### RunAsync(MachineSnapshotProviders, SnapshotTypes, MachineSnapshot?, CancellationToken) { #runasync-machinesnapshotproviders-snapshottypes-machinesnapshot-cancellationtoken }

```csharp
private static Task<MachineSnapshot> RunAsync(MachineSnapshotProviders providers, SnapshotTypes types, MachineSnapshot? collected, CancellationToken cancellationToken)
```

Runs the providers at the same time and combines their results. Everything runs on the thread pool, because providers block while they read. A read can block forever, so cancelling does not wait for it.

**Parameters**

- `providers` - The providers.
- `types` - The types to collect.
- `collected` - Results that are used instead of reading again, or `null`.
- `cancellationToken` - Cancels the snapshot.

**Returns**

The snapshot.

### TryRunHelperAsync(string[], CancellationToken) { #tryrunhelperasync-string-cancellationtoken }

```csharp
internal Task<bool> TryRunHelperAsync(string[] commandLine, CancellationToken cancellationToken)
```

Runs the helper if the command line asks for it. Tests give their own command line.

**Parameters**

- `commandLine` - The command line, starting with the application itself.
- `cancellationToken` - Cancels the helper.

**Returns**

Whether this process was the helper.

# ServiceSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/ServiceSnapshotProvider.cs)

The internal and private members of [`ServiceSnapshotProvider`](../../reference/macos/ServiceSnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `FirstPersonalUserId = 500` | `uint` | Accounts of people have this ID or a higher one. What they run is not a service. |
| `LaunchdId = 1` | `int` | The process ID of launchd, which starts all services. |

## Methods

### Map(LaunchJob, bool, bool, ProcessInfo?, string?) { #map-launchjob-bool-bool-processinfo-string }

```csharp
private static ServiceSnapshot Map(LaunchJob job, bool disabled, bool known, ProcessInfo? process, string? host)
```

Converts one job.

**Parameters**

- `job` - The job.
- `disabled` - Whether the user or its property list disabled it.
- `known` - Whether it is clear which job the process belongs to.
- `process` - Its process, or `null` if it is not running.
- `host` - The name of the computer.

**Returns**

The snapshot.

### Read(MacOSReader) { #read-macosreader }

```csharp
private protected override ServiceSnapshot[] Read(MacOSReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

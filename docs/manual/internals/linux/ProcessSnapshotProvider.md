# ProcessSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/ProcessSnapshotProvider.cs)

The internal and private members of [`ProcessSnapshotProvider`](../../reference/linux/ProcessSnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `HundredNanosecondsPerTick = 100000` | `ulong` | The unit of processor times. The kernel reports them to programs in 1/100 s on every architecture that .NET supports. |

## Methods

### Map(LinuxReader, string, string, DateTimeOffset?, string?, ref int) { #map-linuxreader-string-string-datetimeoffset-string-ref-int }

```csharp
private ProcessSnapshot? Map(LinuxReader reader, string id, string stat, DateTimeOffset? boot, string? host, ref int restricted)
```

Reads one process.

**Parameters**

- `reader` - Reads the files.
- `id` - The process ID.
- `stat` - The text of its stat file.
- `boot` - When the system started.
- `host` - The name of the computer.
- `restricted` - Counts the processes with details that the current user may not read.

**Returns**

The snapshot, or `null` if the process has ended.

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected override ProcessSnapshot[] Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

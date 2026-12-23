# ProcessSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/ProcessSnapshotProvider.cs)

The internal and private members of [`ProcessSnapshotProvider`](../../reference/macos/ProcessSnapshotProvider.md).

## Methods

### Map(ProcessInfo, string?) { #map-processinfo-string }

```csharp
private static ProcessSnapshot Map(ProcessInfo process, string? host)
```

Converts one process.

**Parameters**

- `process` - The process.
- `host` - The name of the computer.

**Returns**

The snapshot.

### Read(MacOSReader) { #read-macosreader }

```csharp
private protected override ProcessSnapshot[] Read(MacOSReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

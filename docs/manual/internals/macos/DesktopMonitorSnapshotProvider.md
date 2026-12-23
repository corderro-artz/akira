# DesktopMonitorSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/DesktopMonitorSnapshotProvider.cs)

The internal and private members of [`DesktopMonitorSnapshotProvider`](../../reference/macos/DesktopMonitorSnapshotProvider.md).

## Methods

### Names(MacOSReader) { #names-macosreader }

```csharp
private static Dictionary<(uint Vendor, uint Model), string> Names(MacOSReader reader)
```

Returns the names of the displays by manufacturer and model number.

**Parameters**

- `reader` - Reads the registry.

**Returns**

The names.

### Read(MacOSReader) { #read-macosreader }

```csharp
private protected override DesktopMonitorSnapshot[] Read(MacOSReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

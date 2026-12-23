# DiskDriveSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/DiskDriveSnapshotProvider.cs)

The internal and private members of [`DiskDriveSnapshotProvider`](../../reference/macos/DiskDriveSnapshotProvider.md).

## Methods

### Group(RegistryEntry, string) { #group-registryentry-string }

```csharp
private static IReadOnlyDictionary<string, object?> Group(RegistryEntry disk, string key)
```

Returns a group of values from the disk, or from the nearest driver above it that has one.

**Parameters**

- `disk` - The disk.
- `key` - The name of the group.

**Returns**

The values, or none if there is no such group.

### Map(RegistryEntry, IReadOnlyList&lt;RegistryEntry&gt;, string?) { #map-registryentry-ireadonlylist-registryentry-string }

```csharp
private static DiskDriveSnapshot Map(RegistryEntry disk, IReadOnlyList<RegistryEntry> media, string? host)
```

Reads one disk.

**Parameters**

- `disk` - The disk.
- `media` - The media that [`Disks.Media`](Disks.md#media-macosreader) returned.
- `host` - The name of the computer.

**Returns**

The snapshot.

### Read(MacOSReader) { #read-macosreader }

```csharp
private protected override DiskDriveSnapshot[] Read(MacOSReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

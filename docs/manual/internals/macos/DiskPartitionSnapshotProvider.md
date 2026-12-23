# DiskPartitionSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/DiskPartitionSnapshotProvider.cs)

The internal and private members of [`DiskPartitionSnapshotProvider`](../../reference/macos/DiskPartitionSnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `EfiSystemPartition = "C12A7328-F81F-11D2-BA4B-00A0C93EC93B"` | `string` | The type of the partition that the firmware starts from. |

## Methods

### Map(RegistryEntry, RegistryEntry, string?) { #map-registryentry-registryentry-string }

```csharp
private static DiskPartitionSnapshot Map(RegistryEntry partition, RegistryEntry disk, string? host)
```

Reads one partition.

**Parameters**

- `partition` - The partition.
- `disk` - The disk that contains it.
- `host` - The name of the computer.

**Returns**

The snapshot.

### Read(MacOSReader) { #read-macosreader }

```csharp
private protected override DiskPartitionSnapshot[] Read(MacOSReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

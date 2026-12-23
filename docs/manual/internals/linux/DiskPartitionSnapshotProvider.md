# DiskPartitionSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/DiskPartitionSnapshotProvider.cs)

The internal and private members of [`DiskPartitionSnapshotProvider`](../../reference/linux/DiskPartitionSnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `EfiSystemPartition = "c12a7328-f81f-11d2-ba4b-00a0c93ec93b"` | `string` | The type of the partition that the firmware starts from. |

## Methods

### Map(LinuxReader, string, uint, string) { #map-linuxreader-string-uint-string }

```csharp
private static DiskPartitionSnapshot Map(LinuxReader reader, string disk, uint diskIndex, string name)
```

Reads one partition.

**Parameters**

- `reader` - Reads the files.
- `disk` - The name of the disk, such as `sda`.
- `diskIndex` - The number of the disk.
- `name` - The name of the partition, such as `sda1`.

**Returns**

The snapshot.

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected override DiskPartitionSnapshot[] Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

# DiskDriveSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/DiskDriveSnapshotProvider.cs)

The internal and private members of [`DiskDriveSnapshotProvider`](../../reference/linux/DiskDriveSnapshotProvider.md).

## Methods

### Map(LinuxReader, string, uint) { #map-linuxreader-string-uint }

```csharp
private static DiskDriveSnapshot Map(LinuxReader reader, string name, uint index)
```

Reads one disk.

**Parameters**

- `reader` - Reads the files.
- `name` - The name of the disk, such as `sda`.
- `index` - The number of the disk.

**Returns**

The snapshot.

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected override DiskDriveSnapshot[] Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

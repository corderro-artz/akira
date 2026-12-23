# VolumeSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/VolumeSnapshotProvider.cs)

The internal and private members of [`VolumeSnapshotProvider`](../../reference/macos/VolumeSnapshotProvider.md).

## Methods

### IsMounted(string, MountedFileSystem[]) { #ismounted-string-mountedfilesystem }

```csharp
private static bool IsMounted(string device, MountedFileSystem[] mounted)
```

Returns whether a volume is mounted. The system runs from a snapshot of its volume, such as disk1s5s1 of disk1s5.

**Parameters**

- `device` - The path of the device.
- `mounted` - The mounts.

**Returns**

Whether it is mounted.

### Read(MacOSReader) { #read-macosreader }

```csharp
private protected override VolumeSnapshot[] Read(MacOSReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

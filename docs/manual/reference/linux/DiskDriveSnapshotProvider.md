# DiskDriveSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/DiskDriveSnapshotProvider.cs)

```csharp
public sealed class DiskDriveSnapshotProvider : LinuxSnapshotProvider<DiskDriveSnapshot[]>, ISnapshotProvider<DiskDriveSnapshot[]>
```

Reads [`DiskDriveSnapshot`](../core/DiskDriveSnapshot.md) from /sys/block and the udev database.

## Constructors

### DiskDriveSnapshotProvider(ILinuxSystem?) { #diskdrivesnapshotprovider-ilinuxsystem }

```csharp
public DiskDriveSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

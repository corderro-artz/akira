# DiskPartitionSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/DiskPartitionSnapshotProvider.cs)

```csharp
public sealed class DiskPartitionSnapshotProvider : LinuxSnapshotProvider<DiskPartitionSnapshot[]>, ISnapshotProvider<DiskPartitionSnapshot[]>
```

Reads [`DiskPartitionSnapshot`](../core/DiskPartitionSnapshot.md) from /sys/block and the udev database.

## Constructors

### DiskPartitionSnapshotProvider(ILinuxSystem?) { #diskpartitionsnapshotprovider-ilinuxsystem }

```csharp
public DiskPartitionSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

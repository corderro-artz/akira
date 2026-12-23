# DiskPartitionSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/DiskPartitionSnapshotProvider.cs)

```csharp
public sealed class DiskPartitionSnapshotProvider : MacOSSnapshotProvider<DiskPartitionSnapshot[]>, ISnapshotProvider<DiskPartitionSnapshot[]>
```

Reads [`DiskPartitionSnapshot`](../core/DiskPartitionSnapshot.md) from the storage drivers.

## Constructors

### DiskPartitionSnapshotProvider(IMacOSSystem?) { #diskpartitionsnapshotprovider-imacossystem }

```csharp
public DiskPartitionSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

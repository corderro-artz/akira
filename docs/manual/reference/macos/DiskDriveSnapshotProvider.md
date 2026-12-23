# DiskDriveSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/DiskDriveSnapshotProvider.cs)

```csharp
public sealed class DiskDriveSnapshotProvider : MacOSSnapshotProvider<DiskDriveSnapshot[]>, ISnapshotProvider<DiskDriveSnapshot[]>
```

Reads [`DiskDriveSnapshot`](../core/DiskDriveSnapshot.md) from the storage drivers.

## Constructors

### DiskDriveSnapshotProvider(IMacOSSystem?) { #diskdrivesnapshotprovider-imacossystem }

```csharp
public DiskDriveSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

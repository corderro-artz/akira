# LogicalDiskSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/LogicalDiskSnapshotProvider.cs)

```csharp
public sealed class LogicalDiskSnapshotProvider : LinuxSnapshotProvider<LogicalDiskSnapshot[]>, ISnapshotProvider<LogicalDiskSnapshot[]>
```

Reads [`LogicalDiskSnapshot`](../core/LogicalDiskSnapshot.md), one for each mounted disk or network share.

## Constructors

### LogicalDiskSnapshotProvider(ILinuxSystem?) { #logicaldisksnapshotprovider-ilinuxsystem }

```csharp
public LogicalDiskSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

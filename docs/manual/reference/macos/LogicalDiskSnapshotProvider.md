# LogicalDiskSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/LogicalDiskSnapshotProvider.cs)

```csharp
public sealed class LogicalDiskSnapshotProvider : MacOSSnapshotProvider<LogicalDiskSnapshot[]>, ISnapshotProvider<LogicalDiskSnapshot[]>
```

Reads [`LogicalDiskSnapshot`](../core/LogicalDiskSnapshot.md), one for each mounted disk or network share. Leaves out the volumes that macOS hides, such as those for updates and swap files.

## Constructors

### LogicalDiskSnapshotProvider(IMacOSSystem?) { #logicaldisksnapshotprovider-imacossystem }

```csharp
public LogicalDiskSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

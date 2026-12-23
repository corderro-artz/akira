# LogicalDiskSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/LogicalDiskSnapshotProvider.cs)

```csharp
public sealed class LogicalDiskSnapshotProvider : WmiCollectionSnapshotProvider<LogicalDiskSnapshot>, ISnapshotProvider<LogicalDiskSnapshot[]>
```

WMI provider for [`LogicalDiskSnapshot`](../core/LogicalDiskSnapshot.md). Queries Win32_LogicalDisk.

## Constructors

### LogicalDiskSnapshotProvider(IWmiQueryExecutor?) { #logicaldisksnapshotprovider-iwmiqueryexecutor }

```csharp
public LogicalDiskSnapshotProvider(IWmiQueryExecutor? executor = null)
```

**Parameters**

- `executor` - Runs the WMI query, or `null` for WMI itself.

## Properties

### WmiClassName { #wmiclassname }

```csharp
protected override string WmiClassName { get; }
```

The WMI class to query, such as `Win32_Processor`.

## Methods

### Map(WmiRow) { #map-wmirow }

```csharp
protected override LogicalDiskSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

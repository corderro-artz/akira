# BaseBoardSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/BaseBoardSnapshotProvider.cs)

```csharp
public sealed class BaseBoardSnapshotProvider : WmiSnapshotProvider<BaseBoardSnapshot>, ISnapshotProvider<BaseBoardSnapshot>
```

WMI provider for [`BaseBoardSnapshot`](../core/BaseBoardSnapshot.md). Queries Win32_BaseBoard.

## Constructors

### BaseBoardSnapshotProvider(IWmiQueryExecutor?) { #baseboardsnapshotprovider-iwmiqueryexecutor }

```csharp
public BaseBoardSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override BaseBoardSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

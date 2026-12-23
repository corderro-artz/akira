# ComputerSystemProductSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/ComputerSystemProductSnapshotProvider.cs)

```csharp
public sealed class ComputerSystemProductSnapshotProvider : WmiSnapshotProvider<ComputerSystemProductSnapshot>, ISnapshotProvider<ComputerSystemProductSnapshot>
```

WMI provider for [`ComputerSystemProductSnapshot`](../core/ComputerSystemProductSnapshot.md). Queries Win32_ComputerSystemProduct.

## Constructors

### ComputerSystemProductSnapshotProvider(IWmiQueryExecutor?) { #computersystemproductsnapshotprovider-iwmiqueryexecutor }

```csharp
public ComputerSystemProductSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override ComputerSystemProductSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

# ComputerSystemSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/ComputerSystemSnapshotProvider.cs)

```csharp
public sealed class ComputerSystemSnapshotProvider : WmiSnapshotProvider<ComputerSystemSnapshot>, ISnapshotProvider<ComputerSystemSnapshot>
```

WMI provider for [`ComputerSystemSnapshot`](../core/ComputerSystemSnapshot.md). Queries Win32_ComputerSystem.

## Constructors

### ComputerSystemSnapshotProvider(IWmiQueryExecutor?) { #computersystemsnapshotprovider-iwmiqueryexecutor }

```csharp
public ComputerSystemSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override ComputerSystemSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

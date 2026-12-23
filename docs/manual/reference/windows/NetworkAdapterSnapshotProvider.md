# NetworkAdapterSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/NetworkAdapterSnapshotProvider.cs)

```csharp
public sealed class NetworkAdapterSnapshotProvider : WmiCollectionSnapshotProvider<NetworkAdapterSnapshot>, ISnapshotProvider<NetworkAdapterSnapshot[]>
```

WMI provider for [`NetworkAdapterSnapshot`](../core/NetworkAdapterSnapshot.md). Queries Win32_NetworkAdapter.

## Constructors

### NetworkAdapterSnapshotProvider(IWmiQueryExecutor?) { #networkadaptersnapshotprovider-iwmiqueryexecutor }

```csharp
public NetworkAdapterSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override NetworkAdapterSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

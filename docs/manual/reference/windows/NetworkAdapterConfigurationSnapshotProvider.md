# NetworkAdapterConfigurationSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/NetworkAdapterConfigurationSnapshotProvider.cs)

```csharp
public sealed class NetworkAdapterConfigurationSnapshotProvider : WmiCollectionSnapshotProvider<NetworkAdapterConfigurationSnapshot>, ISnapshotProvider<NetworkAdapterConfigurationSnapshot[]>
```

WMI provider for [`NetworkAdapterConfigurationSnapshot`](../core/NetworkAdapterConfigurationSnapshot.md). Queries Win32_NetworkAdapterConfiguration.

## Constructors

### NetworkAdapterConfigurationSnapshotProvider(IWmiQueryExecutor?) { #networkadapterconfigurationsnapshotprovider-iwmiqueryexecutor }

```csharp
public NetworkAdapterConfigurationSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override NetworkAdapterConfigurationSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

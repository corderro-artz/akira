# ServiceSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/ServiceSnapshotProvider.cs)

```csharp
public sealed class ServiceSnapshotProvider : WmiCollectionSnapshotProvider<ServiceSnapshot>, ISnapshotProvider<ServiceSnapshot[]>
```

WMI provider for [`ServiceSnapshot`](../core/ServiceSnapshot.md). Queries Win32_Service.

## Constructors

### ServiceSnapshotProvider(IWmiQueryExecutor?) { #servicesnapshotprovider-iwmiqueryexecutor }

```csharp
public ServiceSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override ServiceSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

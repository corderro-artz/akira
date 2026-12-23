# FanSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/FanSnapshotProvider.cs)

```csharp
public sealed class FanSnapshotProvider : WmiCollectionSnapshotProvider<FanSnapshot>, ISnapshotProvider<FanSnapshot[]>
```

WMI provider for [`FanSnapshot`](../core/FanSnapshot.md). Queries Win32_Fan.

## Constructors

### FanSnapshotProvider(IWmiQueryExecutor?) { #fansnapshotprovider-iwmiqueryexecutor }

```csharp
public FanSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override FanSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

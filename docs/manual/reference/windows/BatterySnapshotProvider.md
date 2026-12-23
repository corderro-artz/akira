# BatterySnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/BatterySnapshotProvider.cs)

```csharp
public sealed class BatterySnapshotProvider : WmiCollectionSnapshotProvider<BatterySnapshot>, ISnapshotProvider<BatterySnapshot[]>
```

WMI provider for [`BatterySnapshot`](../core/BatterySnapshot.md). Queries Win32_Battery.

## Constructors

### BatterySnapshotProvider(IWmiQueryExecutor?) { #batterysnapshotprovider-iwmiqueryexecutor }

```csharp
public BatterySnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override BatterySnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

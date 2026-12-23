# ThermalZoneSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/ThermalZoneSnapshotProvider.cs)

```csharp
public sealed class ThermalZoneSnapshotProvider : WmiCollectionSnapshotProvider<ThermalZoneSnapshot>, ISnapshotProvider<ThermalZoneSnapshot[]>
```

WMI provider for [`ThermalZoneSnapshot`](../core/ThermalZoneSnapshot.md). Queries MSAcpi_ThermalZoneTemperature from root\WMI.

## Constructors

### ThermalZoneSnapshotProvider(IWmiQueryExecutor?) { #thermalzonesnapshotprovider-iwmiqueryexecutor }

```csharp
public ThermalZoneSnapshotProvider(IWmiQueryExecutor? executor = null)
```

**Parameters**

- `executor` - Runs the WMI query, or `null` for WMI itself.

## Properties

### WmiClassName { #wmiclassname }

```csharp
protected override string WmiClassName { get; }
```

The WMI class to query, such as `Win32_Processor`.

### WmiNamespace { #wminamespace }

```csharp
protected override string WmiNamespace { get; }
```

The WMI namespace to query (default: `root\CIMV2`).

## Methods

### Map(WmiRow) { #map-wmirow }

```csharp
protected override ThermalZoneSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

# VolumeSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/VolumeSnapshotProvider.cs)

```csharp
public sealed class VolumeSnapshotProvider : WmiCollectionSnapshotProvider<VolumeSnapshot>, ISnapshotProvider<VolumeSnapshot[]>
```

WMI provider for [`VolumeSnapshot`](../core/VolumeSnapshot.md). Queries Win32_Volume.

## Constructors

### VolumeSnapshotProvider(IWmiQueryExecutor?) { #volumesnapshotprovider-iwmiqueryexecutor }

```csharp
public VolumeSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override VolumeSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

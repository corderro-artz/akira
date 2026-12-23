# DiskDriveSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/DiskDriveSnapshotProvider.cs)

```csharp
public sealed class DiskDriveSnapshotProvider : WmiCollectionSnapshotProvider<DiskDriveSnapshot>, ISnapshotProvider<DiskDriveSnapshot[]>
```

WMI provider for [`DiskDriveSnapshot`](../core/DiskDriveSnapshot.md). Queries Win32_DiskDrive.

## Constructors

### DiskDriveSnapshotProvider(IWmiQueryExecutor?) { #diskdrivesnapshotprovider-iwmiqueryexecutor }

```csharp
public DiskDriveSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override DiskDriveSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

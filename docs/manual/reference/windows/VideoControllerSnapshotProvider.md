# VideoControllerSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/VideoControllerSnapshotProvider.cs)

```csharp
public sealed class VideoControllerSnapshotProvider : WmiCollectionSnapshotProvider<VideoControllerSnapshot>, ISnapshotProvider<VideoControllerSnapshot[]>
```

WMI provider for [`VideoControllerSnapshot`](../core/VideoControllerSnapshot.md). Queries Win32_VideoController, and the registry for the memory size.

## Constructors

### VideoControllerSnapshotProvider(IWmiQueryExecutor?) { #videocontrollersnapshotprovider-iwmiqueryexecutor }

```csharp
public VideoControllerSnapshotProvider(IWmiQueryExecutor? executor = null)
```

Initializes the provider.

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
protected override VideoControllerSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

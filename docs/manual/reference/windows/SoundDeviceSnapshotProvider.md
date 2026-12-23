# SoundDeviceSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/SoundDeviceSnapshotProvider.cs)

```csharp
public sealed class SoundDeviceSnapshotProvider : WmiCollectionSnapshotProvider<SoundDeviceSnapshot>, ISnapshotProvider<SoundDeviceSnapshot[]>
```

WMI provider for [`SoundDeviceSnapshot`](../core/SoundDeviceSnapshot.md). Queries Win32_SoundDevice.

## Constructors

### SoundDeviceSnapshotProvider(IWmiQueryExecutor?) { #sounddevicesnapshotprovider-iwmiqueryexecutor }

```csharp
public SoundDeviceSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override SoundDeviceSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

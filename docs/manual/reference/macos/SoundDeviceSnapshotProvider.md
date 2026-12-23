# SoundDeviceSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/SoundDeviceSnapshotProvider.cs)

```csharp
public sealed class SoundDeviceSnapshotProvider : MacOSSnapshotProvider<SoundDeviceSnapshot[]>, ISnapshotProvider<SoundDeviceSnapshot[]>
```

Reads [`SoundDeviceSnapshot`](../core/SoundDeviceSnapshot.md), including virtual devices added by applications.

## Constructors

### SoundDeviceSnapshotProvider(IMacOSSystem?) { #sounddevicesnapshotprovider-imacossystem }

```csharp
public SoundDeviceSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

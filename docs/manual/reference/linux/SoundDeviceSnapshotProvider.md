# SoundDeviceSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/SoundDeviceSnapshotProvider.cs)

```csharp
public sealed class SoundDeviceSnapshotProvider : LinuxSnapshotProvider<SoundDeviceSnapshot[]>, ISnapshotProvider<SoundDeviceSnapshot[]>
```

Reads [`SoundDeviceSnapshot`](../core/SoundDeviceSnapshot.md) from the ALSA cards in /proc/asound/cards.

## Constructors

### SoundDeviceSnapshotProvider(ILinuxSystem?) { #sounddevicesnapshotprovider-ilinuxsystem }

```csharp
public SoundDeviceSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

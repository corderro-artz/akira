# VideoControllerSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/VideoControllerSnapshotProvider.cs)

```csharp
public sealed class VideoControllerSnapshotProvider : LinuxSnapshotProvider<VideoControllerSnapshot[]>, ISnapshotProvider<VideoControllerSnapshot[]>
```

Reads [`VideoControllerSnapshot`](../core/VideoControllerSnapshot.md) from /sys/class/drm.

## Constructors

### VideoControllerSnapshotProvider(ILinuxSystem?) { #videocontrollersnapshotprovider-ilinuxsystem }

```csharp
public VideoControllerSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

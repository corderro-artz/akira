# VideoControllerSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/VideoControllerSnapshotProvider.cs)

```csharp
public sealed class VideoControllerSnapshotProvider : MacOSSnapshotProvider<VideoControllerSnapshot[]>, ISnapshotProvider<VideoControllerSnapshot[]>
```

Reads [`VideoControllerSnapshot`](../core/VideoControllerSnapshot.md) from the graphics drivers.

## Constructors

### VideoControllerSnapshotProvider(IMacOSSystem?) { #videocontrollersnapshotprovider-imacossystem }

```csharp
public VideoControllerSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

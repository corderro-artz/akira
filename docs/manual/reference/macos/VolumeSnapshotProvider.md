# VolumeSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/VolumeSnapshotProvider.cs)

```csharp
public sealed class VolumeSnapshotProvider : MacOSSnapshotProvider<VolumeSnapshot[]>, ISnapshotProvider<VolumeSnapshot[]>
```

Reads [`VolumeSnapshot`](../core/VolumeSnapshot.md), one for each local volume, including those that are not mounted. The volumes in one APFS container share its capacity and free space.

## Constructors

### VolumeSnapshotProvider(IMacOSSystem?) { #volumesnapshotprovider-imacossystem }

```csharp
public VolumeSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

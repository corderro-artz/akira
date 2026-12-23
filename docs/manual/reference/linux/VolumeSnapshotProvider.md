# VolumeSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/VolumeSnapshotProvider.cs)

```csharp
public sealed class VolumeSnapshotProvider : LinuxSnapshotProvider<VolumeSnapshot[]>, ISnapshotProvider<VolumeSnapshot[]>
```

Reads [`VolumeSnapshot`](../core/VolumeSnapshot.md), one for each local file system, including those that are not mounted.

## Constructors

### VolumeSnapshotProvider(ILinuxSystem?) { #volumesnapshotprovider-ilinuxsystem }

```csharp
public VolumeSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

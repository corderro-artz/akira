# BiosSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/BiosSnapshotProvider.cs)

```csharp
public sealed class BiosSnapshotProvider : LinuxSnapshotProvider<BiosSnapshot>, ISnapshotProvider<BiosSnapshot>
```

Reads [`BiosSnapshot`](../core/BiosSnapshot.md) from the firmware tables in /sys/class/dmi/id.

## Constructors

### BiosSnapshotProvider(ILinuxSystem?) { #biossnapshotprovider-ilinuxsystem }

```csharp
public BiosSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

# FanSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/FanSnapshotProvider.cs)

```csharp
public sealed class FanSnapshotProvider : LinuxSnapshotProvider<FanSnapshot[]>, ISnapshotProvider<FanSnapshot[]>
```

Reads [`FanSnapshot`](../core/FanSnapshot.md) from the hardware monitors in /sys/class/hwmon.

## Constructors

### FanSnapshotProvider(ILinuxSystem?) { #fansnapshotprovider-ilinuxsystem }

```csharp
public FanSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

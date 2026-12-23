# ThermalZoneSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/ThermalZoneSnapshotProvider.cs)

```csharp
public sealed class ThermalZoneSnapshotProvider : LinuxSnapshotProvider<ThermalZoneSnapshot[]>, ISnapshotProvider<ThermalZoneSnapshot[]>
```

Reads [`ThermalZoneSnapshot`](../core/ThermalZoneSnapshot.md) from /sys/class/thermal.

## Constructors

### ThermalZoneSnapshotProvider(ILinuxSystem?) { #thermalzonesnapshotprovider-ilinuxsystem }

```csharp
public ThermalZoneSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

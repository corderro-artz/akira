# BatterySnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/BatterySnapshotProvider.cs)

```csharp
public sealed class BatterySnapshotProvider : LinuxSnapshotProvider<BatterySnapshot[]>, ISnapshotProvider<BatterySnapshot[]>
```

Reads [`BatterySnapshot`](../core/BatterySnapshot.md) from /sys/class/power_supply.

## Constructors

### BatterySnapshotProvider(ILinuxSystem?) { #batterysnapshotprovider-ilinuxsystem }

```csharp
public BatterySnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

# BatterySnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/BatterySnapshotProvider.cs)

```csharp
public sealed class BatterySnapshotProvider : MacOSSnapshotProvider<BatterySnapshot[]>, ISnapshotProvider<BatterySnapshot[]>
```

Reads [`BatterySnapshot`](../core/BatterySnapshot.md) from the battery driver. Capacities are left out, because macOS reports them in milliampere-hours, without the voltage needed to convert them.

## Constructors

### BatterySnapshotProvider(IMacOSSystem?) { #batterysnapshotprovider-imacossystem }

```csharp
public BatterySnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

# ThermalZoneSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/ThermalZoneSnapshotProvider.cs)

```csharp
public sealed class ThermalZoneSnapshotProvider : MacOSSnapshotProvider<ThermalZoneSnapshot[]>, ISnapshotProvider<ThermalZoneSnapshot[]>
```

Reads [`ThermalZoneSnapshot`](../core/ThermalZoneSnapshot.md) from the system management controller. The sensors have a key such as `TC0P` as their only name.

## Constructors

### ThermalZoneSnapshotProvider(IMacOSSystem?) { #thermalzonesnapshotprovider-imacossystem }

```csharp
public ThermalZoneSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

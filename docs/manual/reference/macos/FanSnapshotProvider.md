# FanSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/FanSnapshotProvider.cs)

```csharp
public sealed class FanSnapshotProvider : MacOSSnapshotProvider<FanSnapshot[]>, ISnapshotProvider<FanSnapshot[]>
```

Reads [`FanSnapshot`](../core/FanSnapshot.md) from the system management controller.

## Constructors

### FanSnapshotProvider(IMacOSSystem?) { #fansnapshotprovider-imacossystem }

```csharp
public FanSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

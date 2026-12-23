# BiosSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/BiosSnapshotProvider.cs)

```csharp
public sealed class BiosSnapshotProvider : MacOSSnapshotProvider<BiosSnapshot>, ISnapshotProvider<BiosSnapshot>
```

Reads [`BiosSnapshot`](../core/BiosSnapshot.md) from the device tree.

## Constructors

### BiosSnapshotProvider(IMacOSSystem?) { #biossnapshotprovider-imacossystem }

```csharp
public BiosSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

# ComputerSystemProductSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/ComputerSystemProductSnapshotProvider.cs)

```csharp
public sealed class ComputerSystemProductSnapshotProvider : MacOSSnapshotProvider<ComputerSystemProductSnapshot>, ISnapshotProvider<ComputerSystemProductSnapshot>
```

Reads [`ComputerSystemProductSnapshot`](../core/ComputerSystemProductSnapshot.md) from the platform device.

## Constructors

### ComputerSystemProductSnapshotProvider(IMacOSSystem?) { #computersystemproductsnapshotprovider-imacossystem }

```csharp
public ComputerSystemProductSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

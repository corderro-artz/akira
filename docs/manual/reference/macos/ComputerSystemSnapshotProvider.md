# ComputerSystemSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/ComputerSystemSnapshotProvider.cs)

```csharp
public sealed class ComputerSystemSnapshotProvider : MacOSSnapshotProvider<ComputerSystemSnapshot>, ISnapshotProvider<ComputerSystemSnapshot>
```

Reads [`ComputerSystemSnapshot`](../core/ComputerSystemSnapshot.md) from the platform device and the kernel.

## Constructors

### ComputerSystemSnapshotProvider(IMacOSSystem?) { #computersystemsnapshotprovider-imacossystem }

```csharp
public ComputerSystemSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

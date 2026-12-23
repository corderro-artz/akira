# ComputerSystemProductSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/ComputerSystemProductSnapshotProvider.cs)

```csharp
public sealed class ComputerSystemProductSnapshotProvider : LinuxSnapshotProvider<ComputerSystemProductSnapshot>, ISnapshotProvider<ComputerSystemProductSnapshot>
```

Reads [`ComputerSystemProductSnapshot`](../core/ComputerSystemProductSnapshot.md) from the firmware tables in /sys/class/dmi/id.

## Constructors

### ComputerSystemProductSnapshotProvider(ILinuxSystem?) { #computersystemproductsnapshotprovider-ilinuxsystem }

```csharp
public ComputerSystemProductSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

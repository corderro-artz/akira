# ComputerSystemSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/ComputerSystemSnapshotProvider.cs)

```csharp
public sealed class ComputerSystemSnapshotProvider : LinuxSnapshotProvider<ComputerSystemSnapshot>, ISnapshotProvider<ComputerSystemSnapshot>
```

Reads [`ComputerSystemSnapshot`](../core/ComputerSystemSnapshot.md) from /proc and /sys/class/dmi/id.

## Constructors

### ComputerSystemSnapshotProvider(ILinuxSystem?) { #computersystemsnapshotprovider-ilinuxsystem }

```csharp
public ComputerSystemSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

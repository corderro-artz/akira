# PhysicalMemorySnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/PhysicalMemorySnapshotProvider.cs)

```csharp
public sealed class PhysicalMemorySnapshotProvider : LinuxSnapshotProvider<PhysicalMemorySnapshot[]>, ISnapshotProvider<PhysicalMemorySnapshot[]>
```

Reads [`PhysicalMemorySnapshot`](../core/PhysicalMemorySnapshot.md) from the SMBIOS table. Needs root.

## Constructors

### PhysicalMemorySnapshotProvider(ILinuxSystem?) { #physicalmemorysnapshotprovider-ilinuxsystem }

```csharp
public PhysicalMemorySnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

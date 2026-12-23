# PhysicalMemorySnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/PhysicalMemorySnapshotProvider.cs)

```csharp
public sealed class PhysicalMemorySnapshotProvider : MacOSSnapshotProvider<PhysicalMemorySnapshot[]>, ISnapshotProvider<PhysicalMemorySnapshot[]>
```

Reads [`PhysicalMemorySnapshot`](../core/PhysicalMemorySnapshot.md) from the SMBIOS table of Intel Macs. Apple silicon has no table and no modules: its memory is part of the processor.

## Constructors

### PhysicalMemorySnapshotProvider(IMacOSSystem?) { #physicalmemorysnapshotprovider-imacossystem }

```csharp
public PhysicalMemorySnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

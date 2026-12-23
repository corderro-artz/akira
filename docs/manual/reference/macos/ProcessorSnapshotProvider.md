# ProcessorSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/ProcessorSnapshotProvider.cs)

```csharp
public sealed class ProcessorSnapshotProvider : MacOSSnapshotProvider<ProcessorSnapshot[]>, ISnapshotProvider<ProcessorSnapshot[]>
```

Reads [`ProcessorSnapshot`](../core/ProcessorSnapshot.md) from the kernel.

## Constructors

### ProcessorSnapshotProvider(IMacOSSystem?) { #processorsnapshotprovider-imacossystem }

```csharp
public ProcessorSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

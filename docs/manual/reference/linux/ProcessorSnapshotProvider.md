# ProcessorSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.Linux/Providers/ProcessorSnapshotProvider.cs)

```csharp
public sealed class ProcessorSnapshotProvider : LinuxSnapshotProvider<ProcessorSnapshot[]>, ISnapshotProvider<ProcessorSnapshot[]>
```

Reads [`ProcessorSnapshot`](../core/ProcessorSnapshot.md) from /proc/cpuinfo, /proc/stat and /sys/devices/system/cpu.

## Constructors

### ProcessorSnapshotProvider(ILinuxSystem?) { #processorsnapshotprovider-ilinuxsystem }

```csharp
public ProcessorSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

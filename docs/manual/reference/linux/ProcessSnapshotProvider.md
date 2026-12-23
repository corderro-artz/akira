# ProcessSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/ProcessSnapshotProvider.cs)

```csharp
public sealed class ProcessSnapshotProvider : LinuxSnapshotProvider<ProcessSnapshot[]>, ISnapshotProvider<ProcessSnapshot[]>
```

Reads [`ProcessSnapshot`](../core/ProcessSnapshot.md) from /proc/[pid]. Without root, the executable path, handle count and I/O of other users' processes are not available.

## Constructors

### ProcessSnapshotProvider(ILinuxSystem?, bool) { #processsnapshotprovider-ilinuxsystem-bool }

```csharp
public ProcessSnapshotProvider(ILinuxSystem? system = null, bool includeCommandLine = false)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.
- `includeCommandLine` - Whether to include command lines, which can contain secrets.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

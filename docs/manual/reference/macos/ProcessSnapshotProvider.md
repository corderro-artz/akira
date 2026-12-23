# ProcessSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/ProcessSnapshotProvider.cs)

```csharp
public sealed class ProcessSnapshotProvider : MacOSSnapshotProvider<ProcessSnapshot[]>, ISnapshotProvider<ProcessSnapshot[]>
```

Reads [`ProcessSnapshot`](../core/ProcessSnapshot.md) for each running process. Without root, the command line and resource use of other users' processes are not available.

## Constructors

### ProcessSnapshotProvider(IMacOSSystem?, bool) { #processsnapshotprovider-imacossystem-bool }

```csharp
public ProcessSnapshotProvider(IMacOSSystem? system = null, bool includeCommandLine = false)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.
- `includeCommandLine` - Whether to include command lines, which can contain secrets.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

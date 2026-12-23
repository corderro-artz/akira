# MacOSSnapshotProvider&lt;TSnapshot&gt;

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/MacOSSnapshotProvider.cs)

```csharp
public abstract class MacOSSnapshotProvider<TSnapshot> : ISnapshotProvider<TSnapshot>
```

Base class for the macOS providers. Turns errors into results: a source the system does not have is unsupported, and values the current user may not read make the result partial.

**Type parameters**

- `TSnapshot` - The snapshot type returned by the provider.

## Properties

### SourceName { #sourcename }

```csharp
protected abstract string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

## Methods

### GetSnapshotAsync(CancellationToken) { #getsnapshotasync-cancellationtoken }

```csharp
public Task<SnapshotResult<TSnapshot>> GetSnapshotAsync(CancellationToken cancellationToken = default)
```

Collects a snapshot and returns it wrapped in a [`SnapshotResult<T>`](../core/SnapshotResult.md) containing the data, timing, and success/failure metadata.

**Parameters**

- `cancellationToken` - Cancels the collection.

**Returns**

The result. Errors other than cancellation are reported in it, not thrown.

**Exceptions**

- `OperationCanceledException` - The token was cancelled.

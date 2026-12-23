# ISnapshotProvider&lt;TSnapshot&gt;

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/ISnapshotProvider.cs)

```csharp
public interface ISnapshotProvider<TSnapshot>
```

Defines a provider that collects a typed system snapshot.

**Type parameters**

- `TSnapshot` - The snapshot type returned by the provider.

## Methods

### GetSnapshotAsync(CancellationToken) { #getsnapshotasync-cancellationtoken }

```csharp
Task<SnapshotResult<TSnapshot>> GetSnapshotAsync(CancellationToken cancellationToken = default)
```

Collects a snapshot and returns it wrapped in a [`SnapshotResult<T>`](SnapshotResult.md) containing the data, timing, and success/failure metadata.

**Parameters**

- `cancellationToken` - Cancels the collection.

**Returns**

The result. Errors other than cancellation are reported in it, not thrown.

**Exceptions**

- `OperationCanceledException` - The token was cancelled.

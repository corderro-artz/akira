# ProviderRunner

Namespace `Vaporsoft.Akira.Shared` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Shared/ProviderRunner.cs)

```csharp
internal static class ProviderRunner
```

Turns what a provider reads, or the error it ends with, into a result.

## Methods

### RunAsync&lt;T, TReader&gt;(string, TReader, Func&lt;TReader, T&gt;, CancellationToken) { #runasync-t-treader-string-treader-func-treader-t-cancellationtoken }

```csharp
public static Task<SnapshotResult<T>> RunAsync<T, TReader>(string source, TReader reader, Func<TReader, T> read, CancellationToken cancellationToken) where TReader : FileReader
```

Reads a snapshot. Warnings of the reader mark the result as partial. Only cancellation escapes; other errors become results.

**Type parameters**

- `T` - The type of the snapshot.
- `TReader` - The type of the reader.

**Parameters**

- `source` - The main source, for [`SnapshotResult<T>.Source`](../../reference/core/SnapshotResult.md#properties).
- `reader` - Reads the values.
- `read` - Creates the snapshot with the reader.
- `cancellationToken` - Cancels the snapshot.

**Returns**

The result.

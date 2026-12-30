# WmiProvider&lt;TSnapshot, TResult&gt;

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.Windows/WmiProvider.cs)

```csharp
public abstract class WmiProvider<TSnapshot, TResult> : ISnapshotProvider<TResult>
```

What [`WmiSnapshotProvider<TSnapshot>`](WmiSnapshotProvider.md) and [`WmiCollectionSnapshotProvider<TSnapshot>`](WmiCollectionSnapshotProvider.md) have in common: they query a WMI class, map its objects, and turn errors into results.

**Type parameters**

- `TSnapshot` - The snapshot of one WMI object.
- `TResult` - What the provider returns: one snapshot, or an array of them.

## Properties

### SourceName { #sourcename }

```csharp
protected virtual string SourceName { get; }
```

The name of the source in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

### WmiClassName { #wmiclassname }

```csharp
protected abstract string WmiClassName { get; }
```

The WMI class to query, such as `Win32_Processor`.

### WmiNamespace { #wminamespace }

```csharp
protected virtual string WmiNamespace { get; }
```

The WMI namespace to query (default: `root\CIMV2`).

## Methods

### GetSnapshotAsync(CancellationToken) { #getsnapshotasync-cancellationtoken }

```csharp
public virtual Task<SnapshotResult<TResult>> GetSnapshotAsync(CancellationToken cancellationToken = default)
```

Collects a snapshot and returns it wrapped in a [`SnapshotResult<T>`](../core/SnapshotResult.md) containing the data, timing, and success/failure metadata.

**Parameters**

- `cancellationToken` - Cancels the collection.

**Returns**

The result. Errors other than cancellation are reported in it, not thrown.

**Exceptions**

- `OperationCanceledException` - The token was cancelled.

### Map(WmiRow) { #map-wmirow }

```csharp
protected abstract TSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.

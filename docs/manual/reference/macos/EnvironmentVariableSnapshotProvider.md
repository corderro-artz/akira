# EnvironmentVariableSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/EnvironmentVariableSnapshotProvider.cs)

```csharp
public sealed class EnvironmentVariableSnapshotProvider : MacOSSnapshotProvider<EnvironmentVariableSnapshot[]>, ISnapshotProvider<EnvironmentVariableSnapshot[]>
```

Reads [`EnvironmentVariableSnapshot`](../core/EnvironmentVariableSnapshot.md): the variables of this process.

## Constructors

### EnvironmentVariableSnapshotProvider(IMacOSSystem?, bool) { #environmentvariablesnapshotprovider-imacossystem-bool }

```csharp
public EnvironmentVariableSnapshotProvider(IMacOSSystem? system = null, bool includeValues = false)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.
- `includeValues` - Whether to include variable values, which can contain secrets.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

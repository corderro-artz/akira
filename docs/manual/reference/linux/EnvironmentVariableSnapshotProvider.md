# EnvironmentVariableSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/EnvironmentVariableSnapshotProvider.cs)

```csharp
public sealed class EnvironmentVariableSnapshotProvider : LinuxSnapshotProvider<EnvironmentVariableSnapshot[]>, ISnapshotProvider<EnvironmentVariableSnapshot[]>
```

Reads [`EnvironmentVariableSnapshot`](../core/EnvironmentVariableSnapshot.md) from /proc/self/environ: the variables this process was started with. Those also set for all users in /etc/environment are marked as system variables.

## Constructors

### EnvironmentVariableSnapshotProvider(ILinuxSystem?, bool) { #environmentvariablesnapshotprovider-ilinuxsystem-bool }

```csharp
public EnvironmentVariableSnapshotProvider(ILinuxSystem? system = null, bool includeValues = false)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.
- `includeValues` - Whether to include variable values, which can contain secrets.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

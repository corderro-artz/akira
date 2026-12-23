# ServiceSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/ServiceSnapshotProvider.cs)

```csharp
public sealed class ServiceSnapshotProvider : MacOSSnapshotProvider<ServiceSnapshot[]>, ISnapshotProvider<ServiceSnapshot[]>
```

Reads [`ServiceSnapshot`](../core/ServiceSnapshot.md) from the daemons that launchd manages. A service counts as running if launchd has started a process with its program. If other services use the same program, its state is unknown.

## Constructors

### ServiceSnapshotProvider(IMacOSSystem?) { #servicesnapshotprovider-imacossystem }

```csharp
public ServiceSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

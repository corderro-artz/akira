# ServiceSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/ServiceSnapshotProvider.cs)

```csharp
public sealed class ServiceSnapshotProvider : LinuxSnapshotProvider<ServiceSnapshot[]>, ISnapshotProvider<ServiceSnapshot[]>
```

Reads [`ServiceSnapshot`](../core/ServiceSnapshot.md) from the systemd unit files, and which services have running processes from the control groups. Settings changed by drop-in files are not applied.

## Constructors

### ServiceSnapshotProvider(ILinuxSystem?) { #servicesnapshotprovider-ilinuxsystem }

```csharp
public ServiceSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

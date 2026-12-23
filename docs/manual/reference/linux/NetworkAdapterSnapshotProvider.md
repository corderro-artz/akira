# NetworkAdapterSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/NetworkAdapterSnapshotProvider.cs)

```csharp
public sealed class NetworkAdapterSnapshotProvider : LinuxSnapshotProvider<NetworkAdapterSnapshot[]>, ISnapshotProvider<NetworkAdapterSnapshot[]>
```

Reads [`NetworkAdapterSnapshot`](../core/NetworkAdapterSnapshot.md) from /sys/class/net.

## Constructors

### NetworkAdapterSnapshotProvider(ILinuxSystem?) { #networkadaptersnapshotprovider-ilinuxsystem }

```csharp
public NetworkAdapterSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

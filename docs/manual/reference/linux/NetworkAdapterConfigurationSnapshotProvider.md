# NetworkAdapterConfigurationSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/NetworkAdapterConfigurationSnapshotProvider.cs)

```csharp
public sealed class NetworkAdapterConfigurationSnapshotProvider : LinuxSnapshotProvider<NetworkAdapterConfigurationSnapshot[]>, ISnapshotProvider<NetworkAdapterConfigurationSnapshot[]>
```

Reads [`NetworkAdapterConfigurationSnapshot`](../core/NetworkAdapterConfigurationSnapshot.md) from /proc/net, /sys/class/net and resolv.conf. DHCP details are available only when systemd-networkd manages the interface.

## Constructors

### NetworkAdapterConfigurationSnapshotProvider(ILinuxSystem?) { #networkadapterconfigurationsnapshotprovider-ilinuxsystem }

```csharp
public NetworkAdapterConfigurationSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

# NetworkAdapterConfigurationSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/NetworkAdapterConfigurationSnapshotProvider.cs)

```csharp
public sealed class NetworkAdapterConfigurationSnapshotProvider : MacOSSnapshotProvider<NetworkAdapterConfigurationSnapshot[]>, ISnapshotProvider<NetworkAdapterConfigurationSnapshot[]>
```

Reads [`NetworkAdapterConfigurationSnapshot`](../core/NetworkAdapterConfigurationSnapshot.md) for each network interface except loopback. The name servers are those macOS uses by default, not those of a single VPN.

## Constructors

### NetworkAdapterConfigurationSnapshotProvider(IMacOSSystem?) { #networkadapterconfigurationsnapshotprovider-imacossystem }

```csharp
public NetworkAdapterConfigurationSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

# NetworkAdapterSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/NetworkAdapterSnapshotProvider.cs)

```csharp
public sealed class NetworkAdapterSnapshotProvider : MacOSSnapshotProvider<NetworkAdapterSnapshot[]>, ISnapshotProvider<NetworkAdapterSnapshot[]>
```

Reads [`NetworkAdapterSnapshot`](../core/NetworkAdapterSnapshot.md) for each network interface except loopback.

## Constructors

### NetworkAdapterSnapshotProvider(IMacOSSystem?) { #networkadaptersnapshotprovider-imacossystem }

```csharp
public NetworkAdapterSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).

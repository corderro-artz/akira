# NetworkAdapterSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/NetworkAdapterSnapshotProvider.cs)

The internal and private members of [`NetworkAdapterSnapshotProvider`](../../reference/macos/NetworkAdapterSnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Interfaces = "IONetworkInterface"` | `string` | The registry class of all network interfaces. |

## Methods

### Map(NetworkInterfaceInfo, RegistryEntry?, string?) { #map-networkinterfaceinfo-registryentry-string }

```csharp
private static NetworkAdapterSnapshot Map(NetworkInterfaceInfo item, RegistryEntry? device, string? host)
```

Reads one network interface.

**Parameters**

- `item` - The interface.
- `device` - Its entry in the registry, or `null` if it has none.
- `host` - The name of the computer.

**Returns**

The snapshot.

### Read(MacOSReader) { #read-macosreader }

```csharp
private protected override NetworkAdapterSnapshot[] Read(MacOSReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

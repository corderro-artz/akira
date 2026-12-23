# NetworkAdapterSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/NetworkAdapterSnapshotProvider.cs)

The internal and private members of [`NetworkAdapterSnapshotProvider`](../../reference/linux/NetworkAdapterSnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Ethernet = "1"` | `string` | The type of Ethernet and Wi-Fi interfaces (ARPHRD_ETHER). |

## Methods

### Map(LinuxReader, string) { #map-linuxreader-string }

```csharp
private static NetworkAdapterSnapshot Map(LinuxReader reader, string name)
```

Reads one network interface.

**Parameters**

- `reader` - Reads the files.
- `name` - The name of the interface, such as `eth0`.

**Returns**

The snapshot.

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected override NetworkAdapterSnapshot[] Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

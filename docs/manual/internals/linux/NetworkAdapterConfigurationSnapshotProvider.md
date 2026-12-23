# NetworkAdapterConfigurationSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/NetworkAdapterConfigurationSnapshotProvider.cs)

The internal and private members of [`NetworkAdapterConfigurationSnapshotProvider`](../../reference/linux/NetworkAdapterConfigurationSnapshotProvider.md).

## Methods

### Gateways(LinuxReader) { #gateways-linuxreader }

```csharp
private static IEnumerable<(string Interface, string Address, ushort Metric)> Gateways(LinuxReader reader)
```

Reads the default routes from the routing tables of the kernel.

**Parameters**

- `reader` - Reads the tables.

**Returns**

The gateways with their interface and metric.

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected override NetworkAdapterConfigurationSnapshot[] Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

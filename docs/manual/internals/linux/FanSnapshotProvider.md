# FanSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/FanSnapshotProvider.cs)

The internal and private members of [`FanSnapshotProvider`](../../reference/linux/FanSnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Monitors = "/sys/class/hwmon"` | `string` | The directory with one entry for each chip that measures the hardware. |

## Methods

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected override FanSnapshot[] Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

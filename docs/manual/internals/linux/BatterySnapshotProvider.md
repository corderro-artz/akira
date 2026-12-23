# BatterySnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/BatterySnapshotProvider.cs)

The internal and private members of [`BatterySnapshotProvider`](../../reference/linux/BatterySnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Supplies = "/sys/class/power_supply"` | `string` | The directory with one entry for each battery and power supply. |

## Methods

### Map(LinuxReader, string, string) { #map-linuxreader-string-string }

```csharp
private static BatterySnapshot Map(LinuxReader reader, string name, string path)
```

Reads one battery.

**Parameters**

- `reader` - Reads the files.
- `name` - The name of the battery, such as `BAT0`.
- `path` - Full path of its directory.

**Returns**

The snapshot.

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected override BatterySnapshot[] Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

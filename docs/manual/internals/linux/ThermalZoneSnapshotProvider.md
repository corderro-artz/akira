# ThermalZoneSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/ThermalZoneSnapshotProvider.cs)

The internal and private members of [`ThermalZoneSnapshotProvider`](../../reference/linux/ThermalZoneSnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Zones = "/sys/class/thermal"` | `string` | The directory with one entry for each thermal zone. |

## Methods

### Map(LinuxReader, string) { #map-linuxreader-string }

```csharp
private static ThermalZoneSnapshot Map(LinuxReader reader, string name)
```

Reads one thermal zone.

**Parameters**

- `reader` - Reads the files.
- `name` - The name of the zone, such as `thermal_zone0`.

**Returns**

The snapshot.

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected override ThermalZoneSnapshot[] Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

### TenthsKelvin(string?) { #tenthskelvin-string }

```csharp
private static uint? TenthsKelvin(string? value)
```

Converts thousandths of a degree Celsius. Values at or below absolute zero mean "not set".

**Parameters**

- `value` - The text from the file.

**Returns**

The temperature in tenths of a kelvin.

# BatterySnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/BatterySnapshotProvider.cs)

The internal and private members of [`BatterySnapshotProvider`](../../reference/macos/BatterySnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Battery = "AppleSmartBattery"` | `string` | The registry class of the battery driver. |

## Methods

### Batteries(MacOSReader) { #batteries-macosreader }

```csharp
internal static IEnumerable<RegistryEntry> Batteries(MacOSReader reader)
```

Returns the installed batteries. Desktops can have the entry without a battery in it.

**Parameters**

- `reader` - Reads the registry.

**Returns**

The batteries.

### Map(IReadOnlyDictionary&lt;string, object?&gt;, string?) { #map-ireadonlydictionary-string-object-string }

```csharp
private static BatterySnapshot Map(IReadOnlyDictionary<string, object?> battery, string? host)
```

Reads one battery.

**Parameters**

- `battery` - The properties of its driver.
- `host` - The name of the computer.

**Returns**

The snapshot.

### Read(MacOSReader) { #read-macosreader }

```csharp
private protected override BatterySnapshot[] Read(MacOSReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

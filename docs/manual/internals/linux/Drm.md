# Drm

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Sources/Drm.cs)

```csharp
internal static class Drm
```

Graphics cards and their connectors, from /sys/class/drm.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Path = "/sys/class/drm"` | `string` | The directory with one entry for each card and connector. |

## Methods

### Cards(LinuxReader) { #cards-linuxreader }

```csharp
public static IEnumerable<string> Cards(LinuxReader reader)
```

Lists the graphics cards.

**Parameters**

- `reader` - Reads the directory.

**Returns**

The names, such as `card0`.

### ConnectedMonitors(LinuxReader) { #connectedmonitors-linuxreader }

```csharp
public static IEnumerable<string> ConnectedMonitors(LinuxReader reader)
```

Lists the connectors with a monitor.

**Parameters**

- `reader` - Reads the directory.

**Returns**

The names, such as `card0-HDMI-A-1`.

### Resolution(LinuxReader, string) { #resolution-linuxreader-string }

```csharp
public static (uint Width, uint Height)? Resolution(LinuxReader reader, string connector)
```

Returns the preferred resolution of an enabled connector, which is its first mode.

**Parameters**

- `reader` - Reads the files of the connector.
- `connector` - The name of the connector.

**Returns**

The resolution in pixels, or `null` if the connector is not in use.

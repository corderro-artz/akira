# Drm

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.Linux/Sources/Drm.cs)

```csharp
internal static class Drm
```

Graphics cards and their connectors, from /sys/class/drm.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Path = "/sys/class/drm"` | `string` | The directory with one entry for each card and connector. |

## Methods

### Card(string) { #card-string }

```csharp
public static string Card(string connector)
```

Identifies the DRM adapter associated with a connector name.

**Parameters**

- `connector` - The DRM connector.

**Returns**

The card name.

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

### Current(LinuxReader, string) { #current-linuxreader-string }

```csharp
public static LinuxDisplayMode? Current(LinuxReader reader, string connector)
```

Queries the current scanout mode rather than the list of supported modes.

**Parameters**

- `reader` - Reads the running system.
- `connector` - The DRM connector.

**Returns**

The active mode if accessible.

### Resolution(LinuxReader, string) { #resolution-linuxreader-string }

```csharp
public static (uint Width, uint Height)? Resolution(LinuxReader reader, string connector)
```

Returns the first advertised resolution of a connector, conventionally its preferred mode. This is never evidence of the current mode.

**Parameters**

- `reader` - Reads the files of the connector.
- `connector` - The name of the connector.

**Returns**

The advertised resolution in pixels, or null.

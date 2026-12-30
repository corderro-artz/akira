# DrmMode

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.Linux/Sources/DrmMode.cs)

```csharp
internal static class DrmMode
```

Read-only libdrm mode queries. No modesetting or compositor control is performed.

## Methods

### drmModeFreeConnector(Connector*) { #drmmodefreeconnector-connector }

```csharp
private static extern void drmModeFreeConnector(DrmMode.Connector* connector)
```

Invokes the native drmModeFreeConnector operation.

**Parameters**

- `connector` - Native connector argument.

### drmModeFreeCrtc(Crtc*) { #drmmodefreecrtc-crtc }

```csharp
private static extern void drmModeFreeCrtc(DrmMode.Crtc* crtc)
```

Invokes the native drmModeFreeCrtc operation.

**Parameters**

- `crtc` - Native crtc argument.

### drmModeFreeEncoder(Encoder*) { #drmmodefreeencoder-encoder }

```csharp
private static extern void drmModeFreeEncoder(DrmMode.Encoder* encoder)
```

Invokes the native drmModeFreeEncoder operation.

**Parameters**

- `encoder` - Native encoder argument.

### drmModeGetConnectorCurrent(int, uint) { #drmmodegetconnectorcurrent-int-uint }

```csharp
private static extern DrmMode.Connector* drmModeGetConnectorCurrent(int fd, uint connector)
```

Invokes the native drmModeGetConnectorCurrent operation.

**Parameters**

- `fd` - Native fd argument.
- `connector` - Native connector argument.

**Returns**

The native result.

### drmModeGetCrtc(int, uint) { #drmmodegetcrtc-int-uint }

```csharp
private static extern DrmMode.Crtc* drmModeGetCrtc(int fd, uint crtc)
```

Invokes the native drmModeGetCrtc operation.

**Parameters**

- `fd` - Native fd argument.
- `crtc` - Native crtc argument.

**Returns**

The native result.

### drmModeGetEncoder(int, uint) { #drmmodegetencoder-int-uint }

```csharp
private static extern DrmMode.Encoder* drmModeGetEncoder(int fd, uint encoder)
```

Invokes the native drmModeGetEncoder operation.

**Parameters**

- `fd` - Native fd argument.
- `encoder` - Native encoder argument.

**Returns**

The native result.

### Preferred(Connector*) { #preferred-connector }

```csharp
private static (uint Width, uint Height)? Preferred(DrmMode.Connector* connector)
```

Reads an explicitly preferred mode, not merely the first advertised mode.

**Parameters**

- `connector` - The existing native connector information.

**Returns**

The preferred dimensions, or null if preference is not proven.

### Rate(Mode) { #rate-mode }

```csharp
internal static (uint? Numerator, uint? Denominator) Rate(DrmMode.Mode mode)
```

Calculates the nominal rational refresh from the current scanout timing.

**Parameters**

- `mode` - Current DRM timing.

**Returns**

Reduced nominal refresh rational, or nulls.

### Read(string, uint) { #read-string-uint }

```csharp
public static LinuxDisplayMode? Read(string card, uint connectorId)
```

Reads the currently assigned encoder and CRTC, when the card is accessible.

**Parameters**

- `card` - A kernel DRM card name.
- `connectorId` - The DRM connector ID.

**Returns**

The current mode, or null when libdrm or the current scanout is unavailable.

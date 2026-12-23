# VideoControllerSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/VideoControllerSnapshotProvider.cs)

The internal and private members of [`VideoControllerSnapshotProvider`](../../reference/macos/VideoControllerSnapshotProvider.md).

## Methods

### Known(uint?) { #known-uint }

```csharp
private static uint? Known(uint? value)
```

Removes a zero, which means "unknown".

**Parameters**

- `value` - The value.

**Returns**

The value, or `null` if it is unknown.

### Map(RegistryEntry, DisplayInfo?, string?) { #map-registryentry-displayinfo-string }

```csharp
private static VideoControllerSnapshot Map(RegistryEntry card, DisplayInfo? display, string? host)
```

Reads one graphics card.

**Parameters**

- `card` - The card.
- `display` - The display that it drives, or `null` if that is not known.
- `host` - The name of the computer.

**Returns**

The snapshot.

### Read(MacOSReader) { #read-macosreader }

```csharp
private protected override VideoControllerSnapshot[] Read(MacOSReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

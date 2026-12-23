# VideoControllerSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/VideoControllerSnapshotProvider.cs)

The internal and private members of [`VideoControllerSnapshotProvider`](../../reference/linux/VideoControllerSnapshotProvider.md).

## Methods

### Map(LinuxReader, string) { #map-linuxreader-string }

```csharp
private static VideoControllerSnapshot Map(LinuxReader reader, string card)
```

Reads one graphics card.

**Parameters**

- `reader` - Reads the files.
- `card` - The name of the card, such as `card0`.

**Returns**

The snapshot.

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected override VideoControllerSnapshot[] Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

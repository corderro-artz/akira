# BiosSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/BiosSnapshotProvider.cs)

The internal and private members of [`BiosSnapshotProvider`](../../reference/linux/BiosSnapshotProvider.md).

## Methods

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected override BiosSnapshot Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

### Release(string?) { #release-string }

```csharp
private static (byte? Major, byte? Minor) Release(string? value)
```

Splits the release of the firmware.

**Parameters**

- `value` - The release, such as `1.25`.

**Returns**

Both numbers, or `null` for each that is not known.

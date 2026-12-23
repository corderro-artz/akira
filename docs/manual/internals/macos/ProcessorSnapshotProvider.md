# ProcessorSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/ProcessorSnapshotProvider.cs)

The internal and private members of [`ProcessorSnapshotProvider`](../../reference/macos/ProcessorSnapshotProvider.md).

## Methods

### CacheSize(MacOSReader, ulong, int) { #cachesize-macosreader-ulong-int }

```csharp
private static ulong? CacheSize(MacOSReader reader, ulong packages, int level)
```

Adds up the caches of one level in bytes. Apple silicon has two kinds of cores, each with its own caches.

**Parameters**

- `reader` - Reads the values of the kernel.
- `packages` - How many physical processors there are.
- `level` - The level, such as 2.

**Returns**

The size for one processor, or `null` if there is no such cache.

### Map(MacOSReader, string, ulong, int) { #map-macosreader-string-ulong-int }

```csharp
private static ProcessorSnapshot Map(MacOSReader reader, string name, ulong packages, int index)
```

Reads one physical processor.

**Parameters**

- `reader` - Reads the values of the kernel.
- `name` - The name of the processor.
- `packages` - How many physical processors there are.
- `index` - The number of the processor.

**Returns**

The snapshot.

### Read(MacOSReader) { #read-macosreader }

```csharp
private protected override ProcessorSnapshot[] Read(MacOSReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

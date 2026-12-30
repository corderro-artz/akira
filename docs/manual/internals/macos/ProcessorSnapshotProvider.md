# ProcessorSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/ProcessorSnapshotProvider.cs)

The internal and private members of [`ProcessorSnapshotProvider`](../../reference/macos/ProcessorSnapshotProvider.md).

## Methods

### Between((uint User, uint System, uint Idle, uint Nice), (uint User, uint System, uint Idle, uint Nice)) { #between-uint-user-uint-system-uint-idle-uint-nice-uint-user-uint-system-uint-idle-uint-nice }

```csharp
internal static ushort? Between((uint User, uint System, uint Idle, uint Nice) before, (uint User, uint System, uint Idle, uint Nice) after)
```

Subtracts each 32-bit Mach counter separately so a wrap preserves its delta.

**Parameters**

- `before` - The first reading.
- `after` - The second reading.

**Returns**

The load or `null` if the counters did not advance.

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

### Map(MacOSReader, string, bool, int, ushort?) { #map-macosreader-string-bool-int-ushort }

```csharp
private static ProcessorSnapshot Map(MacOSReader reader, string name, bool singleKnown, int index, ushort? load)
```

Reads one physical processor.

**Parameters**

- `reader` - Reads the values of the kernel.
- `name` - The name of the processor.
- `singleKnown` - Whether the kernel confirmed a single package.
- `index` - The number of the processor.
- `load` - The system-wide processor load.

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

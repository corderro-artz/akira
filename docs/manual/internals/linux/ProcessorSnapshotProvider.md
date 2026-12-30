# ProcessorSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/ProcessorSnapshotProvider.cs)

The internal and private members of [`ProcessorSnapshotProvider`](../../reference/linux/ProcessorSnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Cpus = "/sys/devices/system/cpu"` | `string` | The directory with one entry for each logical processor. |

## Methods

### Between((ulong Busy, ulong Idle, ulong Wait), (ulong Busy, ulong Idle, ulong Wait)) { #between-ulong-busy-ulong-idle-ulong-wait-ulong-busy-ulong-idle-ulong-wait }

```csharp
internal static ushort? Between((ulong Busy, ulong Idle, ulong Wait) before, (ulong Busy, ulong Idle, ulong Wait) after)
```

Calculates the busy percentage. Linux can revise I/O wait downward.

**Parameters**

- `before` - The first reading.
- `after` - The second reading.

**Returns**

The load or `null` if counters reset or did not advance.

### CacheSize(LinuxReader, string[], ulong) { #cachesize-linuxreader-string-ulong }

```csharp
private static ulong? CacheSize(LinuxReader reader, string[] processors, ulong level)
```

Adds up the caches of one level, counting a cache shared by several processors once.

**Parameters**

- `reader` - Reads the files.
- `processors` - The numbers of the logical processors.
- `level` - The level, such as 2.

**Returns**

The size in bytes, or `null` if there is no such cache.

### Map(LinuxReader, CpuPackage, int, ushort?) { #map-linuxreader-cpupackage-int-ushort }

```csharp
private static ProcessorSnapshot Map(LinuxReader reader, CpuPackage package, int index, ushort? load)
```

Reads one physical processor.

**Parameters**

- `reader` - Reads the files.
- `package` - The processor, from /proc/cpuinfo.
- `index` - The number of the processor.
- `load` - The system-wide processor load.

**Returns**

The snapshot.

### Megahertz(ulong?) { #megahertz-ulong }

```csharp
private static uint? Megahertz(ulong? kilohertz)
```

Converts a speed.

**Parameters**

- `kilohertz` - The speed in kilohertz.

**Returns**

The speed in megahertz.

### Read(LinuxReader) { #read-linuxreader }

```csharp
private protected override ProcessorSnapshot[] Read(LinuxReader reader)
```

Creates the snapshot.

**Parameters**

- `reader` - Reads the values, and collects the warnings.

**Returns**

The snapshot.

### ReadTicks(LinuxReader) { #readticks-linuxreader }

```csharp
private static (ulong Busy, ulong Idle, ulong Wait)? ReadTicks(LinuxReader reader)
```

Reads the aggregate cpu line. Guest times already count toward user and nice.

**Parameters**

- `reader` - Reads the file.

**Returns**

The time counters, or `null` without a valid aggregate.

### X86Flag(CpuPackage, string, string) { #x86flag-cpupackage-string-string }

```csharp
private static bool? X86Flag(CpuPackage package, string intel, string amd)
```

Returns whether an x86 processor has a feature.

**Parameters**

- `package` - The processor.
- `intel` - The name that Intel uses.
- `amd` - The name that AMD uses.

**Returns**

The answer, or `null` for ARM, which lists other features.

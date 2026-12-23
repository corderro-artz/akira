# ProcessorSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/ProcessorSnapshotProvider.cs)

The internal and private members of [`ProcessorSnapshotProvider`](../../reference/linux/ProcessorSnapshotProvider.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Cpus = "/sys/devices/system/cpu"` | `string` | The directory with one entry for each logical processor. |

## Methods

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

### Map(LinuxReader, CpuPackage, int) { #map-linuxreader-cpupackage-int }

```csharp
private static ProcessorSnapshot Map(LinuxReader reader, CpuPackage package, int index)
```

Reads one physical processor.

**Parameters**

- `reader` - Reads the files.
- `package` - The processor, from /proc/cpuinfo.
- `index` - The number of the processor.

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

# CpuInfo

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Sources/CpuInfo.cs)

```csharp
internal static class CpuInfo
```

The processors, from /proc/cpuinfo.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Path = "/proc/cpuinfo"` | `string` | The file with one block for each logical processor. |

## Methods

### Read(LinuxReader) { #read-linuxreader }

```csharp
public static IReadOnlyList<CpuPackage> Read(LinuxReader reader)
```

Reads all processors.

**Parameters**

- `reader` - Reads the file.

**Returns**

One item for each physical processor.

### Valid(string?) { #valid-string }

```csharp
private static string? Valid(string? value)
```

Rejects the kernel's unknown negative package sentinel.

**Parameters**

- `value` - Reported package number.

**Returns**

A normalized nonnegative ID, or null.

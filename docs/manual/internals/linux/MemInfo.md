# MemInfo

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Sources/MemInfo.cs)

```csharp
internal static class MemInfo
```

Reads /proc/meminfo.

## Methods

### Bytes(Dictionary&lt;string, string&gt;, string) { #bytes-dictionary-string-string-string }

```csharp
public static ulong? Bytes(Dictionary<string, string> values, string key)
```

Returns a size. The file has them in kilobytes, such as `16384 kB`.

**Parameters**

- `values` - The values that [`Read`](#read-linuxreader) returned.
- `key` - The name of the value, such as `MemTotal`.

**Returns**

The size in bytes, or `null` if the file does not have it.

### Read(LinuxReader) { #read-linuxreader }

```csharp
public static Dictionary<string, string> Read(LinuxReader reader)
```

Reads all values.

**Parameters**

- `reader` - Reads the file.

**Returns**

The values as text, by name.

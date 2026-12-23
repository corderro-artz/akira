# Dmi

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Sources/Dmi.cs)

```csharp
internal static class Dmi
```

Firmware (SMBIOS) values the kernel exposes. Serial numbers need root.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Path = "/sys/class/dmi/id"` | `string` | The directory with one file for each value. |

## Methods

### Value(LinuxReader, string) { #value-linuxreader-string }

```csharp
public static string? Value(LinuxReader reader, string name)
```

Reads one value.

**Parameters**

- `reader` - Reads the file.
- `name` - The name of the file, such as `product_name`.

**Returns**

The value, or `null` if there is none.

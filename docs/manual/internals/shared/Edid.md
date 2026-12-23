# Edid

Namespace `Vaporsoft.Akira.Shared` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Shared/Edid.cs)

```csharp
internal static class Edid
```

The data a monitor describes itself with.

## Methods

### Identify(byte[]?) { #identify-byte }

```csharp
public static (string? Manufacturer, string? Model) Identify(byte[]? edid)
```

Reads the manufacturer code and model name from a monitor's EDID data.

**Parameters**

- `edid` - The data, or `null` if the monitor has none.

**Returns**

The manufacturer code, such as `DEL`, and the model name.

### Manufacturer(int) { #manufacturer-int }

```csharp
public static string? Manufacturer(int code)
```

Decodes a manufacturer: three letters of five bits each, where 1 is A. Returns `null` for other codes, which virtual displays have.

**Parameters**

- `code` - The code as a number.

**Returns**

The three letters.

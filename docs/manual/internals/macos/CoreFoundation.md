# CoreFoundation

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Sources/CoreFoundation.cs)

```csharp
internal static class CoreFoundation
```

Converts the values that macOS frameworks return.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Library` | `nint` | The loaded library, to find its constants. |
| `NumberDouble = 13` | `int` | Asks for a number as `double` (kCFNumberDoubleType). |
| `NumberInt64 = 4` | `int` | Asks for a number as `long` (kCFNumberSInt64Type). |

## Methods

### Convert(nint) { #convert-nint }

```csharp
public static object? Convert(nint value)
```

Converts a value to the types listed at [`RegistryEntry.Properties`](../../reference/macos/RegistryEntry.md#properties). Returns `null` for other types.

**Parameters**

- `value` - The value, or zero.

**Returns**

The converted value, or `null`.

### Dictionary(nint) { #dictionary-nint }

```csharp
private static Dictionary<string, object?> Dictionary(nint value)
```

Converts a dictionary, without the keys that are not text.

**Parameters**

- `value` - The dictionary.

**Returns**

The converted values, by key.

### ParsePropertyList(byte[]) { #parsepropertylist-byte }

```csharp
public static IReadOnlyDictionary<string, object?>? ParsePropertyList(byte[] content)
```

Reads a property list in XML or binary format. Returns `null` if it is not valid.

**Parameters**

- `content` - The content of the file.

**Returns**

The values.

### Take(nint) { #take-nint }

```csharp
public static object? Take(nint value)
```

Converts a value and releases it, as functions with Create or Copy in their name require.

**Parameters**

- `value` - The value, or zero.

**Returns**

The converted value, or `null`.

### VolumeProperty(ReadOnlySpan&lt;byte&gt;, string) { #volumeproperty-readonlyspan-byte-string }

```csharp
public static string? VolumeProperty(ReadOnlySpan<byte> path, string key)
```

Returns a text property of the volume mounted at a path.

**Parameters**

- `path` - The mount point.
- `key` - Name of the constant that stands for the property.

**Returns**

The text, or `null` if the volume does not have it.

# Parse

Namespace `Vaporsoft.Akira.Shared` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Shared/Parse.cs)

```csharp
internal static class Parse
```

Converts text to values. Text without a valid value gives `null`.

## Methods

### Get(Dictionary&lt;string, string&gt;, string) { #get-dictionary-string-string-string }

```csharp
public static string? Get(this Dictionary<string, string> values, string key)
```

Returns a value, or `null` if it is missing or empty.

**Parameters**

- `values` - The values, by key.
- `key` - The key.

**Returns**

The value.

### KeyValues(IEnumerable&lt;string&gt;, char) { #keyvalues-ienumerable-string-char }

```csharp
public static Dictionary<string, string> KeyValues(IEnumerable<string> lines, char separator)
```

Reads lines with a key and a value. The first of a repeated key wins, and `#` starts a comment.

**Parameters**

- `lines` - The lines.
- `separator` - The character between key and value.

**Returns**

The values, by key.

### LeadingNumber(string?) { #leadingnumber-string }

```csharp
public static ulong? LeadingNumber(string? text)
```

Parses the number at the start of a value with a unit, such as `512 KB` or `512K`.

**Parameters**

- `text` - The text.

**Returns**

The number, or `null` if the text does not start with one.

### Number(string?) { #number-string }

```csharp
public static ulong? Number(string? text)
```

Converts a whole number.

**Parameters**

- `text` - The text.

**Returns**

The number, or `null` if the text is not one.

### Signed(string?) { #signed-string }

```csharp
public static long? Signed(string? text)
```

Converts a whole number that can be negative.

**Parameters**

- `text` - The text.

**Returns**

The number, or `null` if the text is not one.

### UInt(ulong?) { #uint-ulong }

```csharp
public static uint? UInt(ulong? value)
```

Converts to `uint`, using its largest value when the number does not fit.

**Parameters**

- `value` - The number.

**Returns**

The converted number, or `null` if there is none.

### Unquote(string?) { #unquote-string }

```csharp
public static string? Unquote(string? text)
```

Removes the shell quotes used by files such as /etc/os-release.

**Parameters**

- `text` - The text, or `null`.

**Returns**

The text without quotes.

### UShort(ulong?) { #ushort-ulong }

```csharp
public static ushort? UShort(ulong? value)
```

Converts to `ushort`, using its largest value when the number does not fit.

**Parameters**

- `value` - The number.

**Returns**

The converted number, or `null` if there is none.

# WmiRow

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/WmiRow.cs)

```csharp
public sealed class WmiRow
```

The properties of one WMI object, read by name as .NET values. A missing value is `null`. So is one that cannot be converted, and it adds a warning that marks the result as partial.

## Methods

### GetBoolean(string) { #getboolean-string }

```csharp
public bool? GetBoolean(string name)
```

Reads a value that is true or false.

**Parameters**

- `name` - The name of the property.

### GetByte(string) { #getbyte-string }

```csharp
public byte? GetByte(string name)
```

Reads an 8-bit number.

**Parameters**

- `name` - The name of the property.

### GetByteArray(string) { #getbytearray-string }

```csharp
public byte[]? GetByteArray(string name)
```

Reads a list of 8-bit numbers.

**Parameters**

- `name` - The name of the property.

### GetDateOnly(string) { #getdateonly-string }

```csharp
public DateOnly? GetDateOnly(string name)
```

Reads a calendar date, such as a release date. Unlike [`GetDateTime`](#getdatetime-string), it does not convert to local time, which could change the day.

**Parameters**

- `name` - The name of the property.

### GetDateTime(string) { #getdatetime-string }

```csharp
public DateTime? GetDateTime(string name)
```

Reads a date and time, and converts it to local time.

**Parameters**

- `name` - The name of the property.

### GetEnum&lt;T&gt;(string) { #getenum-t-string }

```csharp
public T? GetEnum<T>(string name) where T : struct, Enum
```

Reads a code. One that the enum does not have keeps its number.

**Type parameters**

- `T` - The enum with the meaning of each code.

**Parameters**

- `name` - The name of the property.

### GetEnumArray&lt;T&gt;(string) { #getenumarray-t-string }

```csharp
public T[]? GetEnumArray<T>(string name) where T : struct, Enum
```

Reads a list of codes. Those that the enum does not have keep their number.

**Type parameters**

- `T` - The enum with the meaning of each code.

**Parameters**

- `name` - The name of the property.

### GetInt16(string) { #getint16-string }

```csharp
public short? GetInt16(string name)
```

Reads a signed 16-bit number.

**Parameters**

- `name` - The name of the property.

### GetInt32(string) { #getint32-string }

```csharp
public int? GetInt32(string name)
```

Reads a signed 32-bit number.

**Parameters**

- `name` - The name of the property.

### GetInt64(string) { #getint64-string }

```csharp
public long? GetInt64(string name)
```

Reads a signed 64-bit number.

**Parameters**

- `name` - The name of the property.

### GetKilobytes(string) { #getkilobytes-string }

```csharp
public ulong? GetKilobytes(string name)
```

Reads a size that WMI gives in kilobytes, and returns it in bytes.

**Parameters**

- `name` - The name of the property.

### GetSingle(string) { #getsingle-string }

```csharp
public float? GetSingle(string name)
```

Reads a number with a decimal point.

**Parameters**

- `name` - The name of the property.

### GetString(string) { #getstring-string }

```csharp
public string? GetString(string name)
```

Reads a text.

**Parameters**

- `name` - The name of the property.

**Returns**

The value, or `null` if there is none.

### GetStringArray(string) { #getstringarray-string }

```csharp
public string[]? GetStringArray(string name)
```

Reads a list of texts.

**Parameters**

- `name` - The name of the property.

### GetUInt16(string) { #getuint16-string }

```csharp
public ushort? GetUInt16(string name)
```

Reads a 16-bit number.

**Parameters**

- `name` - The name of the property.

### GetUInt16Array(string) { #getuint16array-string }

```csharp
public ushort[]? GetUInt16Array(string name)
```

Reads a list of 16-bit numbers.

**Parameters**

- `name` - The name of the property.

### GetUInt32(string) { #getuint32-string }

```csharp
public uint? GetUInt32(string name)
```

Reads a 32-bit number.

**Parameters**

- `name` - The name of the property.

### GetUInt32Array(string) { #getuint32array-string }

```csharp
public uint[]? GetUInt32Array(string name)
```

Reads a list of 32-bit numbers.

**Parameters**

- `name` - The name of the property.

### GetUInt64(string) { #getuint64-string }

```csharp
public ulong? GetUInt64(string name)
```

Reads a 64-bit number.

**Parameters**

- `name` - The name of the property.

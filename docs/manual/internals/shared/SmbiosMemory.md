# SmbiosMemory

Namespace `Vaporsoft.Akira.Shared` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Shared/SmbiosMemory.cs)

```csharp
internal static class SmbiosMemory
```

Memory modules listed in the SMBIOS table of the firmware.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `EndOfTable = 127` | `byte` | The type of the last structure. |
| `MemoryDevice = 17` | `byte` | The type of the structure for a memory slot. |

## Methods

### Byte(ReadOnlySpan&lt;byte&gt;, int) { #byte-readonlyspan-byte-int }

```csharp
private static byte? Byte(ReadOnlySpan<byte> data, int offset)
```

Reads one byte. Older SMBIOS versions have shorter structures.

**Parameters**

- `data` - The structure.
- `offset` - The position of the value.

**Returns**

The value, or `null` if the structure is too short.

### DoubleWord(ReadOnlySpan&lt;byte&gt;, int) { #doubleword-readonlyspan-byte-int }

```csharp
private static uint? DoubleWord(ReadOnlySpan<byte> data, int offset)
```

Reads four bytes.

**Parameters**

- `data` - The structure.
- `offset` - The position of the value.

**Returns**

The value, or `null` if the structure is too short.

### Known(ushort?) { #known-ushort }

```csharp
private static ushort? Known(ushort? value)
```

Removes the values that mean "unknown".

**Parameters**

- `value` - The value.

**Returns**

The value, or `null` if it is unknown.

### Map(ReadOnlySpan&lt;byte&gt;, string[], int) { #map-readonlyspan-byte-string-int }

```csharp
private static PhysicalMemorySnapshot? Map(ReadOnlySpan<byte> data, string[] strings, int index)
```

Reads one memory slot. The offsets are from "Memory Device (Type 17)" in the SMBIOS specification.

**Parameters**

- `data` - The structure, without its strings.
- `strings` - The strings of the structure.
- `index` - The number of modules found before.

**Returns**

The module, or `null` if the slot is empty.

### Read(byte[]) { #read-byte }

```csharp
public static PhysicalMemorySnapshot[] Read(byte[] table)
```

Returns the modules, without empty slots.

**Parameters**

- `table` - The complete table.

**Returns**

One snapshot for each module.

### Text(ReadOnlySpan&lt;byte&gt;, string[], int) { #text-readonlyspan-byte-string-int }

```csharp
private static string? Text(ReadOnlySpan<byte> data, string[] strings, int offset)
```

Reads a string. The structure holds its number, starting with 1.

**Parameters**

- `data` - The structure.
- `strings` - The strings of the structure.
- `offset` - The position of the number.

**Returns**

The text, or `null` if there is none.

### Word(ReadOnlySpan&lt;byte&gt;, int) { #word-readonlyspan-byte-int }

```csharp
private static ushort? Word(ReadOnlySpan<byte> data, int offset)
```

Reads two bytes.

**Parameters**

- `data` - The structure.
- `offset` - The position of the value.

**Returns**

The value, or `null` if the structure is too short.

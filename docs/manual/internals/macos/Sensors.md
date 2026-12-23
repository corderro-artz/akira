# Sensors

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Sources/Sensors.cs)

```csharp
internal static class Sensors
```

Reads the system management controller (SMC), which measures temperatures and controls the fans. Apple does not document it. Its driver takes and returns one structure of 80 bytes.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `_keys` | `uint[]?` | The keys that were found before. A machine always has the same ones, and finding them takes one call for each. |
| `CallMethod = 2` | `uint` | The number of the driver function that takes the structure. |
| `Command = 42` | `int` | Offset of the command. |
| `Data = 48` | `int` | Offset of the value. |
| `DataSize = 28` | `int` | Offset of the size of the value. |
| `DataType = 32` | `int` | Offset of the type of the value. |
| `Index = 44` | `int` | Offset of the position, for `ReadKeyAtIndex`. |
| `Key = 0` | `int` | Offset of the key. |
| `ReadKeyAtIndex = 8` | `byte` | The command that returns the key at a position. |
| `ReadKeyInfo = 9` | `byte` | The command that returns the type and size of a key. |
| `ReadValue = 5` | `byte` | The command that reads the value of a key. |
| `Result = 40` | `int` | Offset of the result, which is 0 if the command worked. |
| `Size = 80` | `int` | Size of the structure. |

## Methods

### Call(uint, Span&lt;byte&gt;) { #call-uint-span-byte }

```csharp
private static bool Call(uint connection, Span<byte> message)
```

Sends a message to the driver.

**Parameters**

- `connection` - The connection to the driver.
- `message` - The message, which the answer replaces.

**Returns**

Whether it worked.

### Convert(string, ReadOnlySpan&lt;byte&gt;) { #convert-string-readonlyspan-byte }

```csharp
public static double? Convert(string type, ReadOnlySpan<byte> bytes)
```

Converts a value. Returns `null` if its type is not a number.

**Parameters**

- `type` - The type, as four letters.
- `bytes` - The value.

**Returns**

The number.

### Number(string) { #number-string }

```csharp
private static uint Number(string text)
```

Converts a key or a type to a number. It is four letters, with the first in the highest byte.

**Parameters**

- `text` - The letters.

**Returns**

The number.

### Read(char) { #read-char }

```csharp
public static IReadOnlyDictionary<string, double>? Read(char prefix)
```

Returns the numeric values whose key starts with a letter, or `null` without a controller.

**Parameters**

- `prefix` - The letter, such as `T` for temperatures.

**Returns**

The values, by key.

### ReadKey(uint, uint) { #readkey-uint-uint }

```csharp
private static double? ReadKey(uint connection, uint key)
```

Reads the value of a key.

**Parameters**

- `connection` - The connection to the driver.
- `key` - The key.

**Returns**

The value, or `null` if it is not a number or cannot be read.

### ReadKeys(uint) { #readkeys-uint }

```csharp
private static uint[]? ReadKeys(uint connection)
```

Lists all keys.

**Parameters**

- `connection` - The connection to the driver.

**Returns**

The keys, or `null` if the controller does not say how many it has.

### Text(uint) { #text-uint }

```csharp
private static string Text(uint number)
```

Converts a number to a key or a type.

**Parameters**

- `number` - The number.

**Returns**

The four letters.

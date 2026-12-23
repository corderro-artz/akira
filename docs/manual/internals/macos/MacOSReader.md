# MacOSReader

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/MacOSReader.cs)

```csharp
internal sealed class MacOSReader : FileReader
```

Reads values for one snapshot from a macOS system.

## Constructors

### MacOSReader(IMacOSSystem, CancellationToken) { #macosreader-imacossystem-cancellationtoken }

```csharp
public MacOSReader(IMacOSSystem system, CancellationToken cancellationToken)
```

**Parameters**

- `system` - The system to read.
- `cancellationToken` - Stops the snapshot before the next value is read.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `HostName` | `string?` | The name of the computer. |
| `Platform` | [`RegistryEntry`](../../reference/macos/RegistryEntry.md) | The device that stands for the machine itself. |
| `System` | [`IMacOSSystem`](../../reference/macos/IMacOSSystem.md) | The system to read. |
| `TimeZone` | `TimeZoneInfo` | The current time zone. `TimeZoneInfo.Local` does not follow changes. |

## Methods

### KernelNumber(string) { #kernelnumber-string }

```csharp
public ulong? KernelNumber(string name)
```

Reads a number of the kernel.

**Parameters**

- `name` - The name of the value, such as `hw.memsize`.

**Returns**

The number, or `null` if there is none.

### KernelNumbers(string) { #kernelnumbers-string }

```csharp
public ulong[] KernelNumbers(string name)
```

Reads a value made of 64-bit numbers, or of one 32-bit number.

**Parameters**

- `name` - The name of the value, such as `vm.swapusage`.

**Returns**

The numbers, or none if the kernel does not have the value.

### KernelText(string) { #kerneltext-string }

```csharp
public string? KernelText(string name)
```

Reads a text of the kernel.

**Parameters**

- `name` - The name of the value, such as `kern.hostname`.

**Returns**

The text, or `null` if there is none.

### ListDirectory(string) { #listdirectory-string }

```csharp
protected override IReadOnlyList<string>? ListDirectory(string path)
```

Lists a directory.

**Parameters**

- `path` - Full path of the directory.

**Returns**

The names in it, or `null` if it is missing.

### PropertyList(string) { #propertylist-string }

```csharp
public IReadOnlyDictionary<string, object?>? PropertyList(string path)
```

Reads a property list.

**Parameters**

- `path` - Full path of the file.

**Returns**

The values, or `null` if there is no such file.

### ReadFile(string) { #readfile-string }

```csharp
protected override string? ReadFile(string path)
```

Reads the text of a file.

**Parameters**

- `path` - Full path of the file.

**Returns**

The text, or `null` if the file is missing.

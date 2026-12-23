# LinuxReader

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/LinuxReader.cs)

```csharp
internal sealed class LinuxReader : FileReader
```

Reads values for one snapshot from a Linux system.

## Constructors

### LinuxReader(ILinuxSystem, CancellationToken) { #linuxreader-ilinuxsystem-cancellationtoken }

```csharp
public LinuxReader(ILinuxSystem system, CancellationToken cancellationToken)
```

**Parameters**

- `system` - The system to read.
- `cancellationToken` - Stops the snapshot before the next value is read.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `HostName` | `string?` | The name of the computer. |
| `System` | [`ILinuxSystem`](../../reference/linux/ILinuxSystem.md) | The system to read. |
| `TimeZone` | `TimeZoneInfo` | The current time zone. `TimeZoneInfo.Local` does not follow changes. |

## Methods

### Bytes(string) { #bytes-string }

```csharp
public byte[]? Bytes(string path)
```

Reads the bytes of a file.

**Parameters**

- `path` - Full path of the file.

**Returns**

The bytes, or `null` if there are none.

### LinkName(string) { #linkname-string }

```csharp
public string? LinkName(string path)
```

Returns the last segment of a link target, such as the driver a device links to.

**Parameters**

- `path` - Full path of the link.

**Returns**

The name, or `null` if there is no such link.

### ListDirectory(string) { #listdirectory-string }

```csharp
protected override IReadOnlyList<string>? ListDirectory(string path)
```

Lists a directory.

**Parameters**

- `path` - Full path of the directory.

**Returns**

The names in it, or `null` if it is missing.

### Number(string) { #number-string }

```csharp
public ulong? Number(string path)
```

Reads a file that holds one number.

**Parameters**

- `path` - Full path of the file.

**Returns**

The number, or `null` if there is none.

### ReadFile(string) { #readfile-string }

```csharp
protected override string? ReadFile(string path)
```

Reads the text of a file.

**Parameters**

- `path` - Full path of the file.

**Returns**

The text, or `null` if the file is missing.

### Udev(string) { #udev-string }

```csharp
public Dictionary<string, string> Udev(string blockDevice)
```

Reads what udev recorded about a block device, given its name in /sys/class/block.

**Parameters**

- `blockDevice` - The name, such as `sda1`.

**Returns**

The values, by key.

### UserKeyValues(string) { #userkeyvalues-string }

```csharp
public Dictionary<string, string> UserKeyValues(string path)
```

Reads `key=value` lines of a file that any user can replace.

**Parameters**

- `path` - Full path of the file.

**Returns**

The values, by key.

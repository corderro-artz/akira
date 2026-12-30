# LinuxSystem

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.Linux/LinuxSystem.cs)

```csharp
public sealed class LinuxSystem : ILinuxSystem
```

Default [`ILinuxSystem`](ILinuxSystem.md) implementation that reads the running system.

## Methods

### GetDisplayMode(string, uint) { #getdisplaymode-string-uint }

```csharp
public LinuxDisplayMode? GetDisplayMode(string card, uint connectorId)
```

Reads the active mode of a DRM connector when a primary card node is accessible.

**Parameters**

- `card` - The DRM card name, such as card0.
- `connectorId` - The kernel connector ID.

**Returns**

Current mode and source, or null when no current mode is evidenced.

### GetInterfaceAddresses() { #getinterfaceaddresses }

```csharp
public IReadOnlyList<InterfaceAddress> GetInterfaceAddresses()
```

Returns the IP addresses assigned to the network interfaces.

**Returns**

One item for each address.

### GetSpace(string) { #getspace-string }

```csharp
public FileSystemSpace? GetSpace(string mountPoint)
```

Returns the size of a mounted file system, or `null` if it cannot be read.

**Parameters**

- `mountPoint` - Path where the file system is mounted.

**Returns**

The size.

### List(string) { #list-string }

```csharp
public IReadOnlyList<string>? List(string directory)
```

Returns the names in a directory, sorted, or `null` if it does not exist.

**Parameters**

- `directory` - Full path of the directory.

**Returns**

The names of the files and directories in it, without their path.

**Exceptions**

- `UnauthorizedAccessException` - The current user may not list the directory.

### ReadBytes(string) { #readbytes-string }

```csharp
public byte[]? ReadBytes(string path)
```

Returns the bytes of a file, or `null` if it does not exist or has no value.

**Parameters**

- `path` - Full path of the file.

**Returns**

The bytes.

**Exceptions**

- `UnauthorizedAccessException` - The current user may not read the file.

### ReadLink(string) { #readlink-string }

```csharp
public string? ReadLink(string path)
```

Returns the target of a symbolic link, or `null` if it is not a readable link.

**Parameters**

- `path` - Full path of the link.

**Returns**

The target as stored in the link, which can be relative.

### ReadText(string) { #readtext-string }

```csharp
public string? ReadText(string path)
```

Returns the text of a file, or `null` if it does not exist or has no value.

**Parameters**

- `path` - Full path of the file.

**Returns**

The text.

**Exceptions**

- `UnauthorizedAccessException` - The current user may not read the file.

### ReadUserText(string) { #readusertext-string }

```csharp
public string? ReadUserText(string path)
```

Returns the text of a file that any user can replace, or `null` if it does not exist, is empty or larger than 1 MB, or is not a normal file.

**Parameters**

- `path` - Full path of the file.

**Returns**

The text.

**Exceptions**

- `UnauthorizedAccessException` - The current user may not read the file.

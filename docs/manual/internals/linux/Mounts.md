# Mounts

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Sources/Mounts.cs)

```csharp
internal static class Mounts
```

Mounted file systems that hold files on a disk or a server.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `RemoteTypes` | `HashSet<string>` | The file systems that are on a server. |
| `Source = "/proc/self/mounts"` | `string` | The file with the mounts that this process sees. |

## Methods

### All(LinuxReader) { #all-linuxreader }

```csharp
public static IReadOnlyList<Mount> All(LinuxReader reader)
```

Lists all observed local and remote filesystem mounts including aliases.

**Parameters**

- `reader` - Reads the file.

**Returns**

Mounts before collapsing repeated devices.

### GetDriveType(LinuxReader, bool, string) { #getdrivetype-linuxreader-bool-string }

```csharp
public static DriveType GetDriveType(LinuxReader reader, bool remote, string kernelName)
```

Finds the type of a drive.

**Parameters**

- `reader` - Reads the files of the device.
- `remote` - Whether the drive is on a server.
- `kernelName` - The name that [`KernelName`](#kernelname-linuxreader-string) returned.

**Returns**

The type.

### KernelName(LinuxReader, string) { #kernelname-linuxreader-string }

```csharp
public static string KernelName(LinuxReader reader, string device)
```

Returns the kernel name of a device, following links such as /dev/mapper/root to dm-0.

**Parameters**

- `reader` - Reads the link.
- `device` - The path of the device.

**Returns**

The name, such as `sda1`.

### Octal() { #octal }

```csharp
private static Regex Octal()
```

### Read(LinuxReader) { #read-linuxreader }

```csharp
public static IReadOnlyList<Mount> Read(LinuxReader reader)
```

Lists each device once, at its shortest mount point, because containers and bind mounts repeat devices. Leaves out kernel file systems and the disk images of snap packages.

**Parameters**

- `reader` - Reads the file.

**Returns**

The mounts, sorted by path.

### Space(LinuxReader, Mount) { #space-linuxreader-mount }

```csharp
public static FileSystemSpace? Space(LinuxReader reader, Mount mount)
```

Returns the size of a local mount. An unreachable server would block the call forever.

**Parameters**

- `reader` - Reads the size.
- `mount` - The mount.

**Returns**

The size, or `null` if it is not known.

### Unescape(string) { #unescape-string }

```csharp
private static string Unescape(string text)
```

Restores spaces and similar characters, which are written as three octal digits, such as `\040`.

**Parameters**

- `text` - The text from the file.

**Returns**

The original text.

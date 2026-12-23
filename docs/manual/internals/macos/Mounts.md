# Mounts

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Sources/Mounts.cs)

```csharp
internal static class Mounts
```

Mounted file systems that hold files on a disk or a server.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Source = "getfsstat"` | `string` | The function that lists the mounts. |

## Methods

### Access(MountedFileSystem) { #access-mountedfilesystem }

```csharp
public static StorageAccess Access(MountedFileSystem mount)
```

Returns whether a file system can be written.

**Parameters**

- `mount` - The mount.

**Returns**

The access.

### GetDriveType(MountedFileSystem, IReadOnlyList&lt;RegistryEntry&gt;) { #getdrivetype-mountedfilesystem-ireadonlylist-registryentry }

```csharp
public static DriveType GetDriveType(MountedFileSystem mount, IReadOnlyList<RegistryEntry> media)
```

Finds the type of a drive.

**Parameters**

- `mount` - The mount.
- `media` - The media that [`Disks.Media`](Disks.md#media-macosreader) returned.

**Returns**

The type.

### Read(MacOSReader) { #read-macosreader }

```csharp
public static IEnumerable<MountedFileSystem> Read(MacOSReader reader)
```

Lists them by mount point, without those of the kernel, such as /dev.

**Parameters**

- `reader` - Reads the mounts.

**Returns**

The mounts.

### WithoutUser(string) { #withoutuser-string }

```csharp
public static string WithoutUser(string address)
```

Removes the user name, and password if there is one, from the address of a share.

**Parameters**

- `address` - The address.

**Returns**

The address without them.

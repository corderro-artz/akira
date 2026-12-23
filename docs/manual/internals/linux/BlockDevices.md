# BlockDevices

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Sources/BlockDevices.cs)

```csharp
internal static class BlockDevices
```

Disks and partitions, from /sys/block.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Path = "/sys/block"` | `string` | The directory with one entry for each block device. |
| `SectorSize = 512` | `ulong` | The kernel counts sizes in 512-byte sectors, whatever the disk uses. |

## Methods

### Disks(LinuxReader) { #disks-linuxreader }

```csharp
public static IReadOnlyList<string> Disks(LinuxReader reader)
```

Lists physical and virtual machine disks, without loop devices, RAM disks and optical drives.

**Parameters**

- `reader` - Reads the directory.

**Returns**

The names, such as `sda`.

### Links(LinuxReader, string) { #links-linuxreader-string }

```csharp
public static Dictionary<string, string> Links(LinuxReader reader, string kind)
```

Maps device names such as `sda1` to the names of links to them, such as their UUIDs.

**Parameters**

- `reader` - Reads the links.
- `kind` - What the links are named after, such as `by-uuid`.

**Returns**

The names of the links, by device.

### Partitions(LinuxReader, string) { #partitions-linuxreader-string }

```csharp
public static IReadOnlyList<string> Partitions(LinuxReader reader, string disk)
```

Lists the partitions of a disk in their order on it.

**Parameters**

- `reader` - Reads the directory.
- `disk` - The name of the disk.

**Returns**

The names, such as `sda1`.

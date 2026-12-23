# Disks

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Sources/Disks.cs)

```csharp
internal static class Disks
```

Disks, partitions and volumes, which macOS all presents as media.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Source = "IOMedia"` | `string` | The registry class of all media. |

## Methods

### Container(RegistryEntry) { #container-registryentry }

```csharp
private static RegistryEntry? Container(RegistryEntry media)
```

Returns the nearest media above this one.

**Parameters**

- `media` - The disk or partition.

**Returns**

The media that contains it, or `null` for a whole disk.

### Drives(IReadOnlyList&lt;RegistryEntry&gt;) { #drives-ireadonlylist-registryentry }

```csharp
public static IEnumerable<RegistryEntry> Drives(IReadOnlyList<RegistryEntry> media)
```

Returns the whole disks. An APFS container is presented as a disk too, but it is inside a partition of another one.

**Parameters**

- `media` - The media that [`Media`](#media-macosreader) returned.

**Returns**

The disks.

### Media(MacOSReader) { #media-macosreader }

```csharp
public static IReadOnlyList<RegistryEntry> Media(MacOSReader reader)
```

Lists all media by device name.

**Parameters**

- `reader` - Reads the registry.

**Returns**

The media, such as disk0, disk0s1 and disk1.

### Number(RegistryEntry) { #number-registryentry }

```csharp
public static uint? Number(RegistryEntry media)
```

Returns the number of the disk in a name such as `disk1s2`.

**Parameters**

- `media` - The disk or partition.

**Returns**

The number.

### Partitions(IReadOnlyList&lt;RegistryEntry&gt;, RegistryEntry) { #partitions-ireadonlylist-registryentry-registryentry }

```csharp
public static IEnumerable<RegistryEntry> Partitions(IReadOnlyList<RegistryEntry> media, RegistryEntry disk)
```

Returns the partitions of a disk.

**Parameters**

- `media` - The media that [`Media`](#media-macosreader) returned.
- `disk` - The disk.

**Returns**

The partitions.

### Path(RegistryEntry) { #path-registryentry }

```csharp
public static string Path(RegistryEntry media)
```

Returns the path of the device.

**Parameters**

- `media` - The disk or partition.

**Returns**

The path, such as `/dev/disk0`.

# PciIds

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Sources/PciIds.cs)

```csharp
internal static class PciIds
```

Looks up vendor and device names in the PCI ID database that most distributions install.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Paths` | `string[]` | Where distributions install the database. |

### Known { #known }

```csharp
private static readonly ConditionalWeakTable<ILinuxSystem, ConcurrentDictionary<(string, string), (string?, string?)>> Known
```

The names that were found before. The database is larger than 1 MB, so a poll should not read it each time.

## Methods

### Find(LinuxReader, string) { #find-linuxreader-string }

```csharp
public static (string? Vendor, string? Device) Find(LinuxReader reader, string devicePath)
```

Returns the names for the PCI device at a /sys path, or `null` for unknown ones.

**Parameters**

- `reader` - Reads the device and the database.
- `devicePath` - Full path of the device, such as `/sys/class/net/eth0/device`.

**Returns**

The names.

### Find(LinuxReader, string, string) { #find-linuxreader-string-string }

```csharp
private static (string? Vendor, string? Device) Find(LinuxReader reader, string vendorId, string deviceId)
```

Searches the database. A line without a tab is a vendor, and the lines with one tab below it are its devices.

**Parameters**

- `reader` - Reads the database.
- `vendorId` - The ID of the vendor, such as `0x10de`.
- `deviceId` - The ID of the device.

**Returns**

The names.

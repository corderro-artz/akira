# Network

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Sources/Network.cs)

```csharp
internal static class Network
```

Network interfaces, from /sys/class/net.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `Path = "/sys/class/net"` | `string` | The directory with one entry for each interface. |

## Methods

### Index(LinuxReader, string) { #index-linuxreader-string }

```csharp
public static uint? Index(LinuxReader reader, string name)
```

Reads the number that the kernel gave an interface.

**Parameters**

- `reader` - Reads the file.
- `name` - The name of the interface.

**Returns**

The number.

### Interfaces(LinuxReader) { #interfaces-linuxreader }

```csharp
public static IEnumerable<string> Interfaces(LinuxReader reader)
```

Lists the network interfaces except loopback, which Windows does not report either.

**Parameters**

- `reader` - Reads the directory.

**Returns**

The names, such as `eth0`.

### MacAddress(LinuxReader, string) { #macaddress-linuxreader-string }

```csharp
public static string? MacAddress(LinuxReader reader, string name)
```

Reads the hardware address of an interface.

**Parameters**

- `reader` - Reads the file.
- `name` - The name of the interface.

**Returns**

The address, or `null` if the interface has none.

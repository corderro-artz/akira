# NetworkInterfaceInfo

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/NetworkInterfaceInfo.cs)

```csharp
public sealed record NetworkInterfaceInfo
```

A network interface.

## Constructors

### NetworkInterfaceInfo(string) { #networkinterfaceinfo-string }

```csharp
public NetworkInterfaceInfo(string Name)
```

**Parameters**

- `Name` - Interface name, such as `en0`.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `DisplayName` | `string?` | Name shown in the system settings, such as `Wi-Fi`, or `null` if it is not there. |
| `Gateways` | `IReadOnlyList<IPAddress>` | The routers used to reach other networks. |
| `Index` | `uint?` | Interface index. |
| `Loopback` | `bool` | Whether this is the loopback interface. |
| `MacAddress` | `string?` | Hardware address, or `null` if it has none. |
| `Mtu` | `uint?` | Largest packet in bytes. |
| `Name` | `string` | Interface name, such as `en0`. |
| `Speed` | `ulong?` | Link speed in bits per second, or `null` if it is not known. |
| `Type` | `string?` | Type in the system settings, such as `Ethernet` or `IEEE80211`. |
| `Up` | `bool` | Whether the interface is connected. |

### Addresses { #addresses }

```csharp
public IReadOnlyList<(IPAddress Address, int PrefixLength)> Addresses { get; init; }
```

The IP addresses, each with the length of its network prefix in bits.

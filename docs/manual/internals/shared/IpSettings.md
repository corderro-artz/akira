# IpSettings

Namespace `Vaporsoft.Akira.Shared` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Shared/IpSettings.cs)

```csharp
internal static class IpSettings
```

Formats network settings as Windows reports them.

## Methods

### Format(IPAddress) { #format-ipaddress }

```csharp
public static string Format(IPAddress address)
```

Formats an address without the scope, such as %eth0, that .NET adds to link-local ones.

**Parameters**

- `address` - The address.

**Returns**

The text.

### Resolver(string[], string) { #resolver-string-string }

```csharp
public static string[]? Resolver(string[] resolver, string key)
```

Returns the values of a setting in resolv.conf, or `null` if it has none.

**Parameters**

- `resolver` - The lines of resolv.conf.
- `key` - The name of the setting, such as `nameserver`.

**Returns**

The values, in the order of the file.

### Subnet(IPAddress, int) { #subnet-ipaddress-int }

```csharp
public static string Subnet(IPAddress address, int prefixLength)
```

Returns what Windows reports: a mask for IPv4, and the prefix length for IPv6.

**Parameters**

- `address` - An address in the network.
- `prefixLength` - The length of the network prefix, in bits.

**Returns**

The mask or the length.

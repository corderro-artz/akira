# InterfaceAddress

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.Linux/InterfaceAddress.cs)

```csharp
public sealed record InterfaceAddress
```

An IP address assigned to a network interface.

## Constructors

### InterfaceAddress(string, IPAddress, int) { #interfaceaddress-string-ipaddress-int }

```csharp
public InterfaceAddress(string Interface, IPAddress Address, int PrefixLength)
```

**Parameters**

- `Interface` - Interface name, such as `eth0`.
- `Address` - The address.
- `PrefixLength` - Length of the network prefix in bits.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Address` | `IPAddress` | The address. |
| `Interface` | `string` | Interface name, such as `eth0`. |
| `PrefixLength` | `int` | Length of the network prefix in bits. |

---
hide:
  - toc
---

# NetworkAdapterConfigurationSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/NetworkAdapterConfigurationSnapshot.cs)

```csharp
public sealed class NetworkAdapterConfigurationSnapshot
```

Snapshot of a network adapter configuration. Maps to Win32_NetworkAdapterConfiguration.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ArpAlwaysSourceRoute` | `bool?` | Whether ARP always uses Ethernet encapsulation. |
| `ArpUseEtherSnap` | `bool?` | Whether ARP uses Ethernet (false) or 802.3 SNAP (true) encapsulation. |
| `Caption` | `string?` | Short description of the network adapter configuration. |
| `DatabasePath` | `string?` | Valid Windows character set code page on the system. |
| `DeadGWDetectEnabled` | `bool?` | Whether dead gateway detection is active. |
| `DefaultIPGateway` | `string[]?` | Array of IP addresses of default gateways. |
| `DefaultTos` | `byte?` | Default Type Of Service value in IP headers. |
| `DefaultTtl` | `byte?` | Default Time To Live value in IP headers. |
| `Description` | `string?` | Description of the network adapter configuration. |
| `DhcpEnabled` | `bool?` | Whether DHCP is enabled for this adapter. |
| `DhcpLeaseExpires` | `DateTime?` | Date/time the current DHCP lease expires. |
| `DhcpLeaseObtained` | `DateTime?` | Date/time the current DHCP lease was obtained. |
| `DhcpServer` | `string?` | IP address of the DHCP server. |
| `DnsDomain` | `string?` | Organization name followed by a period and DNS domain. |
| `DnsDomainSuffixSearchOrder` | `string[]?` | Array of DNS domain suffixes to search. |
| `DnsEnabledForWinsResolution` | `bool?` | Whether DNS is enabled for name resolution on this adapter. |
| `DnsHostName` | `string?` | Host name portion of the DNS name. |
| `DnsServerSearchOrder` | `string[]?` | Array of DNS server IP addresses. |
| `DomainDnsRegistrationEnabled` | `bool?` | Whether domain DNS registration is enabled. |
| `ForwardBufferMemory` | `uint?` | Forward buffer memory allocated for storing packets. |
| `FullDnsRegistrationEnabled` | `bool?` | Whether full DNS registration is enabled. |
| `GatewayCostMetric` | `ushort[]?` | Array of gateway cost metrics. |
| `IgmpLevel` | [`IgmpLevel?`](IgmpLevel.md) | How far the connection supports multicast. |
| `Index` | `uint?` | Index of the network adapter configuration. |
| `InterfaceIndex` | `uint?` | Index value that uniquely identifies a local network interface. |
| `IPAddress` | `string[]?` | Array of IP addresses assigned to the adapter. |
| `IPConnectionMetric` | `uint?` | Cost of using this IP-bound adapter. |
| `IPEnabled` | `bool?` | Whether IP is enabled on this adapter. |
| `IPFilterSecurityEnabled` | `bool?` | Whether IP port security is enabled globally. |
| `IPPortSecurityEnabled` | `bool?` | Whether IP port security is enabled for this adapter. |
| `IPSecPermitIPProtocols` | `string[]?` | IP protocols permitted to run over IP. |
| `IPSecPermitTcpPorts` | `string[]?` | TCP ports granted access permission. |
| `IPSecPermitUdpPorts` | `string[]?` | UDP ports granted access permission. |
| `IPSubnet` | `string[]?` | Array of IP subnet masks. |
| `IPUseZeroBroadcast` | `bool?` | Whether LMHOSTS lookup is used. |
| `IpxAddress` | `string?` | IP X address for this adapter. |
| `IpxEnabled` | `bool?` | Whether IPX is enabled for this adapter. |
| `IpxFrameType` | `uint[]?` | IPX frame types. |
| `IpxMediaType` | `uint?` | Type of Ethernet frame that IPX uses. |
| `IpxNetworkNumber` | `string[]?` | IPX network numbers. |
| `IpxVirtualNetNumber` | `string?` | IPX virtual network number. |
| `KeepAliveInterval` | `uint?` | Interval in seconds between keep-alive transmissions. |
| `KeepAliveTime` | `uint?` | Time in milliseconds the first keep-alive packet is sent. |
| `MacAddress` | `string?` | MAC address in colon-delimited format. |
| `Mtu` | `uint?` | Maximum transmission unit (bytes). |
| `NumForwardPackets` | `uint?` | Maximum number of datagrams that can be reassembled. |
| `PmtuBHDetectEnabled` | `bool?` | Whether PMTU discovery is enabled for black-hole routers. |
| `PmtuDiscoveryEnabled` | `bool?` | Whether path MTU discovery is enabled. |
| `ServiceName` | `string?` | Service name of the network adapter. |
| `SettingId` | `string?` | Identifier for the configuration settings. |
| `TcpipNetbiosOptions` | [`NetbiosOption?`](NetbiosOption.md) | Whether NetBIOS over TCP/IP is used. |
| `TcpMaxConnectRetransmissions` | `uint?` | Maximum number of connections TCP can have open simultaneously. |
| `TcpMaxDataRetransmissions` | `uint?` | Max retransmissions for data segments. |
| `TcpNumConnections` | `uint?` | Number of duplicate ACKs before fast retransmit. |
| `TcpUseRfc1122UrgentPointer` | `bool?` | Whether TCP timestamps (RFC 1323) are enabled. |
| `TcpWindowSize` | `ushort?` | TCP window size in bytes. |
| `WinsEnableLMHostsLookup` | `bool?` | Whether WINS lookup files are enabled. |
| `WinsHostLookupFile` | `string?` | Path to LMHOSTS file. |
| `WinsPrimaryServer` | `string?` | IP address of the primary WINS server. |
| `WinsScopeId` | `string?` | WINS scope ID for this adapter. |
| `WinsSecondaryServer` | `string?` | IP address of the secondary WINS server. |

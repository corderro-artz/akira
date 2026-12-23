---
hide:
  - toc
---

# NetworkAdapterSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/NetworkAdapterSnapshot.cs)

```csharp
public sealed class NetworkAdapterSnapshot
```

Snapshot of a network adapter. Maps to Win32_NetworkAdapter.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AdapterType` | `string?` | Network medium in use (e.g. "Ethernet 802.3"). |
| `AdapterTypeId` | [`NetworkAdapterType?`](NetworkAdapterType.md) | Network technology of the adapter. |
| `AutoSense` | `bool?` | Whether the adapter can auto-sense media speed. |
| `Availability` | [`Availability?`](Availability.md) | Whether the device is working and how much power it uses. |
| `Caption` | `string?` | Short description of the network adapter. |
| `ConfigManagerErrorCode` | [`DeviceProblem?`](DeviceProblem.md) | Why the device does not work, or [`DeviceProblem.None`](DeviceProblem.md#values). |
| `ConfigManagerUserConfig` | `bool?` | Whether the device uses a user-defined configuration. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `Description` | `string?` | Description of the network adapter. |
| `DeviceId` | `string?` | Unique identifier of the network adapter. |
| `ErrorCleared` | `bool?` | Whether the error reported in LastErrorCode has been cleared. |
| `ErrorDescription` | `string?` | Free-form string about the last error. |
| `Guid` | `string?` | Globally unique identifier for the connection. |
| `Index` | `uint?` | Index value that uniquely identifies the local network interface. |
| `InstallDate` | `DateTime?` | Date and time the object was installed. |
| `Installed` | `bool?` | Whether the adapter is installed. |
| `InterfaceIndex` | `uint?` | Index value of this interface used for routing. |
| `LastErrorCode` | `uint?` | Last error code reported by the logical device. |
| `MacAddress` | `string?` | Media access control address for the network adapter. |
| `Manufacturer` | `string?` | Manufacturer of the network adapter. |
| `MaxNumberControlled` | `uint?` | Maximum number of directly addressable ports on this adapter. |
| `MaxSpeed` | `ulong?` | Maximum speed of the network adapter in bits per second. |
| `Name` | `string?` | Label by which the object is known. |
| `NetConnectionId` | `string?` | Name of the network connection as it appears in Control Panel. |
| `NetConnectionStatus` | [`NetConnectionStatus?`](NetConnectionStatus.md) | State of the network connection. |
| `NetEnabled` | `bool?` | Whether the adapter is enabled or not. |
| `NetworkAddresses` | `string[]?` | Array of network addresses for an adapter. |
| `PermanentAddress` | `string?` | Permanent MAC address burned into the adapter. |
| `PhysicalAdapter` | `bool?` | Whether the adapter is a physical or logical adapter. |
| `PnpDeviceId` | `string?` | Windows Plug and Play device identifier. |
| `PowerManagementCapabilities` | [`PowerManagementCapability[]?`](PowerManagementCapability.md) | What the device can do to save power. |
| `PowerManagementSupported` | `bool?` | Whether the device can be power-managed. |
| `ProductName` | `string?` | Product name of the network adapter. |
| `ServiceName` | `string?` | Service name of the network adapter. |
| `Speed` | `ulong?` | Estimated current bandwidth in bits per second. |
| `Status` | `string?` | Current status of the object. |
| `StatusInfo` | [`StatusInfo?`](StatusInfo.md) | Whether the logical device is enabled. |
| `SystemCreationClassName` | `string?` | CreationClassName of the scoping computer system. |
| `SystemName` | `string?` | Name of the scoping system. |
| `TimeOfLastReset` | `DateTime?` | Date and time of the last network adapter reset. |

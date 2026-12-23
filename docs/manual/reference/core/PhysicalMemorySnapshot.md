---
hide:
  - toc
---

# PhysicalMemorySnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/PhysicalMemorySnapshot.cs)

```csharp
public sealed class PhysicalMemorySnapshot
```

Snapshot of a physical memory module. Maps to Win32_PhysicalMemory.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Attributes` | `uint?` | SMBIOS Type 17 attributes representing the RANK. |
| `BankLabel` | `string?` | Physically labeled bank where the memory is located. |
| `Capacity` | `ulong?` | Total capacity of the physical memory in bytes. |
| `Caption` | `string?` | Short description of the memory module. |
| `ConfiguredClockSpeed` | `uint?` | Speed at which the memory module runs, in megatransfers per second (MT/s). |
| `ConfiguredVoltage` | `uint?` | Configured voltage in millivolts, or 0 if unknown. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `DataWidth` | `ushort?` | Data width of the physical memory in bits. |
| `Description` | `string?` | Description of the memory module. |
| `DeviceLocator` | `string?` | Label of the socket or circuit board that holds the memory. |
| `FormFactor` | [`MemoryFormFactor?`](MemoryFormFactor.md) | Shape of the memory module. |
| `HotSwappable` | `bool?` | Whether the component can be hot-swapped. |
| `InstallDate` | `DateTime?` | Date and time the object was installed. |
| `InterleaveDataDepth` | `ushort?` | Maximum consecutive rows accessed in a single interleaved transfer. |
| `InterleavePosition` | `uint?` | Position of the physical memory in an interleave. |
| `Manufacturer` | `string?` | Name of the organization that produced the memory. |
| `MaxVoltage` | `uint?` | Maximum operating voltage in millivolts, or 0 if unknown. |
| `MemoryType` | [`MemoryType?`](MemoryType.md) | Kind of the memory, as WMI defines it. For DDR3 and newer, use `SmbiosMemoryType`. |
| `MinVoltage` | `uint?` | Minimum operating voltage in millivolts, or 0 if unknown. |
| `Model` | `string?` | Name of the physical element model. |
| `Name` | `string?` | Label by which the object is known. |
| `OtherIdentifyingInfo` | `string?` | Additional identifying information (e.g. bar code data). |
| `PartNumber` | `string?` | Part number assigned by the manufacturer. |
| `PositionInRow` | `uint?` | Position of the physical memory in a row. |
| `PoweredOn` | `bool?` | Whether the physical element is powered on. |
| `Removable` | `bool?` | Whether the component is removable. |
| `Replaceable` | `bool?` | Whether the component can be replaced with a different one. |
| `SerialNumber` | `string?` | Manufacturer-allocated serial number. |
| `Sku` | `string?` | Stock keeping unit number. |
| `SmbiosMemoryType` | [`SmbiosMemoryType?`](SmbiosMemoryType.md) | Kind of the memory, such as [`SmbiosMemoryType.Ddr5`](SmbiosMemoryType.md#values). |
| `Speed` | `uint?` | Speed of the memory module in megatransfers per second (MT/s), such as 3200 for DDR4-3200. |
| `Status` | `string?` | Current status of the object. |
| `Tag` | `string?` | Unique identifier for the physical memory device. |
| `TotalWidth` | `ushort?` | Total width of the physical memory in bits (including ECC). |
| `TypeDetail` | `ushort?` | Type detail bit flags (1 = Reserved, 128 = Synchronous, etc.). |
| `Version` | `string?` | Version of the physical element. |

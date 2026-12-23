---
hide:
  - toc
---

# ComputerSystemSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/ComputerSystemSnapshot.cs)

```csharp
public sealed class ComputerSystemSnapshot
```

Snapshot of the computer system. Maps to Win32_ComputerSystem.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AdminPasswordStatus` | [`HardwareSecurityStatus?`](HardwareSecurityStatus.md) | Whether the firmware has an administrator password. |
| `AutomaticManagedPagefile` | `bool?` | Whether the pagefile is automatically managed. |
| `AutomaticResetBootOption` | `bool?` | Whether the automatic reset boot option is enabled. |
| `AutomaticResetCapability` | `bool?` | Whether the automatic reset is enabled. |
| `BootOptionOnLimit` | `ushort?` | System action to take when the boot count limit is reached. |
| `BootOptionOnWatchDog` | `ushort?` | System action to take when the watchdog timer reaches the limit. |
| `BootRomSupported` | `bool?` | Whether a boot ROM is supported. |
| `BootStatus` | `ushort[]?` | Array of boot status values from the last system boot. |
| `BootupState` | `string?` | Status of the system at the last boot (e.g. "Normal boot"). |
| `Caption` | `string?` | Short description of the computer system. |
| `ChassisBootupState` | [`ChassisState?`](ChassisState.md) | State of the case when the computer last started. |
| `ChassisSkuNumber` | `string?` | Stock-keeping unit number of the chassis. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `CurrentTimeZone` | `short?` | Amount of time the unitary computer system is offset from UTC. |
| `DaylightInEffect` | `bool?` | Whether daylight saving time is currently in effect. |
| `Description` | `string?` | Description of the computer system. |
| `DnsHostName` | `string?` | DNS host name of the local computer. |
| `Domain` | `string?` | Name of the domain to which the computer belongs. |
| `DomainRole` | [`DomainRole?`](DomainRole.md) | Role of the computer in a Windows domain. |
| `EnableDaylightSavingsTime` | `bool?` | Whether daylight savings mode is enabled. |
| `FrontPanelResetStatus` | [`HardwareSecurityStatus?`](HardwareSecurityStatus.md) | Whether the reset button on the front works. |
| `HypervisorPresent` | `bool?` | Whether a hypervisor is present. |
| `InfraredSupported` | `bool?` | Whether an infrared (IR) port is available on the system. |
| `InitialLoadInfo` | `string[]?` | Data needed to find an initial load device or boot service. |
| `InstallDate` | `DateTime?` | Date and time the computer system was installed. |
| `KeyboardPasswordStatus` | [`HardwareSecurityStatus?`](HardwareSecurityStatus.md) | Whether the firmware has a keyboard password. |
| `LastLoadInfo` | `string?` | Data for the last attempted load of the operating system. |
| `Manufacturer` | `string?` | Manufacturer of the computer system. |
| `Model` | `string?` | Product name of the computer system. |
| `Name` | `string?` | Name of the computer system. |
| `NameFormat` | `string?` | Identifies how the computer system name is generated. |
| `NetworkServerModeEnabled` | `bool?` | Whether network server mode is enabled. |
| `NumberOfLogicalProcessors` | `uint?` | Number of logical processors available on the computer. |
| `NumberOfProcessors` | `uint?` | Number of physical processors currently installed. |
| `OemLogoBitmap` | `byte[]?` | OEM logo bitmap data. |
| `OemStringArray` | `string[]?` | Array of free-form OEM-defined strings. |
| `PartOfDomain` | `bool?` | Whether the computer is part of a domain (true) or workgroup (false). |
| `PauseAfterReset` | `long?` | Time delay in milliseconds before a reboot is initiated after a system power cycle. |
| `PCSystemType` | [`PCSystemType?`](PCSystemType.md) | What kind of computer it is. |
| `PCSystemTypeEx` | [`PCSystemType?`](PCSystemType.md) | What kind of computer it is, including tablets. |
| `PowerManagementCapabilities` | [`PowerManagementCapability[]?`](PowerManagementCapability.md) | What the device can do to save power. |
| `PowerManagementSupported` | `bool?` | Whether the device supports power management. |
| `PowerOnPasswordStatus` | [`HardwareSecurityStatus?`](HardwareSecurityStatus.md) | Whether the firmware asks for a password when the computer starts. |
| `PowerState` | [`ComputerPowerState?`](ComputerPowerState.md) | Current power state of the computer. |
| `PowerSupplyState` | [`ChassisState?`](ChassisState.md) | State of the power supply when the computer last started. |
| `PrimaryOwnerContact` | `string?` | Contact information for the primary system owner. |
| `PrimaryOwnerName` | `string?` | Name of the primary system owner. |
| `ResetCapability` | [`ResetCapability?`](ResetCapability.md) | Whether the reset button works. |
| `ResetCount` | `short?` | Number of automatic resets since the last intentional reset. |
| `ResetLimit` | `short?` | Number of consecutive times a system reset is attempted. |
| `Roles` | `string[]?` | Array of the system roles (e.g. "LM_Workstation", "LM_Server"). |
| `Status` | `string?` | Current status of the computer system. |
| `SupportContactDescription` | `string[]?` | Array of the support contact descriptions. |
| `SystemFamily` | `string?` | Family the computer belongs to, set by the manufacturer. |
| `SystemSkuNumber` | `string?` | Stock-keeping unit number of the computer, which identifies its configuration for sale. |
| `SystemStartupDelay` | `ushort?` | Time to delay before starting the operating system, in seconds. |
| `SystemStartupOptions` | `string[]?` | Options for starting up the computer system. |
| `SystemStartupSetting` | `byte?` | Index of the default start profile. |
| `SystemType` | `string?` | System architecture type (e.g. "x64-based PC"). |
| `ThermalState` | [`ChassisState?`](ChassisState.md) | State of the temperature when the computer last started. |
| `TotalPhysicalMemory` | `ulong?` | Total amount of physical memory available to the OS in bytes. |
| `UserName` | `string?` | Name of the currently logged-on user (DOMAIN\username). |
| `WakeUpType` | [`WakeUpType?`](WakeUpType.md) | What switched the computer on. |
| `Workgroup` | `string?` | Name of the workgroup (if the computer is not part of a domain). |

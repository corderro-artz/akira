---
hide:
  - toc
---

# ProcessorSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/ProcessorSnapshot.cs)

```csharp
public sealed class ProcessorSnapshot
```

Snapshot of a processor. Maps to Win32_Processor.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AddressWidth` | `ushort?` | On a 32-bit OS the value is 32; on a 64-bit OS it is 64. |
| `Architecture` | [`ProcessorArchitecture?`](ProcessorArchitecture.md) | Instruction set of the processor. |
| `AssetTag` | `string?` | Asset tag from SMBIOS. |
| `Availability` | [`Availability?`](Availability.md) | Whether the device is working and how much power it uses. |
| `Caption` | `string?` | Short description of the processor. |
| `Characteristics` | `uint?` | SMBIOS Type 4 processor characteristics. |
| `ConfigManagerErrorCode` | [`DeviceProblem?`](DeviceProblem.md) | Why the device does not work, or [`DeviceProblem.None`](DeviceProblem.md#values). |
| `ConfigManagerUserConfig` | `bool?` | Whether the device is using a user-defined configuration. |
| `CpuStatus` | [`CpuStatus?`](CpuStatus.md) | Whether the processor is in use. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `CurrentClockSpeed` | `uint?` | Current speed of the processor in MHz. |
| `CurrentVoltage` | `ushort?` | Voltage of the processor in tenths of a volt. |
| `DataWidth` | `ushort?` | Data width of the processor in bits. |
| `Description` | `string?` | Description of the processor. |
| `DeviceId` | `string?` | Unique identifier of the processor on the system. |
| `ErrorCleared` | `bool?` | Whether the error reported in LastErrorCode has been cleared. |
| `ErrorDescription` | `string?` | Free-form string providing more information about the last error. |
| `ExtClock` | `uint?` | External clock frequency in MHz. |
| `Family` | `ushort?` | Processor family type. |
| `InstallDate` | `DateTime?` | Date and time the object was installed. |
| `L2CacheSize` | `ulong?` | Size of the Level 2 processor cache, in bytes. |
| `L2CacheSpeed` | `uint?` | Clock speed of the Level 2 processor cache in MHz. |
| `L3CacheSize` | `ulong?` | Size of the Level 3 processor cache, in bytes. |
| `L3CacheSpeed` | `uint?` | Clock speed of the Level 3 processor cache in MHz. |
| `LastErrorCode` | `uint?` | Last error code reported by the logical device. |
| `Level` | `ushort?` | Definition of the processor type based on CPUID. |
| `LoadPercentage` | `ushort?` | Percentage of processor time spent busy over a sample of about 200 milliseconds. Each physical processor reports the same system-wide value, or `null` if unavailable. |
| `Manufacturer` | `string?` | Processor manufacturer. |
| `MaxClockSpeed` | `uint?` | Maximum speed of the processor in MHz. |
| `Name` | `string?` | Label by which the processor is known. |
| `NumberOfCores` | `uint?` | Number of physical cores for the current processor. |
| `NumberOfEnabledCore` | `uint?` | Number of enabled cores per processor socket. |
| `NumberOfLogicalProcessors` | `uint?` | Number of logical processors for the current processor. |
| `OtherFamilyDescription` | `string?` | Processor family type when Family is set to 1 (Other). |
| `PackageId` | `string?` | Platform-local physical package locator when independently reported. Null if topology is not evidenced. |
| `PartNumber` | `string?` | Part number assigned by the manufacturer. |
| `PnpDeviceId` | `string?` | Windows Plug and Play device identifier. |
| `PowerManagementCapabilities` | [`PowerManagementCapability[]?`](PowerManagementCapability.md) | What the device can do to save power. |
| `PowerManagementSupported` | `bool?` | Whether the device can be power-managed. |
| `ProcessorId` | `string?` | Processor information describing processor features (x86-specific). |
| `ProcessorType` | [`ProcessorType?`](ProcessorType.md) | What the processor is for. |
| `Revision` | `ushort?` | System-level revision number. |
| `Role` | `string?` | Role of the processor (e.g. "Central Processor"). |
| `SecondLevelAddressTranslationExtensions` | `bool?` | Whether the processor supports address translation extensions for virtualization. |
| `SerialNumber` | `string?` | Processor serial number from SMBIOS. |
| `SocketDesignation` | `string?` | Type of chip socket used (e.g. "Socket AM5", "LGA1700"). |
| `Status` | `string?` | Current status of the processor ("OK", "Error", etc.). |
| `StatusInfo` | [`StatusInfo?`](StatusInfo.md) | Whether the logical device is enabled. |
| `Stepping` | `string?` | Revision level of the processor in the processor family. |
| `SystemCreationClassName` | `string?` | CreationClassName of the scoping computer system. |
| `SystemName` | `string?` | Name of the scoping system. |
| `ThreadCount` | `uint?` | Number of threads per processor socket. |
| `UniqueId` | `string?` | Globally unique identifier for the processor. |
| `UpgradeMethod` | `ushort?` | CPU socket upgrade method (1 = Other, 2 = Unknown, 3 = Daughter Board, etc.). |
| `Version` | `string?` | Processor revision number (e.g. "Model 2, Stepping 12"). |
| `VirtualizationFirmwareEnabled` | `bool?` | Whether firmware-enabled virtualization is active. |
| `VMMonitorModeExtensions` | `bool?` | Whether the processor supports Intel VT-x or AMD-V extensions. |
| `VoltageCaps` | `uint?` | Voltage capabilities of the processor (bit field). |

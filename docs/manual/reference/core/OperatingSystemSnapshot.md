---
hide:
  - toc
---

# OperatingSystemSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/OperatingSystemSnapshot.cs)

```csharp
public sealed class OperatingSystemSnapshot
```

Snapshot of the operating system. Maps to Win32_OperatingSystem.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `BootDevice` | `string?` | Name of the boot disk drive. |
| `BuildNumber` | `string?` | Build number of the operating system. |
| `BuildType` | `string?` | Type of build ("retail build", "checked build"). |
| `Caption` | `string?` | Short description including the OS version. |
| `CodeSet` | `string?` | ANSI code page value. |
| `CountryCode` | `string?` | Country/region code based on international phone dialing prefixes. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `CSCreationClassName` | `string?` | CreationClassName of the scoping computer system. |
| `CsdVersion` | `string?` | Latest service pack installed, or null if none. |
| `CSName` | `string?` | Name of the scoping computer system. |
| `CurrentTimeZone` | `short?` | Number of minutes the OS is offset from GMT. |
| `DataExecutionPrevention32BitApplications` | `bool?` | Whether DEP is set to work for 32-bit applications. |
| `DataExecutionPreventionAvailable` | `bool?` | Whether DEP hardware feature is available. |
| `DataExecutionPreventionDrivers` | `bool?` | Whether DEP is set to work for drivers. |
| `DataExecutionPreventionSupportPolicy` | [`DataExecutionPreventionPolicy?`](DataExecutionPreventionPolicy.md) | Which programs are protected with Data Execution Prevention (DEP). |
| `Debug` | `bool?` | Whether this is a debug/checked build. |
| `Description` | `string?` | Description of the operating system. |
| `Distributed` | `bool?` | Whether the OS is distributed across several nodes. |
| `EncryptionLevel` | `uint?` | Encryption level for secure transactions (0 = 40-bit, 1 = 128-bit, 2 = n-bit). |
| `ForegroundApplicationBoost` | `byte?` | Priority boost given to the foreground application (0 = None, 1 = Minimum, 2 = Maximum). |
| `FreePhysicalMemory` | `ulong?` | Amount of physical memory currently unused, in bytes. |
| `FreeSpaceInPagingFiles` | `ulong?` | Space available in the paging files, in bytes. |
| `FreeVirtualMemory` | `ulong?` | Virtual memory currently unused, in bytes. |
| `InstallDate` | `DateTime?` | Date and time the OS was installed. |
| `LargeSystemCache` | `uint?` | Deprecated; system cache memory optimization setting. |
| `LastBootUpTime` | `DateTime?` | Date and time the OS was last restarted. |
| `LocalDateTime` | `DateTime?` | Local date and time of day on the operating system. |
| `Locale` | `string?` | Language identifier (LANGID) used by the OS. |
| `Manufacturer` | `string?` | Name of the operating system manufacturer. |
| `MaxNumberOfProcesses` | `uint?` | Maximum number of process contexts the OS can support. |
| `MaxProcessMemorySize` | `ulong?` | Maximum memory that can be allocated to a process, in bytes. |
| `MuiLanguages` | `string[]?` | Array of MUI Pack languages installed. |
| `Name` | `string?` | Operating system instance name within a computer system. |
| `NumberOfLicensedUsers` | `uint?` | Number of user licenses for the OS. |
| `NumberOfProcesses` | `uint?` | Number of process contexts currently loaded or running. |
| `NumberOfUsers` | `uint?` | Number of user sessions for which the OS is storing state. |
| `OperatingSystemSku` | `uint?` | Stock Keeping Unit (SKU) number for the operating system. |
| `Organization` | `string?` | Registered organization name. |
| `OSArchitecture` | `string?` | Architecture of the operating system (e.g. "64-bit"). |
| `OSLanguage` | `uint?` | Language version of the operating system. |
| `OSProductSuite` | `uint?` | Installed and licensed system product additions (bit flags). |
| `OSType` | [`OSType?`](OSType.md) | Family of the operating system. |
| `OtherTypeDescription` | `string?` | Additional description for the current OS version. |
| `PaeEnabled` | `bool?` | Whether Physical Address Extensions (PAE) are enabled. |
| `PlusProductId` | `string?` | Not supported. Plus! product identifier. |
| `PlusVersionNumber` | `string?` | Not supported. Plus! version number. |
| `PortableOperatingSystem` | `bool?` | Whether the OS booted from an external USB device. |
| `Primary` | `bool?` | Whether this is the primary operating system. |
| `ProductType` | [`ProductType?`](ProductType.md) | Whether the system is meant for a workstation or a server. |
| `QuantumLength` | `byte?` | Not supported. Quantum length setting. |
| `QuantumType` | `byte?` | Not supported. Quantum type setting. |
| `RegisteredUser` | `string?` | Name of the registered user of the operating system. |
| `SerialNumber` | `string?` | Operating system product serial identification number. |
| `ServicePackMajorVersion` | `ushort?` | Major version number of the installed service pack. |
| `ServicePackMinorVersion` | `ushort?` | Minor version number of the installed service pack. |
| `SizeStoredInPagingFiles` | `ulong?` | Size of the paging files, in bytes. |
| `Status` | `string?` | Current status of the object. |
| `SuiteMask` | `uint?` | Bit flags identifying the product suites available on the system. |
| `SystemDevice` | `string?` | Physical disk partition on which the OS is installed. |
| `SystemDirectory` | `string?` | System directory of the operating system. |
| `SystemDrive` | `string?` | Letter of the disk drive on which the OS resides. |
| `TotalSwapSpaceSize` | `ulong?` | Total swap space, in bytes. |
| `TotalVirtualMemorySize` | `ulong?` | Total virtual memory, in bytes. |
| `TotalVisibleMemorySize` | `ulong?` | Total amount of physical memory available to the OS, in bytes. |
| `Version` | `string?` | Version number of the operating system (e.g. "10.0.19041"). |
| `WindowsDirectory` | `string?` | Windows directory of the operating system. |

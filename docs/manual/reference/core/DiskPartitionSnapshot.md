---
hide:
  - toc
---

# DiskPartitionSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/DiskPartitionSnapshot.cs)

```csharp
public sealed class DiskPartitionSnapshot
```

Snapshot of a disk partition. Maps to Win32_DiskPartition.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Access` | [`StorageAccess?`](StorageAccess.md) | Whether the media can be read and written. |
| `AdditionalAvailability` | `ushort?` | Additional availability of the partition beyond that specified in the Availability property. |
| `Availability` | [`Availability?`](Availability.md) | Whether the device is working and how much power it uses. |
| `BlockSize` | `ulong?` | Size in bytes of the blocks that form the storage extent. |
| `Bootable` | `bool?` | Whether the disk partition is the bootable partition. |
| `BootPartition` | `bool?` | Whether this is the partition from which the computer boots. |
| `Caption` | `string?` | Short description of the disk partition. |
| `ConfigManagerErrorCode` | [`DeviceProblem?`](DeviceProblem.md) | Why the device does not work, or [`DeviceProblem.None`](DeviceProblem.md#values). |
| `ConfigManagerUserConfig` | `bool?` | Whether the device is using a user-defined configuration. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `Description` | `string?` | Description of the disk partition. |
| `DeviceId` | `string?` | Unique identifier of the disk partition. |
| `DiskIndex` | `uint?` | Index number of the disk containing the partition. |
| `ErrorCleared` | `bool?` | Whether the error reported in LastErrorCode has been cleared. |
| `ErrorDescription` | `string?` | Free-form string providing information about the last error. |
| `ErrorMethodology` | `string?` | Type of error detection and correction supported by the device. |
| `HiddenSectors` | `uint?` | Number of hidden sectors in the partition. |
| `IdentifyingDescriptions` | `string[]?` | Array of identifying descriptions for the partition. |
| `Index` | `uint?` | Index number of the partition. |
| `InstallDate` | `DateTime?` | Date and time the partition was installed. |
| `LastErrorCode` | `uint?` | Last error code reported by the logical device. |
| `MaxQuiesceTime` | `ulong?` | Maximum time in milliseconds during which device can remain in a quiesced state. |
| `Name` | `string?` | Label by which the partition is known. |
| `NumberOfBlocks` | `ulong?` | Total number of consecutive blocks that form the storage extent. |
| `OtherIdentifyingInfo` | `ulong?` | Additional data beyond DeviceID to identify the logical device. |
| `PnpDeviceId` | `string?` | Windows Plug and Play device identifier of the logical device. |
| `PowerManagementCapabilities` | [`PowerManagementCapability[]?`](PowerManagementCapability.md) | What the device can do to save power. |
| `PowerManagementSupported` | `bool?` | Whether the device supports power management. |
| `PowerOnHours` | `ulong?` | Total number of hours the device has been powered on. |
| `PrimaryPartition` | `bool?` | Whether this is the primary partition. |
| `Purpose` | `string?` | Free-form string describing the media and its use. |
| `RewritePartition` | `bool?` | Whether the partition information has been rewritten. |
| `Size` | `ulong?` | Total size of the partition in bytes. |
| `StartingOffset` | `ulong?` | Starting offset of the partition from the beginning of the disk in bytes. |
| `Status` | `string?` | Current status of the partition. |
| `StatusInfo` | [`StatusInfo?`](StatusInfo.md) | Whether the logical device is enabled. |
| `SystemCreationClassName` | `string?` | Scoping system's CreationClassName. |
| `SystemName` | `string?` | Name of the scoping system. |
| `TotalPowerOnHours` | `ulong?` | Total number of hours the device has been powered on since manufacture. |
| `Type` | `string?` | Type of the partition (e.g. "GPT: Basic Data", "Installable File System"). |

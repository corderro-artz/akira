---
hide:
  - toc
---

# DiskDriveSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/DiskDriveSnapshot.cs)

```csharp
public sealed class DiskDriveSnapshot
```

Snapshot of a physical disk drive. Maps to Win32_DiskDrive.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Availability` | [`Availability?`](Availability.md) | Whether the device is working and how much power it uses. |
| `BytesPerSector` | `uint?` | Number of bytes in each sector. |
| `Capabilities` | [`DiskCapability[]?`](DiskCapability.md) | What the drive can do. |
| `CapabilityDescriptions` | `string[]?` | Descriptions of the disk capabilities. |
| `Caption` | `string?` | Short description of the disk drive. |
| `CompressionMethod` | `string?` | Manufacturer's compression method. |
| `ConfigManagerErrorCode` | [`DeviceProblem?`](DeviceProblem.md) | Why the device does not work, or [`DeviceProblem.None`](DeviceProblem.md#values). |
| `ConfigManagerUserConfig` | `bool?` | Whether the device uses a user-defined configuration. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `DefaultBlockSize` | `ulong?` | Default block size in bytes. |
| `Description` | `string?` | Description of the disk drive. |
| `DeviceId` | `string?` | Unique identifier of the disk drive. |
| `ErrorCleared` | `bool?` | Whether the error reported in LastErrorCode has been cleared. |
| `ErrorDescription` | `string?` | Free-form string about the last error. |
| `ErrorMethodology` | `string?` | Type of error detection and correction. |
| `FirmwareRevision` | `string?` | Physical drive number (e.g. "\\.\PHYSICALDRIVE0"). |
| `Index` | `uint?` | Disk drive index number. |
| `InstallDate` | `DateTime?` | Date and time the object was installed. |
| `InterfaceType` | `string?` | Interface type of the physical disk drive. |
| `LastErrorCode` | `uint?` | Last error code reported by the logical device. |
| `Manufacturer` | `string?` | Manufacturer of the disk drive. |
| `MaxBlockSize` | `ulong?` | Maximum block size in bytes. |
| `MaxMediaSize` | `ulong?` | Maximum media size, in bytes. |
| `MediaLoaded` | `bool?` | Whether the media can be read from. |
| `MediaType` | `string?` | Type of media used or accessed by the device. |
| `MinBlockSize` | `ulong?` | Minimum block size in bytes. |
| `Model` | `string?` | Manufacturer's model number of the disk drive. |
| `Name` | `string?` | Label by which the object is known. |
| `NeedsCleaning` | `bool?` | Whether the media access device needs cleaning. |
| `NumberOfMediaSupported` | `uint?` | Maximum number of media that can be supported/inserted. |
| `Partitions` | `uint?` | Number of partitions on the disk drive. |
| `PnpDeviceId` | `string?` | Windows Plug and Play device identifier. |
| `PowerManagementCapabilities` | [`PowerManagementCapability[]?`](PowerManagementCapability.md) | What the device can do to save power. |
| `PowerManagementSupported` | `bool?` | Whether the device can be power-managed. |
| `ScsiBus` | `uint?` | Number of SCSI bus used to access this drive. |
| `ScsiLogicalUnit` | `ushort?` | SCSI logical unit number (LUN). |
| `ScsiPort` | `ushort?` | SCSI port number. |
| `ScsiTargetId` | `ushort?` | Number of the disk drive on its SCSI bus. |
| `SectorsPerTrack` | `uint?` | Number of sectors in each track. |
| `SerialNumber` | `string?` | Serial number of the disk drive. |
| `Signature` | `uint?` | Disk identification (signature/MBR). |
| `Size` | `ulong?` | Size of the disk drive in bytes. |
| `Status` | `string?` | Current status of the object. |
| `StatusInfo` | [`StatusInfo?`](StatusInfo.md) | Whether the logical device is enabled. |
| `SystemCreationClassName` | `string?` | CreationClassName of the scoping computer system. |
| `SystemName` | `string?` | Name of the scoping system. |
| `TotalCylinders` | `ulong?` | Total number of cylinders on the disk drive. |
| `TotalHeads` | `uint?` | Total number of heads on the disk drive. |
| `TotalSectors` | `ulong?` | Total number of sectors on the disk drive. |
| `TotalTracks` | `ulong?` | Total number of tracks on the disk drive. |
| `TracksPerCylinder` | `uint?` | Number of tracks in each cylinder. |

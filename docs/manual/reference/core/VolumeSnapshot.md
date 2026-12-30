---
hide:
  - toc
---

# VolumeSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/VolumeSnapshot.cs)

```csharp
public sealed class VolumeSnapshot
```

Snapshot of a storage volume. Maps to Win32_Volume.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Access` | [`StorageAccess?`](StorageAccess.md) | Whether the media can be read and written. |
| `Automount` | `bool?` | Whether the volume is automatically mounted when it is added to the system. |
| `Availability` | [`Availability?`](Availability.md) | Whether the device is working and how much power it uses. |
| `BlockSize` | `ulong?` | Size in bytes of the blocks that form the storage extent. |
| `BootVolume` | `bool?` | Whether the volume contains the running operating system files. |
| `Capacity` | `ulong?` | Total capacity of the volume in bytes. |
| `Caption` | `string?` | Short description of the volume. |
| `Compressed` | `bool?` | Whether the volume is compressed. |
| `ConfigManagerErrorCode` | [`DeviceProblem?`](DeviceProblem.md) | Why the device does not work, or [`DeviceProblem.None`](DeviceProblem.md#values). |
| `ConfigManagerUserConfig` | `bool?` | Whether the device is using a user-defined configuration. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `Description` | `string?` | Description of the volume. |
| `DeviceId` | `string?` | Unique identifier of the volume. |
| `DirtyBitSet` | `bool?` | Whether the volume dirty bit is set. |
| `DriveLetter` | `string?` | Drive letter assigned to the volume (e.g. "C:"). |
| `DriveType` | `DriveType?` | Type of the drive. |
| `ErrorCleared` | `bool?` | Whether the error reported in LastErrorCode has been cleared. |
| `ErrorDescription` | `string?` | Free-form string providing information about the last error. |
| `ErrorMethodology` | `string?` | Type of error detection and correction supported by the device. |
| `FileSystem` | `string?` | File system on the volume (e.g. "NTFS", "FAT32", "ReFS"). |
| `FreeSpace` | `ulong?` | Number of bytes of free space available on the volume. |
| `IndexingEnabled` | `bool?` | Whether content indexing is enabled on the volume. |
| `InstallDate` | `DateTime?` | Date and time the volume was installed. |
| `Label` | `string?` | Volume label (user-friendly name). |
| `LastErrorCode` | `uint?` | Last error code reported by the logical device. |
| `MaximumFileNameLength` | `uint?` | Maximum length of a file name component supported by the file system. |
| `MountPoints` | `string[]?` | Observed mount-point aliases when the platform enumerates them; null where unavailable. |
| `Name` | `string?` | Label by which the volume is known. |
| `NumberOfBlocks` | `ulong?` | Total number of consecutive blocks that form the storage extent. |
| `PageFilePresent` | `bool?` | Whether the volume has a paging file. |
| `PnpDeviceId` | `string?` | Windows Plug and Play device identifier. |
| `PowerManagementCapabilities` | [`PowerManagementCapability[]?`](PowerManagementCapability.md) | What the device can do to save power. |
| `PowerManagementSupported` | `bool?` | Whether the device supports power management. |
| `Purpose` | `string?` | Free-form string describing the media and its use. |
| `QuotasEnabled` | `bool?` | Whether disk quotas are enabled on the volume. |
| `QuotasIncomplete` | `bool?` | Whether the disk quota scan is incomplete. |
| `QuotasRebuilding` | `bool?` | Whether the disk quota system is rebuilding its information. |
| `SerialNumber` | `uint?` | Serial number of the volume. |
| `Status` | `string?` | Current status of the volume. |
| `StatusInfo` | [`StatusInfo?`](StatusInfo.md) | Whether the logical device is enabled. |
| `SupportsDiskQuotas` | `bool?` | Whether the volume supports disk quotas. |
| `SupportsFileBasedCompression` | `bool?` | Whether the file system supports file-based compression. |
| `SystemCreationClassName` | `string?` | Scoping system's CreationClassName. |
| `SystemName` | `string?` | Name of the scoping system. |
| `SystemVolume` | `bool?` | Whether the volume contains the files needed to start the operating system. |

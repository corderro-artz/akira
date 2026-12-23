---
hide:
  - toc
---

# LogicalDiskSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/LogicalDiskSnapshot.cs)

```csharp
public sealed class LogicalDiskSnapshot
```

Snapshot of a logical disk volume. Maps to Win32_LogicalDisk.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Access` | [`StorageAccess?`](StorageAccess.md) | Whether the media can be read and written. |
| `Availability` | [`Availability?`](Availability.md) | Whether the device is working and how much power it uses. |
| `BlockSize` | `ulong?` | Block size of the logical disk in bytes. |
| `Caption` | `string?` | Short description of the logical disk. |
| `Compressed` | `bool?` | Whether the logical volume is compressed. |
| `ConfigManagerErrorCode` | [`DeviceProblem?`](DeviceProblem.md) | Why the device does not work, or [`DeviceProblem.None`](DeviceProblem.md#values). |
| `ConfigManagerUserConfig` | `bool?` | Whether the device uses a user-defined configuration. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `Description` | `string?` | Description of the logical disk. |
| `DeviceId` | `string?` | Unique identifier of the logical disk (e.g. "C:"). |
| `DriveType` | `DriveType?` | Type of the drive. |
| `ErrorCleared` | `bool?` | Whether the error reported in LastErrorCode has been cleared. |
| `ErrorDescription` | `string?` | Free-form string about the last error. |
| `ErrorMethodology` | `string?` | Type of error detection and correction. |
| `FileSystem` | `string?` | File system of the logical disk (e.g. "NTFS"). |
| `FreeSpace` | `ulong?` | Free space in bytes. |
| `InstallDate` | `DateTime?` | Date and time the object was installed. |
| `LastErrorCode` | `uint?` | Last error code reported by the logical device. |
| `MaximumComponentLength` | `uint?` | Maximum length of a filename component (between backslashes). |
| `MediaType` | `uint?` | Type of the media (0 = unknown, 11 = removable, 12 = fixed disk). Other numbers are floppy disks. |
| `Name` | `string?` | Label by which the object is known. |
| `NumberOfBlocks` | `ulong?` | Number of blocks in the logical disk. |
| `PnpDeviceId` | `string?` | Windows Plug and Play device identifier. |
| `PowerManagementCapabilities` | [`PowerManagementCapability[]?`](PowerManagementCapability.md) | What the device can do to save power. |
| `PowerManagementSupported` | `bool?` | Whether the device can be power-managed. |
| `ProviderName` | `string?` | Network path to the logical device (for network drives). |
| `Purpose` | `string?` | Free-form string describing the media and its use. |
| `QuotasDisabled` | `bool?` | If true, supports quotas. |
| `QuotasIncomplete` | `bool?` | If true, quota limits are enforced. |
| `QuotasRebuilding` | `bool?` | If true, quota system rebuilding is in progress. |
| `Size` | `ulong?` | Size of the disk in bytes. |
| `Status` | `string?` | Current status of the object. |
| `StatusInfo` | [`StatusInfo?`](StatusInfo.md) | Whether the logical device is enabled. |
| `SupportsDiskQuotas` | `bool?` | Whether file-based compression is supported. |
| `SupportsFileBasedCompression` | `bool?` | Whether the logical disk partition supports file-based compression. |
| `SystemCreationClassName` | `string?` | CreationClassName of the scoping computer system. |
| `SystemName` | `string?` | Name of the scoping system. |
| `VolumeDirty` | `bool?` | Whether the disk needs a chkdsk run at the next restart. |
| `VolumeName` | `string?` | Volume name of the logical disk. |
| `VolumeSerialNumber` | `string?` | Volume serial number of the logical disk. |

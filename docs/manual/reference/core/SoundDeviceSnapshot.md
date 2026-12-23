---
hide:
  - toc
---

# SoundDeviceSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/SoundDeviceSnapshot.cs)

```csharp
public sealed class SoundDeviceSnapshot
```

Snapshot of a sound device. Maps to Win32_SoundDevice.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Availability` | [`Availability?`](Availability.md) | Whether the device is working and how much power it uses. |
| `Caption` | `string?` | Short description of the sound device. |
| `ConfigManagerErrorCode` | [`DeviceProblem?`](DeviceProblem.md) | Why the device does not work, or [`DeviceProblem.None`](DeviceProblem.md#values). |
| `ConfigManagerUserConfig` | `bool?` | Whether the device is using a user-defined configuration. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `Description` | `string?` | Description of the sound device. |
| `DeviceId` | `string?` | Unique identifier of the sound device. |
| `DmaBufferSize` | `ulong?` | Size, in bytes of the DMA buffer. |
| `ErrorCleared` | `bool?` | Whether the error reported in LastErrorCode has been cleared. |
| `ErrorDescription` | `string?` | Free-form string providing information about the last error. |
| `InstallDate` | `DateTime?` | Date and time the sound device was installed. |
| `LastErrorCode` | `uint?` | Last error code reported by the logical device. |
| `Manufacturer` | `string?` | Manufacturer of the sound device. |
| `Mpu401Address` | `uint?` | MPU-401 I/O address used by the sound device. |
| `Name` | `string?` | Name of the sound device. |
| `PnpDeviceId` | `string?` | Windows Plug and Play device identifier. |
| `PowerManagementCapabilities` | [`PowerManagementCapability[]?`](PowerManagementCapability.md) | What the device can do to save power. |
| `PowerManagementSupported` | `bool?` | Whether the device supports power management. |
| `ProductName` | `string?` | Product name of the sound device. |
| `Status` | `string?` | Current status of the sound device. |
| `StatusInfo` | [`StatusInfo?`](StatusInfo.md) | Whether the logical device is enabled. |
| `SystemCreationClassName` | `string?` | Scoping system's CreationClassName. |
| `SystemName` | `string?` | Name of the scoping system. |

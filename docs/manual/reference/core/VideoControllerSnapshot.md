---
hide:
  - toc
---

# VideoControllerSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira/Snapshots/VideoControllerSnapshot.cs)

```csharp
public sealed class VideoControllerSnapshot
```

Snapshot of a video controller (GPU). Maps to Win32_VideoController.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AcceleratorCapabilities` | [`AcceleratorCapability[]?`](AcceleratorCapability.md) | What the accelerator of the adapter can do. |
| `AdapterCompatibility` | `string?` | Name of the adapter's compatible display adapter. |
| `AdapterDacType` | `string?` | DAC type (e.g. "Integrated RAMDAC"). |
| `AdapterId` | `string?` | Session-scoped adapter key that can be matched to a display's AdapterId only when the platform confirms the association. |
| `AdapterRam` | `ulong?` | Memory size of the video adapter in bytes. |
| `Availability` | [`Availability?`](Availability.md) | Whether the device is working and how much power it uses. |
| `CapabilityDescriptions` | `string[]?` | Descriptions of the accelerator capabilities. |
| `Caption` | `string?` | Short description of the video controller. |
| `ColorTableEntries` | `uint?` | Number of color table entries. |
| `ConfigManagerErrorCode` | [`DeviceProblem?`](DeviceProblem.md) | Why the device does not work, or [`DeviceProblem.None`](DeviceProblem.md#values). |
| `ConfigManagerUserConfig` | `bool?` | Whether the device uses a user-defined configuration. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `CurrentBitsPerPixel` | `uint?` | Current number of bits used for each pixel. |
| `CurrentHorizontalResolution` | `uint?` | Current horizontal resolution in pixels. |
| `CurrentNumberOfColors` | `ulong?` | Number of colors supported at the current resolution. |
| `CurrentNumberOfColumns` | `uint?` | Number of columns for this video controller. |
| `CurrentNumberOfRows` | `uint?` | Number of rows for this video controller. |
| `CurrentRefreshRate` | `uint?` | Frequency at which the video controller refreshes the screen. |
| `CurrentScanMode` | [`ScanMode?`](ScanMode.md) | How the display draws its lines. |
| `CurrentVerticalResolution` | `uint?` | Current vertical resolution in pixels. |
| `Description` | `string?` | Description of the video controller. |
| `DeviceId` | `string?` | Unique identifier of the device. |
| `DeviceSpecificPens` | `uint?` | Number of device-specific pens. |
| `DitherType` | `uint?` | Dither type (1 = none, 2 = coarse brush, 3 = fine brush, 4 = line art, 5 = gray scaling). |
| `DriverDate` | `DateTime?` | Last modification date of the driver. |
| `DriverVersion` | `string?` | Version of the video driver. |
| `ErrorCleared` | `bool?` | Whether the error reported in LastErrorCode has been cleared. |
| `ErrorDescription` | `string?` | Free-form string about the last error. |
| `IcmIntent` | `uint?` | Image Color Management intent (1 = saturation, 2 = contrast, 3 = exact color). |
| `IcmMethod` | `uint?` | Image Color Management method (1 = disabled, 2 = Windows, 3 = driver, 4 = device). |
| `InfFilename` | `string?` | Path of the INF file for this device. |
| `InfSection` | `string?` | Section of the INF file used for this device. |
| `InstallDate` | `DateTime?` | Date and time the object was installed. |
| `InstalledDisplayDrivers` | `string?` | Name of the installed display driver files. |
| `LastErrorCode` | `uint?` | Last error code reported by the logical device. |
| `MaxMemorySupported` | `uint?` | Maximum amount of memory supported in bytes. |
| `MaxNumberControlled` | `uint?` | Maximum number of directly addressable entities. |
| `MaxRefreshRate` | `uint?` | Maximum refresh rate of the video controller in Hz. |
| `MinRefreshRate` | `uint?` | Minimum refresh rate of the video controller in Hz. |
| `Monochrome` | `bool?` | Whether the video controller supports monochrome only. |
| `Name` | `string?` | Label by which the object is known. |
| `NumberOfColorPlanes` | `ushort?` | Current number of color planes. |
| `NumberOfVideoPages` | `uint?` | Number of video pages the current resolution and available memory allow. |
| `PnpDeviceId` | `string?` | Windows Plug and Play device identifier. |
| `PowerManagementCapabilities` | [`PowerManagementCapability[]?`](PowerManagementCapability.md) | What the device can do to save power. |
| `PowerManagementSupported` | `bool?` | Whether the device can be power-managed. |
| `ProtocolSupported` | `ushort?` | Protocol supported for controller access. |
| `ReservedSystemPaletteEntries` | `uint?` | Number of reserved system palette entries. |
| `SpecificationVersion` | `uint?` | Specification version number. |
| `Status` | `string?` | Current status of the object. |
| `StatusInfo` | [`StatusInfo?`](StatusInfo.md) | Whether the logical device is enabled. |
| `SystemCreationClassName` | `string?` | CreationClassName of the scoping computer system. |
| `SystemName` | `string?` | Name of the scoping system. |
| `SystemPaletteEntries` | `uint?` | Current number of system palette entries. |
| `TimeOfLastReset` | `DateTime?` | Date and time of the last controller reset. |
| `VideoArchitecture` | [`VideoArchitecture?`](VideoArchitecture.md) | Graphics standard of the adapter. |
| `VideoMemoryType` | [`VideoMemoryType?`](VideoMemoryType.md) | Kind of the video memory. |
| `VideoMode` | `ushort?` | Current video mode. |
| `VideoModeDescription` | `string?` | Current resolution and color description. |
| `VideoProcessor` | `string?` | Free-form string describing the video processor. |

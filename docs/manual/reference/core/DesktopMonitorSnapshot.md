---
hide:
  - toc
---

# DesktopMonitorSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/DesktopMonitorSnapshot.cs)

```csharp
public sealed class DesktopMonitorSnapshot
```

Snapshot of a desktop monitor. Maps to Win32_DesktopMonitor.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Availability` | [`Availability?`](Availability.md) | Whether the device is working and how much power it uses. |
| `Bandwidth` | `uint?` | Monitor bandwidth in MHz. |
| `Caption` | `string?` | Short description of the monitor. |
| `ConfigManagerErrorCode` | [`DeviceProblem?`](DeviceProblem.md) | Why the device does not work, or [`DeviceProblem.None`](DeviceProblem.md#values). |
| `ConfigManagerUserConfig` | `bool?` | Whether the device uses a user-defined configuration. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `Description` | `string?` | Description of the monitor. |
| `DeviceId` | `string?` | Unique identifier of the monitor. |
| `DisplayType` | [`DisplayType?`](DisplayType.md) | Kind of the monitor. |
| `ErrorCleared` | `bool?` | Whether the error reported in LastErrorCode has been cleared. |
| `ErrorDescription` | `string?` | Free-form string about the last error. |
| `InstallDate` | `DateTime?` | Date and time the object was installed. |
| `IsLocked` | `bool?` | Whether the monitor is locked (preventing user input). |
| `LastErrorCode` | `uint?` | Last error code reported by the logical device. |
| `MonitorManufacturer` | `string?` | Name of the monitor manufacturer. |
| `MonitorType` | `string?` | Type of monitor. |
| `Name` | `string?` | Label by which the object is known. |
| `PixelsPerXLogicalInch` | `uint?` | Horizontal resolution of the monitor in pixels per logical inch. |
| `PixelsPerYLogicalInch` | `uint?` | Vertical resolution of the monitor in pixels per logical inch. |
| `PnpDeviceId` | `string?` | Windows Plug and Play device identifier. |
| `PowerManagementCapabilities` | [`PowerManagementCapability[]?`](PowerManagementCapability.md) | What the device can do to save power. |
| `PowerManagementSupported` | `bool?` | Whether the device can be power-managed. |
| `ScreenHeight` | `uint?` | Logical height of the display in screen coordinates. |
| `ScreenWidth` | `uint?` | Logical width of the display in screen coordinates. |
| `Status` | `string?` | Current status of the object. |
| `StatusInfo` | [`StatusInfo?`](StatusInfo.md) | Whether the logical device is enabled. |
| `SystemCreationClassName` | `string?` | CreationClassName of the scoping computer system. |
| `SystemName` | `string?` | Name of the scoping system. |

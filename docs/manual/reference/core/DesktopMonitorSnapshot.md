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
| `ActivePixelHeight` | `uint?` | Height in pixels of the current display signal or platform-reported active pixel mode. |
| `ActivePixelWidth` | `uint?` | Width in pixels of the current display signal or platform-reported active pixel mode. |
| `AdapterId` | `string?` | Topology-side adapter key when known. Only links to a graphics inventory entry if that entry exposes the same key. |
| `Availability` | [`Availability?`](Availability.md) | Whether the device is working and how much power it uses. |
| `Bandwidth` | `uint?` | Monitor bandwidth in MHz. |
| `Caption` | `string?` | Short description of the monitor. |
| `ConfigManagerErrorCode` | [`DeviceProblem?`](DeviceProblem.md) | Why the device does not work, or [`DeviceProblem.None`](DeviceProblem.md#values). |
| `ConfigManagerUserConfig` | `bool?` | Whether the device uses a user-defined configuration. |
| `Connector` | `string?` | Platform-reported connector or connection technology. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `Description` | `string?` | Description of the monitor. |
| `DeviceId` | `string?` | Unique identifier of the monitor. |
| `DisplayId` | `string?` | Opaque, nonsecret display target key within the current machine session. May change after reconnect or restart. |
| `DisplayType` | [`DisplayType?`](DisplayType.md) | Kind of the monitor. |
| `ErrorCleared` | `bool?` | Whether the error reported in LastErrorCode has been cleared. |
| `ErrorDescription` | `string?` | Free-form string about the last error. |
| `InstallDate` | `DateTime?` | Date and time the object was installed. |
| `IsActive` | `bool?` | Whether the display is participating in the applied display topology, not whether its panel is awake. |
| `IsConnected` | `bool?` | Whether a connected display is evidenced by the platform. |
| `IsLocked` | `bool?` | Whether the monitor is locked (preventing user input). |
| `IsMirrored` | `bool?` | Whether the display shares a mirrored desktop source. |
| `IsPrimary` | `bool?` | Whether the display is on the primary desktop source. |
| `LastErrorCode` | `uint?` | Last error code reported by the logical device. |
| `LogicalHeight` | `uint?` | Height of the desktop source in desktop coordinates, not necessarily signal pixels. |
| `LogicalWidth` | `uint?` | Width of the desktop source in desktop coordinates, not necessarily signal pixels. |
| `LogicalX` | `int?` | Desktop source left coordinate in the platform's desktop coordinate space. |
| `LogicalY` | `int?` | Desktop source top coordinate in the platform's desktop coordinate space. |
| `ModeSource` | `string?` | Source of the current display-mode evidence. Null when not measured. |
| `MonitorManufacturer` | `string?` | Name of the monitor manufacturer. |
| `MonitorType` | `string?` | Type of monitor. |
| `Name` | `string?` | Label by which the object is known. |
| `PixelsPerXLogicalInch` | `uint?` | Horizontal resolution of the monitor in pixels per logical inch. |
| `PixelsPerYLogicalInch` | `uint?` | Vertical resolution of the monitor in pixels per logical inch. |
| `PnpDeviceId` | `string?` | Windows Plug and Play device identifier. |
| `PowerManagementCapabilities` | [`PowerManagementCapability[]?`](PowerManagementCapability.md) | What the device can do to save power. |
| `PowerManagementSupported` | `bool?` | Whether the device can be power-managed. |
| `PreferredPixelHeight` | `uint?` | Height in pixels of an explicitly reported preferred mode, not a measurement of the current mode. |
| `PreferredPixelWidth` | `uint?` | Width in pixels of an explicitly reported preferred mode, not a measurement of the current mode. |
| `RefreshRateDenominator` | `uint?` | Nonzero denominator of the nominal refresh rate when the platform reports an exact rational. |
| `RefreshRateHz` | `double?` | Nominal current display-mode refresh in hertz, not an instantaneous variable refresh measurement. |
| `RefreshRateNumerator` | `uint?` | Numerator of the nominal refresh rate when the platform reports an exact rational. |
| `RotationDegrees` | `int?` | Platform-reported display rotation in degrees. |
| `ScreenHeight` | `uint?` | Legacy provider-reported height. For actual signal pixels or desktop dimensions, use the corresponding explicit mode fields. |
| `ScreenWidth` | `uint?` | Legacy provider-reported width. For actual signal pixels or desktop dimensions, use the corresponding explicit mode fields. |
| `SourceId` | `string?` | Desktop source key when known. Multiple mirrored displays can share a source. |
| `Status` | `string?` | Current status of the object. |
| `StatusInfo` | [`StatusInfo?`](StatusInfo.md) | Whether the logical device is enabled. |
| `SystemCreationClassName` | `string?` | CreationClassName of the scoping computer system. |
| `SystemName` | `string?` | Name of the scoping system. |

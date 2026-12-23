---
hide:
  - toc
---

# FanSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/FanSnapshot.cs)

```csharp
public sealed class FanSnapshot
```

Snapshot of a cooling fan. Maps to Win32_Fan.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `ActiveCooling` | `bool?` | Whether the fan provides active (true) or passive (false) cooling. |
| `Availability` | [`Availability?`](Availability.md) | Whether the device is working and how much power it uses. |
| `Caption` | `string?` | Short description of the fan. |
| `ConfigManagerErrorCode` | [`DeviceProblem?`](DeviceProblem.md) | Why the device does not work, or [`DeviceProblem.None`](DeviceProblem.md#values). |
| `ConfigManagerUserConfig` | `bool?` | Whether the device is using a user-defined configuration. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `Description` | `string?` | Description of the fan. |
| `DesiredSpeed` | `ulong?` | Desired speed of the fan in revolutions per minute. |
| `DeviceId` | `string?` | Unique identifier of the fan. |
| `ErrorCleared` | `bool?` | Whether the error reported in LastErrorCode has been cleared. |
| `ErrorDescription` | `string?` | Free-form string providing information about the last error. |
| `InstallDate` | `DateTime?` | Date and time the fan was installed. |
| `LastErrorCode` | `uint?` | Last error code reported by the logical device. |
| `Name` | `string?` | Name of the fan. |
| `PnpDeviceId` | `string?` | Windows Plug and Play device identifier. |
| `PowerManagementCapabilities` | [`PowerManagementCapability[]?`](PowerManagementCapability.md) | What the device can do to save power. |
| `PowerManagementSupported` | `bool?` | Whether the device supports power management. |
| `Status` | `string?` | Current status of the fan. |
| `StatusInfo` | [`StatusInfo?`](StatusInfo.md) | Whether the logical device is enabled. |
| `SystemCreationClassName` | `string?` | Scoping system's CreationClassName. |
| `SystemName` | `string?` | Name of the scoping system. |
| `VariableSpeed` | `bool?` | Whether the fan speed can be varied. |

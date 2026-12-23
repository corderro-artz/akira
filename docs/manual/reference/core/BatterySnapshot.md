---
hide:
  - toc
---

# BatterySnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/BatterySnapshot.cs)

```csharp
public sealed class BatterySnapshot
```

Snapshot of a battery. Maps to Win32_Battery.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Availability` | [`Availability?`](Availability.md) | Whether the device is working and how much power it uses. |
| `BatteryRechargeTime` | `uint?` | Time needed to fully charge the battery, in minutes. |
| `BatteryStatus` | [`BatteryStatus?`](BatteryStatus.md) | What the battery is doing. |
| `Caption` | `string?` | Short description of the battery. |
| `Chemistry` | [`BatteryChemistry?`](BatteryChemistry.md) | What the battery is made of. |
| `ConfigManagerErrorCode` | [`DeviceProblem?`](DeviceProblem.md) | Why the device does not work, or [`DeviceProblem.None`](DeviceProblem.md#values). |
| `ConfigManagerUserConfig` | `bool?` | Whether the device is using a user-defined configuration. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `Description` | `string?` | Description of the battery. |
| `DesignCapacity` | `uint?` | Design capacity of the battery in milliwatt-hours. |
| `DesignVoltage` | `ulong?` | Design voltage of the battery in millivolts. |
| `DeviceId` | `string?` | Unique identifier of the battery. |
| `ErrorCleared` | `bool?` | Whether the error reported in LastErrorCode has been cleared. |
| `ErrorDescription` | `string?` | Free-form string providing information about the last error. |
| `EstimatedChargeRemaining` | `ushort?` | Estimated percentage of charge remaining. |
| `EstimatedRunTime` | `uint?` | Estimated time in minutes to complete charging or remaining battery life. |
| `ExpectedBatteryLife` | `uint?` | Expected lifetime of a fully charged battery, in minutes. |
| `ExpectedLife` | `uint?` | Expected life of the battery in minutes when fully charged. |
| `FullChargeCapacity` | `uint?` | Full charge capacity of the battery in milliwatt-hours. |
| `InstallDate` | `DateTime?` | Date and time the battery was installed. |
| `LastErrorCode` | `uint?` | Last error code reported by the logical device. |
| `MaxRechargeTime` | `uint?` | Maximum time in minutes to fully charge the battery. |
| `Name` | `string?` | Name of the battery. |
| `PnpDeviceId` | `string?` | Windows Plug and Play device identifier. |
| `PowerManagementCapabilities` | [`PowerManagementCapability[]?`](PowerManagementCapability.md) | What the device can do to save power. |
| `PowerManagementSupported` | `bool?` | Whether the device supports power management. |
| `SmartBatteryVersion` | `string?` | Smart Battery Data Specification version supported. |
| `Status` | `string?` | Current status of the battery. |
| `StatusInfo` | [`StatusInfo?`](StatusInfo.md) | Whether the logical device is enabled. |
| `SystemCreationClassName` | `string?` | Scoping system's CreationClassName. |
| `SystemName` | `string?` | Name of the scoping system. |
| `TimeOnBattery` | `uint?` | Elapsed time in seconds since the computer was last switched to battery power. |
| `TimeToFullCharge` | `uint?` | Remaining time in minutes to charge the battery fully. |

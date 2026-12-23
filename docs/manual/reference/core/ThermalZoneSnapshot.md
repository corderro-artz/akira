---
hide:
  - toc
---

# ThermalZoneSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/ThermalZoneSnapshot.cs)

```csharp
public sealed class ThermalZoneSnapshot
```

Snapshot of a thermal zone temperature. Maps to MSAcpi_ThermalZoneTemperature.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Active` | `bool?` | Whether the thermal zone is active. |
| `ActiveTripPoint` | `uint[]?` | Active trip point temperatures in tenths of degrees Kelvin. |
| `ActiveTripPointCount` | `uint?` | Number of active trip points. |
| `CriticalTripPoint` | `uint?` | Critical trip point temperature in tenths of degrees Kelvin. |
| `CurrentTemperature` | `uint?` | Current temperature in tenths of degrees Kelvin. |
| `InstanceName` | `string?` | WMI instance name identifying the thermal zone. |
| `PassiveTripPoint` | `uint?` | Passive trip point temperature in tenths of degrees Kelvin. |
| `SamplingPeriod` | `uint?` | Rate at which the zone should be sampled in tenths of a second. |
| `ThermalConstant1` | `uint?` | First thermal constant for the zone. |
| `ThermalConstant2` | `uint?` | Second thermal constant for the zone. |
| `ThermalStamp` | `uint?` | Thermal information stamp value. |

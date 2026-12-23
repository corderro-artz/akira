---
hide:
  - toc
---

# BatteryStatus

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/BatteryStatus.cs)

```csharp
public enum BatteryStatus
```

What a battery is doing.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `1` | `Discharging` | The battery powers the computer. |
| `2` | `ExternalPower` | The computer has external power, and the battery is not always charging. |
| `3` | `FullyCharged` | The battery is full. |
| `4` | `Low` | The charge is low. |
| `5` | `Critical` | The charge is critically low. |
| `6` | `Charging` | The battery is charging. |
| `7` | `ChargingAndHigh` | The battery is charging, and the charge is high. |
| `8` | `ChargingAndLow` | The battery is charging, and the charge is low. |
| `9` | `ChargingAndCritical` | The battery is charging, and the charge is critically low. |
| `10` | `Undefined` | The state is not defined. |
| `11` | `PartiallyCharged` | The battery is partially charged. |

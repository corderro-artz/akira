---
hide:
  - toc
---

# PowerManagementCapability

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/PowerManagementCapability.cs)

```csharp
public enum PowerManagementCapability
```

What a device can do to save power.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `Unknown` | The capabilities are not known. |
| `1` | `NotSupported` | The device cannot save power. |
| `2` | `Disabled` | The device can save power, but this is switched off. |
| `3` | `Enabled` | The device can save power, and this is switched on. |
| `4` | `AutomaticPowerSaving` | The device decides itself when to save power. |
| `5` | `PowerStateSettable` | Software can change the power state. |
| `6` | `PowerCyclingSupported` | Software can switch the device off and on again. |
| `7` | `TimedPowerOnSupported` | The device can switch itself on at a set time. |

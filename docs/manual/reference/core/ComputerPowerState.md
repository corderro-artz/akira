---
hide:
  - toc
---

# ComputerPowerState

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/ComputerPowerState.cs)

```csharp
public enum ComputerPowerState
```

The power state of a computer.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `Unknown` | The state is not known. |
| `1` | `FullPower` | Running with full power. |
| `2` | `LowPowerMode` | Saving power, and still working. |
| `3` | `Standby` | Saving power in standby. |
| `4` | `PowerSave` | Saving power, without details. |
| `5` | `PowerCycle` | Being switched off and on again. |
| `6` | `PowerOff` | Switched off. |
| `7` | `PowerSaveWarning` | Saving power, and with a warning. |
| `8` | `Hibernate` | Hibernating. |
| `9` | `SoftOff` | Switched off by software. |

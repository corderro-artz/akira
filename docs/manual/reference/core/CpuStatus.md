---
hide:
  - toc
---

# CpuStatus

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/CpuStatus.cs)

```csharp
public enum CpuStatus
```

Whether a processor is in use.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `Unknown` | The state is not known. |
| `1` | `Enabled` | The processor is enabled. |
| `2` | `DisabledByUser` | Switched off in the settings of the firmware. |
| `3` | `DisabledByFirmware` | Switched off by the firmware after an error. |
| `4` | `Idle` | The processor is idle. |
| `7` | `Other` | Another state. |

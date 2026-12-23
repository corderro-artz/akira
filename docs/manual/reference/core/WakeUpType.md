---
hide:
  - toc
---

# WakeUpType

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/WakeUpType.cs)

```csharp
public enum WakeUpType
```

What switched the computer on.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `1` | `Other` | Another event. |
| `2` | `Unknown` | The event is not known. |
| `3` | `ApmTimer` | A timer of the power management. |
| `4` | `ModemRing` | A call to the modem. |
| `5` | `LanRemote` | A message from the network. |
| `6` | `PowerSwitch` | The power button. |
| `7` | `PciPme` | A PCI device. |
| `8` | `ACPowerRestored` | The return of the power after a failure. |

---
hide:
  - toc
---

# Availability

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/Availability.cs)

```csharp
public enum Availability
```

Whether a device is working and how much power it uses.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `1` | `Other` | Another state, which `Status` can describe. |
| `2` | `Unknown` | The state is not known. |
| `3` | `Running` | Running with full power. |
| `4` | `Warning` | Running, but with a warning. |
| `5` | `InTest` | Being tested. |
| `6` | `NotApplicable` | The device has no such state. |
| `7` | `PowerOff` | Switched off. |
| `8` | `Offline` | Not connected to the system. |
| `9` | `OffDuty` | Working, but not in use. |
| `10` | `Degraded` | Running with less than its full function. |
| `11` | `NotInstalled` | Not installed. |
| `12` | `InstallError` | The installation failed. |
| `13` | `PowerSave` | Saving power, without details. |
| `14` | `LowPowerMode` | Saving power, and still working. |
| `15` | `Standby` | Not working, but ready to continue quickly. |
| `16` | `PowerCycle` | Being switched off and on again. |
| `17` | `PowerSaveWarning` | Saving power, and with a warning. |
| `18` | `Paused` | Paused. |
| `19` | `NotReady` | Not ready. |
| `20` | `NotConfigured` | Not configured. |
| `21` | `Quiesced` | Not accepting new work. |

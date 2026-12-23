---
hide:
  - toc
---

# PrinterErrorState

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/PrinterErrorState.cs)

```csharp
public enum PrinterErrorState
```

The error that a printer reports.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `Unknown` | The state is not known. |
| `1` | `Other` | Another error. |
| `2` | `NoError` | There is no error. |
| `3` | `LowPaper` | There is little paper left. |
| `4` | `NoPaper` | There is no paper left. |
| `5` | `LowToner` | There is little toner left. |
| `6` | `NoToner` | There is no toner left. |
| `7` | `DoorOpen` | A door is open. |
| `8` | `Jammed` | Paper is jammed. |
| `9` | `Offline` | Not connected. |
| `10` | `ServiceRequested` | The printer needs service. |
| `11` | `OutputBinFull` | The output bin is full. |

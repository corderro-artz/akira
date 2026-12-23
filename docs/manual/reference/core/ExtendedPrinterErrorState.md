---
hide:
  - toc
---

# ExtendedPrinterErrorState

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/ExtendedPrinterErrorState.cs)

```csharp
public enum ExtendedPrinterErrorState
```

The error that a printer reports, in more detail. Up to 8, the numbers are those of [`PrinterErrorState`](PrinterErrorState.md).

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
| `9` | `ServiceRequested` | The printer needs service. |
| `10` | `OutputBinFull` | The output bin is full. |
| `11` | `PaperProblem` | There is a problem with the paper. |
| `12` | `CannotPrintPage` | A page cannot be printed. |
| `13` | `UserInterventionRequired` | Somebody has to look at the printer. |
| `14` | `OutOfMemory` | The printer has too little memory. |
| `15` | `ServerUnknown` | The state of the print server is not known. |

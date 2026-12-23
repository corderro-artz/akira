---
hide:
  - toc
---

# PrinterStatus

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Codes/PrinterStatus.cs)

```csharp
public enum PrinterStatus
```

What a printer is doing. The values from [`Paused`](#values) on are only in [`PrinterSnapshot.ExtendedPrinterStatus`](PrinterSnapshot.md#properties).

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `1` | `Other` | Another state. |
| `2` | `Unknown` | The state is not known. |
| `3` | `Idle` | Ready to print. |
| `4` | `Printing` | Printing. |
| `5` | `WarmingUp` | Warming up. |
| `6` | `StoppedPrinting` | Stopped during a job. |
| `7` | `Offline` | Not connected. |
| `8` | `Paused` | Paused. |
| `9` | `Error` | There is an error. |
| `10` | `Busy` | Busy. |
| `11` | `NotAvailable` | Not available. |
| `12` | `Waiting` | Waiting. |
| `13` | `Processing` | Processing a job. |
| `14` | `Initializing` | Starting. |
| `15` | `PowerSave` | Saving power. |
| `16` | `PendingDeletion` | Being removed. |
| `17` | `IOActive` | Receiving or sending data. |
| `18` | `ManualFeed` | Waiting for paper to be fed by hand. |

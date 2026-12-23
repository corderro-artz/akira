---
hide:
  - toc
---

# PrinterSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/PrinterSnapshot.cs)

```csharp
public sealed class PrinterSnapshot
```

Snapshot of a printer. Maps to Win32_Printer.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Attributes` | `uint?` | Printer configuration attributes (bitmap). |
| `Availability` | [`Availability?`](Availability.md) | Whether the device is working and how much power it uses. |
| `AvailableJobSheets` | `string[]?` | Array of available job sheet names. |
| `AveragePagesPerMinute` | `uint?` | Average number of pages per minute the printer can produce. |
| `Capabilities` | [`PrinterCapability[]?`](PrinterCapability.md) | What the printer can do. |
| `CapabilityDescriptions` | `string[]?` | Array of descriptions for the corresponding Capabilities entries. |
| `Caption` | `string?` | Short description of the printer. |
| `CharSetsSupported` | `string[]?` | Array of character sets supported by the printer. |
| `Comment` | `string?` | Comment for the printer. |
| `ConfigManagerErrorCode` | [`DeviceProblem?`](DeviceProblem.md) | Why the device does not work, or [`DeviceProblem.None`](DeviceProblem.md#values). |
| `ConfigManagerUserConfig` | `bool?` | Whether the device is using a user-defined configuration. |
| `CreationClassName` | `string?` | Name of the first concrete class in the inheritance chain. |
| `CurrentCapabilities` | [`PrinterCapability[]?`](PrinterCapability.md) | What the printer can do for the current job. |
| `CurrentCharSet` | `string?` | Current character set being used. |
| `CurrentLanguage` | `ushort?` | Current printer language being used. |
| `CurrentMimeType` | `string?` | Current MIME type being used. |
| `CurrentNaturalLanguage` | `string?` | Current natural language of the printer. |
| `CurrentPaperType` | `string?` | Current paper type in use. |
| `Default` | `bool?` | Whether this is the default printer. |
| `DefaultCapabilities` | [`PrinterCapability[]?`](PrinterCapability.md) | What the printer does if a job does not say otherwise. |
| `DefaultCopies` | `uint?` | Default number of copies per print job. |
| `DefaultLanguage` | `ushort?` | Default printer language. |
| `DefaultMimeType` | `string?` | Default MIME type for the printer. |
| `DefaultNumberUp` | `uint?` | Default number of logical pages printed per physical page (N-up). |
| `DefaultPaperType` | `string?` | Default paper type for the printer. |
| `DefaultPriority` | `uint?` | Default priority for print jobs on the printer. |
| `Description` | `string?` | Description of the printer. |
| `DetectedErrorState` | [`PrinterErrorState?`](PrinterErrorState.md) | Error that the printer reports. |
| `DeviceId` | `string?` | Unique identifier of the printer. |
| `Direct` | `bool?` | Whether the printer is directly connected to the computer. |
| `DoCompleteFirst` | `bool?` | Whether the spooler favors jobs that have completed spooling. |
| `DriverName` | `string?` | Name of the printer driver. |
| `EnableBidi` | `bool?` | Whether bi-directional communication with the printer is enabled. |
| `EnableDevQueryPrint` | `bool?` | Whether the device query-based mechanism is enabled for printing. |
| `ErrorCleared` | `bool?` | Whether the error reported in LastErrorCode has been cleared. |
| `ErrorDescription` | `string?` | Free-form string providing information about the last error. |
| `ErrorInformation` | `string[]?` | Array of additional error information. |
| `ExtendedDetectedErrorState` | [`ExtendedPrinterErrorState?`](ExtendedPrinterErrorState.md) | Error that the printer reports, with more values than `DetectedErrorState`. |
| `ExtendedPrinterStatus` | [`PrinterStatus?`](PrinterStatus.md) | What the printer is doing, with more values than `PrinterStatus`. |
| `Hidden` | `bool?` | Whether the printer is hidden from network users. |
| `HorizontalResolution` | `uint?` | Horizontal resolution of the printer in pixels per inch. |
| `InstallDate` | `DateTime?` | Date and time the printer was installed. |
| `JobCountSinceLastReset` | `uint?` | Number of print jobs since the printer was last reset. |
| `KeepPrintedJobs` | `bool?` | Whether the printer retains completed print jobs in the queue. |
| `LanguagesSupported` | `ushort[]?` | Array of printer languages or document formats supported. |
| `LastErrorCode` | `uint?` | Last error code reported by the logical device. |
| `Local` | `bool?` | Whether the printer is a local (true) or network (false) printer. |
| `Location` | `string?` | Physical location of the printer. |
| `MarkingTechnology` | `ushort?` | How the printer prints, as a number of the CIM schema (e.g. 4 = laser, 12 = inkjet, 17 = thermal). |
| `MaxCopies` | `uint?` | Maximum number of copies the printer can produce per job. |
| `MaxNumberUp` | `uint?` | Maximum number of logical pages per physical page (N-up). |
| `MaxSizeSupported` | `ulong?` | Maximum size of a print job the printer can accept, in bytes. |
| `MimeTypesSupported` | `string[]?` | Array of MIME types supported by the printer. |
| `Name` | `string?` | Name of the printer. |
| `NaturalLanguagesSupported` | `string[]?` | Array of natural languages supported by the printer. |
| `Network` | `bool?` | Whether the printer is a network printer. |
| `PaperSizesSupported` | `ushort[]?` | Paper sizes that the printer supports, as numbers of the CIM schema (e.g. 7 = Letter, 8 = Legal, 22 = A4). |
| `PaperTypesAvailable` | `string[]?` | Array of paper types available on the printer. |
| `Parameters` | `string?` | Optional printer parameters. |
| `PnpDeviceId` | `string?` | Windows Plug and Play device identifier. |
| `PortName` | `string?` | Port name used for the printer. |
| `PowerManagementCapabilities` | [`PowerManagementCapability[]?`](PowerManagementCapability.md) | What the device can do to save power. |
| `PowerManagementSupported` | `bool?` | Whether the device supports power management. |
| `PrinterPaperNames` | `string[]?` | Array of paper names the printer supports. |
| `PrinterState` | `uint?` | Current state of the printer. |
| `PrinterStatus` | [`PrinterStatus?`](PrinterStatus.md) | What the printer is doing. |
| `PrintJobDataType` | `string?` | Default data type used by the print provider. |
| `PrintProcessor` | `string?` | Name of the print processor. |
| `Priority` | `uint?` | Priority for the print queue (1 = Lowest, 99 = Highest). |
| `Published` | `bool?` | Whether the printer is published in Active Directory. |
| `Queued` | `bool?` | Whether the printer accepts only queued print jobs. |
| `RawOnly` | `bool?` | Whether the printer sends data as raw bytes only. |
| `SeparatorFile` | `string?` | Name of the separator page file. |
| `ServerName` | `string?` | Name of the server where the printer is shared. |
| `Shared` | `bool?` | Whether the printer is shared. |
| `ShareName` | `string?` | Share name of the printer. |
| `SpoolEnabled` | `bool?` | Whether spooling is enabled for the printer. |
| `StartTime` | `string?` | Earliest time the printer is available, as a WMI datetime string that holds only a time of day. |
| `Status` | `string?` | Current status of the printer. |
| `StatusInfo` | [`StatusInfo?`](StatusInfo.md) | Whether the logical device is enabled. |
| `SystemCreationClassName` | `string?` | Scoping system's CreationClassName. |
| `SystemName` | `string?` | Name of the scoping system. |
| `TimeOfLastReset` | `DateTime?` | Date and time the printer was last reset. |
| `UntilTime` | `string?` | Latest time the printer is available, as a WMI datetime string that holds only a time of day. |
| `VerticalResolution` | `uint?` | Vertical resolution of the printer in pixels per inch. |
| `WorkOffline` | `bool?` | Whether the printer can work offline. |

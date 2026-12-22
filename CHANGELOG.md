# Changelog

Earlier versions are described in the [GitHub releases](https://github.com/corderro-artz/akira/releases).

## Unreleased

### Breaking changes

- `MachineSnapshotOptions.IncludeEnvironmentValues` is `false` by default, because the values often contain secrets. The `includeValues` parameter of `EnvironmentSnapshotProvider` is too.
- `VideoControllerSnapshot.AdapterRAM` is `ulong?` instead of `uint?`, so it can hold more than 4 GB.
- Classes that implement `IMachineSnapshotCollector` must add `PollAsync`. Those derived from `MachineSnapshotCollectorBase` have it already.
- `IWmiQueryExecutor` has one `Query` method, with an optional cancellation token. Classes that implement it must add the parameter.
- Classes that implement `ILinuxSystem` must add `ReadUserText`.

### Added

- `IMachineSnapshotCollector.PollAsync`, to collect a snapshot at a regular interval.
- `MachineSnapshotOptions.Types` and `SnapshotTypes`, to choose which snapshot types to collect, one by one or by category. The default is every type, as before.

### Changed

- With `RequestElevation`, `CollectAsync` does not ask the user if none of the selected types needs administrator or root rights.
- On Linux, the PCI ID database is read once for each device instead of at every snapshot.
- On macOS, the operating system snapshot counts the processes without reading the details of each one, and the sensors are listed only once.

### Fixed

- On Windows, `ProcessorSnapshot.LoadPercentage` was often far too high, because WMI reports it that way. It is now the measured average of about a second. On machines with several processors, it is the average of all of them.
- On Linux and macOS, a user could stop a snapshot from finishing, or use up its memory, with a startup entry that is a pipe or a link to a device. Such files are now skipped, and so are those larger than 1 MB.
- `VideoControllerSnapshot.AdapterRAM` was never more than 4 GB. On Windows, where WMI has this limit, it now comes from the graphics driver. It is `null` if the driver does not store it and WMI only reports the limit.
- On Linux and macOS, a time zone change did not appear in snapshots until the application restarted.
- Cancelling a collection did not end it while a read was blocked.
- If the elevated helper failed to read a type, its error replaced the result that is available without elevation.

## 0.4.0-alpha

### Breaking changes

- `ThermalZoneTemperatureSnapshot.ActiveTripPoint` is `uint[]?` instead of `uint?`.
- `BIOSSnapshot.ReleaseDate` is `DateOnly?` instead of `string?`.
- `PrinterSnapshot.TimeOfLastReset` is `DateTime?` instead of `string?`.
- Providers throw `OperationCanceledException` when the token is cancelled, instead of returning a result.
- `MachineSnapshot.Domain` is the machine's domain or workgroup instead of the current user's domain. It is `null` if it could not be read.

### Added

- `Vaporsoft.Akira.Linux`, with all 26 providers and a collector. It reads `/proc`, `/sys` and `/etc` directly and supports Native AOT.
- `Vaporsoft.Akira.MacOS`, with all 26 providers and a collector, for Intel and Apple silicon. It calls the system libraries directly and supports Native AOT.
- `MachineSnapshotOptions.RequestElevation`, to ask the user for administrator or root rights. A separate helper process uses them to read protected values.
- `MachineSnapshotCollectorBase` and `MachineSnapshotProviders`, shared by the collectors of all platforms.
- Optional `warnings` for `SnapshotResult<T>.Ok`, and `error` and `durationMs` for `Unsupported`.
- `IMachineSnapshotCollector`, implemented by each platform package.
- `MachineSnapshotOptions`, to leave out environment variable values or include process command lines.
- 17 properties on the battery, computer system, logical disk, network adapter configuration, printer, process and volume snapshots.
- A cancellable `IWmiQueryExecutor.Query` overload.

### Fixed

- Thermal zone collection failed on machines that report active trip points.
- One value that could not be converted discarded the whole result. It is now left `null` and reported in `Warnings`, with `IsPartial` set.
- `IsSupported` was `true` when WMI did not have the class.

### Changed

- `Vaporsoft.Akira.Windows` is no longer marked as compatible with Native AOT. It never worked there, because `System.Management` needs built-in COM.
- `System.Management` is updated to 10.0.16.

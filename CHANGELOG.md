# Changelog

Earlier versions are described in the [GitHub releases](https://github.com/vaporsoft-dev/akira/releases).

## 1.0.0-beta.4

- Display snapshots independently enumerate monitor targets. The additive topology fields distinguish an active pixel mode, desktop dimensions, preferred mode, nominal refresh rate, and optional adapter association. The legacy dimension fields remain readable.
- Windows uses read-only QueryDisplayConfig on the actual desktop; an unavailable native topology is a partial WMI fallback, not confirmed current modes.
- Linux uses read-only libdrm scanout timing when available; sysfs advertised resolutions are not evidence of active or preferred modes. macOS reads per-display CoreGraphics modes and bounds without a fixed display count cap.
- Physical processor package identity is explicit where evidenced; an unknown topology or multi-package macOS global totals are not divided into guessed package statistics. Windows CPU load is unavailable when the GetSystemTimes source cannot cover all processor groups.
- Linux volumes preserve observed mount aliases without duplicating filesystem capacity. Unexpected multiple WMI singleton rows warn rather than silently claiming complete evidence.
- The packages name the repository's new home, `vaporsoft-dev/akira`, and new versions go to that organization's feed on GitHub Packages. Nothing changes on NuGet.org.

## 1.0.0-beta.3

- Linux and macOS now report system-wide processor load. Each read samples the counters over about 200 milliseconds, as on Windows.
- CI checks the version format on every build and verifies the release tag against the package version.

## 1.0.0-beta.2

### Breaking changes

This version settles the names and units before 1.0. The compiler finds every change except those to JSON and to sizes.

- **Collectors and providers** take only what you want to change. `new MachineSnapshotCollector()` is enough, and the options come first: `new MachineSnapshotCollector(options)` instead of `new MachineSnapshotCollector(new WmiQueryExecutor(), options)`. The other parameters are for tests.
- **Names follow the .NET guidelines.** For example, `DeviceID` is now `DeviceId`, `MACAddress` is `MacAddress`, `DHCPEnabled` is `DhcpEnabled` and `AdapterRAM` is `AdapterRam`. 80 names changed, only in their capital letters and underscores.
- **Types are renamed**, together with their providers: `BIOSSnapshot` to `BiosSnapshot`, `EnvironmentSnapshot` to `EnvironmentVariableSnapshot`, and `ThermalZoneTemperatureSnapshot` to `ThermalZoneSnapshot`. In `MachineSnapshot`, `SnapshotTypes` and `MachineSnapshotProviders`, `BIOS` is now `Bios`.
- **JSON written by an earlier version** has other names for 32 properties, which are listed below, and other units for some sizes. Do not read it with this version.
- **Sizes are always in bytes.** These were in kilobytes: `L2CacheSize` and `L3CacheSize` of a processor, `MaxMediaSize` of a disk drive, `MaxSizeSupported` of a printer, `DmaBufferSize` of a sound device, the working set and page file sizes of a process, and all memory sizes of the operating system.
- **Codes are enums** instead of numbers, such as `PrinterStatus` and `BatteryStatus`. This affects 98 properties. JSON still contains the numbers, and a code without a name keeps its number.
- `Vaporsoft.Akira.Windows` targets `net10.0` instead of `net10.0-windows`, so one application can use the packages of all platforms.
- For your own WMI providers, `Map` receives a `WmiRow` instead of a dictionary, and its methods replace `WmiValueConverter`: `row.GetString("Name")` instead of `WmiValueConverter.AsString(properties.GetValueOrDefault("Name"))`.
- For your own collectors, `ProtectedTypes` replaces `CreateProtectedProviders`, and `MachineSnapshotProviders.Select` is gone.

<details>
<summary>Changed JSON names</summary>

| Before | Now |
| --- | --- |
| `primaryBIOS` | `primaryBios` |
| `smbiosbiosVersion` | `smbiosBiosVersion` |
| `softwareElementID` | `softwareElementId` |
| `deviceID` | `deviceId` |
| `pnpDeviceID` | `pnpDeviceId` |
| `bootROMSupported` | `bootRomSupported` |
| `chassisSKUNumber` | `chassisSkuNumber` |
| `systemSKUNumber` | `systemSkuNumber` |
| `arpUseEtherSNAP` | `arpUseEtherSnap` |
| `defaultTOS` | `defaultTos` |
| `defaultTTL` | `defaultTtl` |
| `dnsEnabledForWINSResolution` | `dnsEnabledForWinsResolution` |
| `domainDNSRegistrationEnabled` | `domainDnsRegistrationEnabled` |
| `fullDNSRegistrationEnabled` | `fullDnsRegistrationEnabled` |
| `ipSecPermitTCPPorts` | `ipSecPermitTcpPorts` |
| `ipSecPermitUDPPorts` | `ipSecPermitUdpPorts` |
| `pmtubhDetectEnabled` | `pmtuBHDetectEnabled` |
| `settingID` | `settingId` |
| `tcpUseRFC1122UrgentPointer` | `tcpUseRfc1122UrgentPointer` |
| `winsScopeID` | `winsScopeId` |
| `netConnectionID` | `netConnectionId` |
| `dataExecutionPrevention_Available` | `dataExecutionPreventionAvailable` |
| `dataExecutionPrevention_32BitApplications` | `dataExecutionPrevention32BitApplications` |
| `dataExecutionPrevention_Drivers` | `dataExecutionPreventionDrivers` |
| `dataExecutionPrevention_SupportPolicy` | `dataExecutionPreventionSupportPolicy` |
| `operatingSystemSKU` | `operatingSystemSku` |
| `plusProductID` | `plusProductId` |
| `enableBIDI` | `enableBidi` |
| `mpU401Address` | `mpu401Address` |
| `userSID` | `userSid` |
| `adapterDACType` | `adapterDacType` |
| `adapterRAM` | `adapterRam` |

</details>

### Added

- `MachineSnapshot.ToJson` and `MachineSnapshot.FromJson`.
- After a check of `Success`, the compiler knows that `Data` is not null, so it needs no `!`.
- A [manual](https://www.vaporsoft.dev/akira/docs/) with a guide and a reference of every type, for users and contributors.

### Changed

- On Windows, a complete snapshot takes less than half the time: 0.45 instead of 1.2 seconds on a computer with 32 cores, and 0.8 instead of 1.5 seconds with 2 cores. `Processors` takes 0.2 instead of 1.1 seconds, and `OperatingSystem` 0.02 instead of 0.4 seconds.
- On Linux, a snapshot allocates half as much memory.

### Fixed

- The documentation of several codes was wrong. For example, `PrinterStatus` 3 is idle, and not 0.
- The documentation gave the speed of memory modules in nanoseconds and MHz. Both are in MT/s.

## 1.0.0-beta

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

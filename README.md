[![Vaporsoft](https://raw.githubusercontent.com/corderro-artz/akira/main/icons/vaporsoft-logo.svg)](https://www.vaporsoft.dev)
[![Akira](https://raw.githubusercontent.com/corderro-artz/akira/main/icons/akira-icon.svg)](https://github.com/corderro-artz/akira)

# Akira

**A cross-platform .NET system state snapshot library.**

Akira captures a complete, point-in-time snapshot of a machine's hardware and software state and returns it as a single, serializable .NET object. Every property is strongly typed, every DTO is immutable, and JSON serialization is source-generated, so the core library and the Linux and macOS providers work with [Native AOT](#native-aot). Use it for fleet inventory, diagnostics dashboards, change detection, compliance auditing, or anywhere you need a structured view of what a machine looks like right now.

[![CI](https://github.com/corderro-artz/akira/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/corderro-artz/akira/actions/workflows/ci.yml)

[![Release](https://img.shields.io/github/v/release/corderro-artz/akira?include_prereleases&label=release)](https://github.com/corderro-artz/akira/releases)
[![License](https://img.shields.io/github/license/corderro-artz/akira)](https://github.com/corderro-artz/akira/blob/main/LICENSE)
[![NuGet](https://img.shields.io/nuget/vpre/Vaporsoft.Akira?label=nuget)](https://www.nuget.org/packages/Vaporsoft.Akira)

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512bd4)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/platform-windows%20%7C%20linux%20%7C%20macOS-lightgrey)](https://github.com/corderro-artz/akira)

## Table of Contents

- [Overview](#overview)
- [Requirements](#requirements)
- [Installation](#installation)
- [Quick Start](#quick-start)
- [Native AOT](#native-aot)
- [Architecture](#architecture)
- [Snapshot Classes](#snapshot-classes)
- [Windows Providers](#windows-providers)
- [Linux Providers](#linux-providers)
- [macOS Providers](#macos-providers)
- [API Reference](#api-reference)
- [Development](#development)
- [Deployment](#deployment)
- [Links](#links)
- [Contributing](#contributing)

## Overview

Akira provides 26 snapshot types covering BIOS, CPU, GPU, disks, memory, network adapters, services, processes, and more — totaling over 950 strongly-typed properties with full nullable annotations. Platform-specific providers implement a shared `ISnapshotProvider<T>` interface, and a single `MachineSnapshotCollector` aggregates everything into one envelope object with machine identification and collection metadata.

### Capabilities

| Capability | Details |
| --- | --- |
| 26 snapshot types | BIOS, CPU, GPU, disks, memory, network, services, processes, and more |
| 950+ properties | Modeled on the Win32/WMI class definitions |
| Immutable DTOs | Every property is `{ get; init; }` with full nullable annotations |
| `MachineSnapshot` | One envelope object that bundles everything with metadata and timing |
| `SnapshotResult<T>` | Typed result wrapper with `Ok` / `Fail` / `Unsupported` factory methods |
| Native AOT | Supported by the core library and the Linux and macOS providers, but not by the Windows providers. See [Native AOT](#native-aot) |
| Selection and polling | Collect all types, a category or single types, once or at an interval |
| Multi-platform | Core DTOs are platform-agnostic; providers are shipped per-platform |

## Requirements

| Requirement | Version | Notes |
| --- | --- | --- |
| .NET | 10.0 or later | SDK and runtime |
| Windows TFM | `net10.0-windows` | Required for `Vaporsoft.Akira.Windows` (WMI / `System.Management`) |
| System.Management | 10.0.16 | Included transitively by the Windows package |

> `Vaporsoft.Akira` has no dependencies. `Vaporsoft.Akira.Linux` and `Vaporsoft.Akira.MacOS` depend only on it.

## Installation

```bash
# Core library (DTOs, interfaces, JSON serialization)
dotnet add package Vaporsoft.Akira --prerelease

# Windows providers (WMI-based)
dotnet add package Vaporsoft.Akira.Windows --prerelease

# Linux providers (/proc and /sys)
dotnet add package Vaporsoft.Akira.Linux --prerelease

# macOS providers (IOKit and sysctl)
dotnet add package Vaporsoft.Akira.MacOS --prerelease
```

## Quick Start

```csharp
using Vaporsoft.Akira;
using Vaporsoft.Akira.Windows;

// Create a WMI executor (the default implementation talks to real WMI)
var wmi = new WmiQueryExecutor();

// Collect a single snapshot
var cpuProvider = new ProcessorSnapshotProvider(wmi);
SnapshotResult<ProcessorSnapshot[]> result = await cpuProvider.GetSnapshotAsync();

if (result.Success)
{
    foreach (var cpu in result.Data!)
        Console.WriteLine($"{cpu.Name} — {cpu.NumberOfCores} cores @ {cpu.MaxClockSpeed} MHz");
}
```

On Linux, use `Vaporsoft.Akira.Linux` and pass a `LinuxSystem` instead of the `WmiQueryExecutor`. The providers and the collector have the same names:

```csharp
using Vaporsoft.Akira;
using Vaporsoft.Akira.Linux;

MachineSnapshot snapshot = await new MachineSnapshotCollector(new LinuxSystem()).CollectAsync();
```

On macOS, use `Vaporsoft.Akira.MacOS` and a `MacOSSystem` in the same way.

### Serialize to JSON (AOT-safe)

```csharp
using System.Text.Json;

string json = JsonSerializer.Serialize(
    result,
    AkiraJsonContext.Default.SnapshotResultProcessorSnapshotArray);
```

### Collect a complete MachineSnapshot

```csharp
var collector = new MachineSnapshotCollector(new WmiQueryExecutor());
MachineSnapshot snapshot = await collector.CollectAsync();

string json = JsonSerializer.Serialize(snapshot, AkiraJsonContext.Default.MachineSnapshot);
```

By default, `CollectAsync` runs all 26 providers. It populates the metadata fields (machine name, OS, runtime, version) automatically.

### Ask for elevated rights

Some values need administrator or root rights, such as serial numbers and memory modules on Linux, and the path of other users' processes. Akira can ask the user for them:

```csharp
var collector = new MachineSnapshotCollector(
    new LinuxSystem(), new MachineSnapshotOptions { RequestElevation = true });

// Must come first: the application is started a second time as the elevated helper.
if (await collector.TryRunHelperAsync())
    return;

MachineSnapshot snapshot = await collector.CollectAsync();
```

Your application keeps the rights of the user. Only the short-lived helper is elevated. It reads the protected values, sends them back, and exits. If the user declines, those values are `null`.

| Platform | How the user is asked |
| --- | --- |
| Windows | User Account Control |
| Linux and macOS, in a terminal | `sudo` |
| Linux, on a desktop | `pkexec`, from polkit |
| macOS, without a terminal | The password dialog of the system |
| No terminal or desktop, such as a service | Not asked. Run the application as administrator or root instead |

### Control sensitive values

Environment variables and command lines often contain passwords or tokens. By default, a snapshot contains the names of environment variables without their values, and processes without their command lines. Use `MachineSnapshotOptions` to include either one:

```csharp
var collector = new MachineSnapshotCollector(new WmiQueryExecutor(), new MachineSnapshotOptions
{
    IncludeEnvironmentValues   = true,
    IncludeProcessCommandLines = true,
});
```

### Choose what to collect

Set `Types` to collect only some snapshot types. The others are not read, and are `null` in the snapshot. Combine types and categories with `|`:

```csharp
var collector = new MachineSnapshotCollector(new WmiQueryExecutor(), new MachineSnapshotOptions
{
    Types = SnapshotTypes.Storage | SnapshotTypes.Processors,
});
MachineSnapshot snapshot = await collector.CollectAsync();
```

Each type has the name of its `MachineSnapshot` property and is in one category:

| Category | Types |
| --- | --- |
| `Hardware` | `BIOS`, `BaseBoard`, `ComputerSystem`, `ComputerSystemProduct`, `PhysicalMemory`, `Processors`, `VideoControllers` |
| `Sensors` | `Batteries`, `Fans`, `ThermalZones` |
| `Storage` | `DiskDrives`, `DiskPartitions`, `LogicalDisks`, `Volumes` |
| `Network` | `NetworkAdapters`, `NetworkAdapterConfigurations` |
| `Peripherals` | `DesktopMonitors`, `Printers`, `SoundDevices` |
| `System` | `EnvironmentVariables`, `OperatingSystem`, `TimeZone`, `UserAccounts` |
| `Software` | `Processes`, `Services`, `StartupCommands` |

The default is `SnapshotTypes.All`. `MachineSnapshot.Domain` comes from `ComputerSystem`, so it is `null` if that type is not selected.

### Poll at an interval

`PollAsync` collects a snapshot at once, and then one at every interval:

```csharp
var collector = new MachineSnapshotCollector(new WmiQueryExecutor(), new MachineSnapshotOptions
{
    Types = SnapshotTypes.Processes,
});

await foreach (MachineSnapshot snapshot in collector.PollAsync(TimeSpan.FromSeconds(2), cancellationToken))
{
    if (snapshot.Processes is { Success: true } processes)
        Console.WriteLine($"{processes.CollectedAtUtc:T}  {processes.Data!.Length} processes");
}
```

To poll types at different intervals, use one collector for each and run the loops side by side:

```csharp
var wmi = new WmiQueryExecutor();
await Task.WhenAll(
    Poll(SnapshotTypes.Processes, TimeSpan.FromSeconds(2)),
    Poll(SnapshotTypes.Storage | SnapshotTypes.Network, TimeSpan.FromMinutes(1)));

async Task Poll(SnapshotTypes types, TimeSpan interval)
{
    var collector = new MachineSnapshotCollector(wmi, new MachineSnapshotOptions { Types = types });
    await foreach (var snapshot in collector.PollAsync(interval, cancellationToken))
        Handle(snapshot); // Your code. Different polls can call it at the same time.
}
```

- **Select only what you need.** A complete snapshot is much slower than most single types. On Windows, `Processors` alone takes about a second, because WMI measures the CPU load for that long.
- **Snapshots of one poll never overlap.** If one takes longer than the interval, the missed ticks become one, and the next snapshot starts at once.
- **Errors do not end the poll.** A failed or unsupported type is reported in its `SnapshotResult<T>`, as with `CollectAsync`.
- **Cancelling** the token throws `OperationCanceledException`. Leaving the loop with `break` ends the poll without an exception. A read that is blocked at that moment ends later, in the background.
- **The caller is not blocked.** Collection runs on other threads, so a user interface can consume the poll.
- **Time zone changes** appear in the next snapshot. The `DateTime` values stay in the local time of the application, which .NET updates only after `TimeZoneInfo.ClearCachedData()`.
- **Elevated rights** cannot be requested while polling, because every snapshot would ask the user again. `PollAsync` throws `InvalidOperationException` if `RequestElevation` is set, unless the application already runs as administrator or root.

## Native AOT

| Package | Native AOT | Why |
| --- | --- | --- |
| `Vaporsoft.Akira` | Yes | The snapshot objects, interfaces and JSON serialization use no runtime reflection or code generation |
| `Vaporsoft.Akira.Linux` | Yes | Reads files in managed code |
| `Vaporsoft.Akira.MacOS` | Yes | Calls the system libraries through source-generated P/Invoke |
| `Vaporsoft.Akira.Windows` | No | `System.Management` needs built-in COM, which Native AOT does not have |

A Native AOT application on Windows can still use `Vaporsoft.Akira` to read and write snapshots that another process collected.

## Architecture

```text
akira/
├── src/
│   ├── Akira/                  Core DTOs, interfaces, JSON context  (net10.0)
│   ├── Akira.Windows/          WMI-based providers                  (net10.0-windows)
│   ├── Akira.Linux/            procfs / sysfs providers             (net10.0)
│   ├── Akira.MacOS/            IOKit / sysctl providers             (net10.0)
│   └── Shared/                 Source files used by both Linux and macOS
├── tests/
│   ├── Akira.Tests/            Core DTO and serialization tests
│   ├── Akira.Tests.Linux/      Linux provider tests
│   ├── Akira.Tests.MacOS/      macOS provider tests
│   └── Akira.Tests.Windows/    Windows provider tests
└── akira.slnx
```

### Data Flow

![Akira data flow: an application calls ISnapshotProvider.GetSnapshotAsync(), which fans out to the Windows, Linux and macOS providers and their native APIs, then converges on SnapshotResult, MachineSnapshot and AkiraJsonContext.](https://raw.githubusercontent.com/corderro-artz/akira/main/docs/diagrams/data-flow-dark.svg)

Source: [docs/diagrams/data-flow.mmd](https://github.com/corderro-artz/akira/blob/main/docs/diagrams/data-flow.mmd)

Each platform package ships providers that implement `ISnapshotProvider<T>` using native OS APIs. The core `Vaporsoft.Akira` package contains only the DTOs, the interface, `SnapshotResult<T>`, and the AOT-safe JSON serialization context — it has **zero dependencies**.

### Provider Pattern

Every provider follows the same shape:

```csharp
// Singleton (one instance per machine, e.g. BIOS)
public class BIOSSnapshotProvider : WmiSnapshotProvider<BIOSSnapshot> { ... }

// Collection (multiple instances, e.g. disks, adapters)
public class DiskDriveSnapshotProvider : WmiCollectionSnapshotProvider<DiskDriveSnapshot> { ... }
```

Both base classes accept an `IWmiQueryExecutor`, making every provider fully unit-testable without touching real WMI. For the same reason, the Linux providers accept an `ILinuxSystem`, and the macOS providers an `IMacOSSystem`.

## Snapshot Classes

Every snapshot DTO and the native data source used on each platform.

| Snapshot Class | Windows (WMI) | Linux | macOS |
| --- | --- | --- | --- |
| `BaseBoardSnapshot` | `Win32_BaseBoard` | `/sys/class/dmi/id` | `IOPlatformExpertDevice` |
| `BatterySnapshot` | `Win32_Battery` | `/sys/class/power_supply` | `AppleSmartBattery` |
| `BIOSSnapshot` | `Win32_BIOS` | `/sys/class/dmi/id` | Device tree |
| `ComputerSystemSnapshot` | `Win32_ComputerSystem` | `/sys/class/dmi/id`, `/proc/cpuinfo`, `/proc/meminfo` | `IOPlatformExpertDevice`, `sysctl` |
| `ComputerSystemProductSnapshot` | `Win32_ComputerSystemProduct` | `/sys/class/dmi/id` | `IOPlatformExpertDevice` |
| `DesktopMonitorSnapshot` | `Win32_DesktopMonitor` | `/sys/class/drm` (EDID) | CoreGraphics, `IOMobileFramebuffer`, `IODisplay` |
| `DiskDriveSnapshot` | `Win32_DiskDrive` | `/sys/block`, `/run/udev/data` | `IOMedia` |
| `DiskPartitionSnapshot` | `Win32_DiskPartition` | `/sys/block`, `/run/udev/data` | `IOMedia` |
| `EnvironmentSnapshot` | `Win32_Environment` | `/proc/self/environ` | Variables of the process |
| `FanSnapshot` | `Win32_Fan` | `/sys/class/hwmon` | `AppleSMC` |
| `LogicalDiskSnapshot` | `Win32_LogicalDisk` | `/proc/self/mounts`, `/dev/disk` | `getfsstat` |
| `NetworkAdapterSnapshot` | `Win32_NetworkAdapter` | `/sys/class/net` | `getifaddrs`, SystemConfiguration, `IONetworkInterface` |
| `NetworkAdapterConfigurationSnapshot` | `Win32_NetworkAdapterConfiguration` | `/sys/class/net`, `/proc/net`, `resolv.conf` | `getifaddrs`, `resolv.conf` |
| `OperatingSystemSnapshot` | `Win32_OperatingSystem` | `/etc/os-release`, `/proc` | `SystemVersion.plist`, `sysctl` |
| `PhysicalMemorySnapshot` | `Win32_PhysicalMemory` | `/sys/firmware/dmi/tables/DMI` | `AppleSMBIOS` (Intel) |
| `PrinterSnapshot` | `Win32_Printer` | `/etc/cups/printers.conf` | `/etc/cups/printers.conf` |
| `ProcessSnapshot` | `Win32_Process` | `/proc/[pid]` | `sysctl kern.proc`, `libproc` |
| `ProcessorSnapshot` | `Win32_Processor` | `/proc/cpuinfo`, `/sys/devices/system/cpu` | `sysctl hw`, `machdep.cpu` |
| `ServiceSnapshot` | `Win32_Service` | systemd unit files, `/sys/fs/cgroup` | `LaunchDaemons` property lists |
| `SoundDeviceSnapshot` | `Win32_SoundDevice` | `/proc/asound/cards` | CoreAudio |
| `StartupCommandSnapshot` | `Win32_StartupCommand` | `/etc/xdg/autostart`, `.config/autostart` of each user | `/Library/LaunchAgents`, and those of each user |
| `ThermalZoneTemperatureSnapshot` | `MSAcpi_ThermalZoneTemperature` | `/sys/class/thermal` | `AppleSMC` |
| `TimeZoneSnapshot` | `Win32_TimeZone` | `/etc/localtime` | `/etc/localtime` |
| `UserAccountSnapshot` | `Win32_UserAccount` | `/etc/passwd` | `getpwent` |
| `VideoControllerSnapshot` | `Win32_VideoController`, driver registry key | `/sys/class/drm`, `pci.ids` | `IOAccelerator` |
| `VolumeSnapshot` | `Win32_Volume` | `/dev/disk`, `/proc/self/mounts` | `getfsstat`, `IOMedia` |

## Windows Providers

All 26 Windows providers use WMI via `System.Management`. Most query `root\CIMV2`; thermal zones query `root\WMI`.

| Provider | WMI Class | Type |
| --- | --- | --- |
| `BaseBoardSnapshotProvider` | `Win32_BaseBoard` | Singleton |
| `BIOSSnapshotProvider` | `Win32_BIOS` | Singleton |
| `ComputerSystemSnapshotProvider` | `Win32_ComputerSystem` | Singleton |
| `ComputerSystemProductSnapshotProvider` | `Win32_ComputerSystemProduct` | Singleton |
| `OperatingSystemSnapshotProvider` | `Win32_OperatingSystem` | Singleton |
| `TimeZoneSnapshotProvider` | `Win32_TimeZone` | Singleton |
| `BatterySnapshotProvider` | `Win32_Battery` | Collection |
| `DesktopMonitorSnapshotProvider` | `Win32_DesktopMonitor` | Collection |
| `DiskDriveSnapshotProvider` | `Win32_DiskDrive` | Collection |
| `DiskPartitionSnapshotProvider` | `Win32_DiskPartition` | Collection |
| `EnvironmentSnapshotProvider` | `Win32_Environment` | Collection |
| `FanSnapshotProvider` | `Win32_Fan` | Collection |
| `LogicalDiskSnapshotProvider` | `Win32_LogicalDisk` | Collection |
| `NetworkAdapterSnapshotProvider` | `Win32_NetworkAdapter` | Collection |
| `NetworkAdapterConfigurationSnapshotProvider` | `Win32_NetworkAdapterConfiguration` | Collection |
| `PhysicalMemorySnapshotProvider` | `Win32_PhysicalMemory` | Collection |
| `PrinterSnapshotProvider` | `Win32_Printer` | Collection |
| `ProcessorSnapshotProvider` | `Win32_Processor` | Collection |
| `ProcessSnapshotProvider` | `Win32_Process` | Collection |
| `ServiceSnapshotProvider` | `Win32_Service` | Collection |
| `SoundDeviceSnapshotProvider` | `Win32_SoundDevice` | Collection |
| `StartupCommandSnapshotProvider` | `Win32_StartupCommand` | Collection |
| `ThermalZoneTemperatureSnapshotProvider` | `MSAcpi_ThermalZoneTemperature` | Collection |
| `UserAccountSnapshotProvider` | `Win32_UserAccount` | Collection |
| `VideoControllerSnapshotProvider` | `Win32_VideoController` | Collection |
| `VolumeSnapshotProvider` | `Win32_Volume` | Collection |

## Linux Providers

The 26 Linux providers have the same names as the Windows ones. They read the files listed under [Snapshot Classes](#snapshot-classes) and never run other programs.

- **Units and codes** are the same as on Windows. For example, `DriveType` is `3` for a local disk. Properties with no Linux equivalent are `null`.
- **Root** is needed for serial numbers, memory modules, printers, and the handle count, I/O and executable path of other users' processes. Without it, those values are `null`, and `Warnings` or `Error` gives the reason. See [Ask for elevated rights](#ask-for-elevated-rights).
- **Missing sources** set `IsSupported` to `false`. Virtual machines and containers often have no firmware tables, and services need systemd.
- **Startup commands** are listed for all users. Without root, only for the current one.
- **Network shares** are listed without their size, because asking a server that does not respond would block.

## macOS Providers

The 26 macOS providers have the same names as the Windows ones. They read the sources listed under [Snapshot Classes](#snapshot-classes) through the system libraries, on Intel and Apple silicon, and never run other programs.

- **Units and codes** are the same as on Windows. Properties with no macOS equivalent are `null`.
- **Root** is needed for printers, and for the command line, memory, times and open files of other users' processes. See [Ask for elevated rights](#ask-for-elevated-rights).
- **Memory modules** are listed only on Intel. Apple silicon has none: its memory is part of the processor.
- **Fans and temperatures** come from the system management controller, which Apple does not document. Virtual machines often have none, which sets `IsSupported` to `false`.
- **Services** are the daemons of launchd. One counts as running if launchd has started a process with its program. `State` is `Unknown` if several services share that program.
- **Startup commands** are the launch agents in `/Library` and of each user. macOS has no public way to list the login items of other applications.

## API Reference

### `ISnapshotProvider<TSnapshot>`

```csharp
public interface ISnapshotProvider<TSnapshot>
{
    Task<SnapshotResult<TSnapshot>> GetSnapshotAsync(
        CancellationToken cancellationToken = default);
}
```

### `SnapshotResult<T>`

| Property | Type | Description |
| --- | --- | --- |
| `Data` | `T?` | The snapshot data, or `null` on failure |
| `Success` | `bool` | Whether collection succeeded |
| `IsSupported` | `bool` | Whether this type is supported on the current platform |
| `Error` | `string?` | Error message on failure |
| `Warnings` | `string[]?` | Non-fatal warnings, such as properties that could not be read |
| `Source` | `string?` | Provider identifier (e.g. `"WMI:Win32_Processor"`) |
| `CollectedAtUtc` | `DateTimeOffset` | UTC timestamp of collection |
| `DurationMs` | `double` | Collection duration in milliseconds |
| `IsPartial` | `bool` | Whether only partial data was returned |

Factory methods:

```csharp
SnapshotResult<T>.Ok(data, source, durationMs, warnings)
SnapshotResult<T>.Fail(source, error, durationMs)
SnapshotResult<T>.Unsupported(source, error, durationMs)
```

If a provider cannot read a property, it leaves it `null`, adds a warning, and sets `IsPartial`. If the machine does not have the WMI class or Linux files that a provider reads, `IsSupported` is `false`. Cancelling the token throws `OperationCanceledException`; every other error is returned in the result.

### `MachineSnapshot`

A sealed class that aggregates every `SnapshotResult<T>` into one serializable envelope with machine identification (`MachineName`, `DnsHostName`, `Domain`), OS info (`OsDescription`, `OsVersion`), and collection metadata (`CollectedAtUtc`, `AkiraVersion`).

### `IMachineSnapshotCollector`

```csharp
public interface IMachineSnapshotCollector
{
    Task<MachineSnapshot> CollectAsync(CancellationToken cancellationToken = default);
    IAsyncEnumerable<MachineSnapshot> PollAsync(
        TimeSpan interval, CancellationToken cancellationToken = default);
    Task<bool> TryRunHelperAsync(CancellationToken cancellationToken = default);
}
```

See [Poll at an interval](#poll-at-an-interval) for `PollAsync`. `TryRunHelperAsync` is needed only to [ask for elevated rights](#ask-for-elevated-rights).

### `MachineSnapshotCollector`

The `IMachineSnapshotCollector` in each platform package. It collects all 26 snapshots, or the [selected ones](#choose-what-to-collect), and metadata in a single `CollectAsync()` call, or repeatedly with `PollAsync()`. Accepts an `IWmiQueryExecutor` on Windows, an `ILinuxSystem` on Linux, or an `IMacOSSystem` on macOS, and optional `MachineSnapshotOptions`, and supports `CancellationToken`.

### `AkiraJsonContext`

Pre-configured `System.Text.Json` source-generated context with camelCase naming, indented output, and null-property omission. Includes serialization metadata for all 26 snapshot types and their `SnapshotResult<T>` wrappers.

```csharp
JsonSerializer.Serialize(snapshot, AkiraJsonContext.Default.MachineSnapshot);
JsonSerializer.Deserialize(json, AkiraJsonContext.Default.MachineSnapshot);
```

## Development

```bash
dotnet restore
dotnet build --configuration Release -warnaserror
dotnet test --configuration Release --logger trx --results-directory TestResults
```

## Deployment

- Trigger: creating a [GitHub Release](https://github.com/corderro-artz/akira/releases)
- Workflow: [CI](https://github.com/corderro-artz/akira/actions/workflows/ci.yml) — builds, tests, packs, and publishes on the `release` event
- Targets: [NuGet.org](https://www.nuget.org/packages/Vaporsoft.Akira) and [GitHub Packages](https://github.com/corderro-artz?tab=packages&repo_name=akira)

## Links

| Resource | URL |
| --- | --- |
| Repository | [github.com/corderro-artz/akira](https://github.com/corderro-artz/akira) |
| NuGet — Core | [nuget.org/packages/Vaporsoft.Akira](https://www.nuget.org/packages/Vaporsoft.Akira) |
| NuGet — Windows | [nuget.org/packages/Vaporsoft.Akira.Windows](https://www.nuget.org/packages/Vaporsoft.Akira.Windows) |
| NuGet — Linux | [nuget.org/packages/Vaporsoft.Akira.Linux](https://www.nuget.org/packages/Vaporsoft.Akira.Linux) |
| NuGet — macOS | [nuget.org/packages/Vaporsoft.Akira.MacOS](https://www.nuget.org/packages/Vaporsoft.Akira.MacOS) |
| GitHub Packages | [github.com/corderro-artz/akira/packages](https://github.com/corderro-artz?tab=packages&repo_name=akira) |
| Releases | [github.com/corderro-artz/akira/releases](https://github.com/corderro-artz/akira/releases) |
| Issues | [github.com/corderro-artz/akira/issues](https://github.com/corderro-artz/akira/issues) |
| CI / CD | [github.com/corderro-artz/akira/actions](https://github.com/corderro-artz/akira/actions) |
| Vaporsoft | [vaporsoft.dev](https://www.vaporsoft.dev) |

## Contributing

Contributions are welcome. See [CONTRIBUTING.md](https://github.com/corderro-artz/akira/blob/main/CONTRIBUTING.md) for how to build, test and submit a change.

---

Copyright © 2026 [Corderro Artz](https://github.com/corderro-artz) / [Vaporsoft](https://www.vaporsoft.dev).

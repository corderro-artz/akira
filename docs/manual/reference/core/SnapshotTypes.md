---
hide:
  - toc
---

# SnapshotTypes

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/SnapshotTypes.cs)

```csharp
public enum SnapshotTypes : long
```

Selects which parts of a [`MachineSnapshot`](MachineSnapshot.md) to collect. Combine types and categories with `|`. Each type is named after its [`MachineSnapshot`](MachineSnapshot.md) property and is in exactly one category.

## Values

| Value | Name | Meaning |
| --- | --- | --- |
| `0` | `None` | Nothing except the metadata of the snapshot. |
| `1` | `Bios` | Selects [`MachineSnapshot.Bios`](MachineSnapshot.md#properties). |
| `2` | `BaseBoard` | Selects [`MachineSnapshot.BaseBoard`](MachineSnapshot.md#properties). |
| `4` | `Batteries` | Selects [`MachineSnapshot.Batteries`](MachineSnapshot.md#properties). |
| `8` | `ComputerSystem` | Selects [`MachineSnapshot.ComputerSystem`](MachineSnapshot.md#properties). |
| `16` | `ComputerSystemProduct` | Selects [`MachineSnapshot.ComputerSystemProduct`](MachineSnapshot.md#properties). |
| `32` | `DesktopMonitors` | Selects [`MachineSnapshot.DesktopMonitors`](MachineSnapshot.md#properties). |
| `64` | `DiskDrives` | Selects [`MachineSnapshot.DiskDrives`](MachineSnapshot.md#properties). |
| `128` | `DiskPartitions` | Selects [`MachineSnapshot.DiskPartitions`](MachineSnapshot.md#properties). |
| `256` | `EnvironmentVariables` | Selects [`MachineSnapshot.EnvironmentVariables`](MachineSnapshot.md#properties). |
| `512` | `Fans` | Selects [`MachineSnapshot.Fans`](MachineSnapshot.md#properties). |
| `1024` | `LogicalDisks` | Selects [`MachineSnapshot.LogicalDisks`](MachineSnapshot.md#properties). |
| `2048` | `NetworkAdapters` | Selects [`MachineSnapshot.NetworkAdapters`](MachineSnapshot.md#properties). |
| `4096` | `NetworkAdapterConfigurations` | Selects [`MachineSnapshot.NetworkAdapterConfigurations`](MachineSnapshot.md#properties). |
| `8192` | `OperatingSystem` | Selects [`MachineSnapshot.OperatingSystem`](MachineSnapshot.md#properties). |
| `16384` | `PhysicalMemory` | Selects [`MachineSnapshot.PhysicalMemory`](MachineSnapshot.md#properties). |
| `32768` | `Printers` | Selects [`MachineSnapshot.Printers`](MachineSnapshot.md#properties). |
| `65536` | `Processors` | Selects [`MachineSnapshot.Processors`](MachineSnapshot.md#properties). |
| `131072` | `Processes` | Selects [`MachineSnapshot.Processes`](MachineSnapshot.md#properties). |
| `262144` | `Services` | Selects [`MachineSnapshot.Services`](MachineSnapshot.md#properties). |
| `524288` | `SoundDevices` | Selects [`MachineSnapshot.SoundDevices`](MachineSnapshot.md#properties). |
| `1048576` | `StartupCommands` | Selects [`MachineSnapshot.StartupCommands`](MachineSnapshot.md#properties). |
| `2097152` | `ThermalZones` | Selects [`MachineSnapshot.ThermalZones`](MachineSnapshot.md#properties). |
| `4194304` | `TimeZone` | Selects [`MachineSnapshot.TimeZone`](MachineSnapshot.md#properties). |
| `8388608` | `UserAccounts` | Selects [`MachineSnapshot.UserAccounts`](MachineSnapshot.md#properties). |
| `16777216` | `VideoControllers` | Selects [`MachineSnapshot.VideoControllers`](MachineSnapshot.md#properties). |
| `33554432` | `Volumes` | Selects [`MachineSnapshot.Volumes`](MachineSnapshot.md#properties). |
| `Bios \| BaseBoard \| ComputerSystem \| ComputerSystemProduct \| PhysicalMemory \| Processors \| VideoControllers` | `Hardware` | The parts and the firmware of the machine. |
| `Batteries \| Fans \| ThermalZones` | `Sensors` | Batteries, fans and temperatures. |
| `DiskDrives \| DiskPartitions \| LogicalDisks \| Volumes` | `Storage` | Disks, and the partitions and file systems on them. |
| `NetworkAdapters \| NetworkAdapterConfigurations` | `Network` | Network adapters and their settings. |
| `DesktopMonitors \| Printers \| SoundDevices` | `Peripherals` | Monitors, printers and sound devices. |
| `EnvironmentVariables \| OperatingSystem \| TimeZone \| UserAccounts` | `System` | The operating system, its settings and its user accounts. |
| `Processes \| Services \| StartupCommands` | `Software` | Running programs, services, and programs that start with the system. |
| `Network \| Peripherals \| Software \| Sensors \| System \| Hardware \| Storage` | `All` | Every type. |

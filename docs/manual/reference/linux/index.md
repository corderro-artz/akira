---
hide:
  - toc
---

# Vaporsoft.Akira.Linux

Reads `/proc`, `/sys` and `/etc`.

## Main types

| Type | Description |
| --- | --- |
| [FileSystemSpace](FileSystemSpace.md) | Size of a mounted file system in bytes. |
| [ILinuxSystem](ILinuxSystem.md) | The parts of a Linux system that the providers read. |
| [InterfaceAddress](InterfaceAddress.md) | An IP address assigned to a network interface. |
| [LinuxDisplayMode](LinuxDisplayMode.md) | An active display signal mode read from DRM, not from the advertised mode list. |
| [LinuxSnapshotProvider&lt;TSnapshot&gt;](LinuxSnapshotProvider.md) | Base class for the Linux providers. |
| [LinuxSystem](LinuxSystem.md) | Default [`ILinuxSystem`](ILinuxSystem.md) implementation that reads the running system. |
| [MachineSnapshotCollector](MachineSnapshotCollector.md) | Collects a [`MachineSnapshot`](../core/MachineSnapshot.md) from /proc, /sys and /etc. |

## Providers

| Type | Description |
| --- | --- |
| [BaseBoardSnapshotProvider](BaseBoardSnapshotProvider.md) | Reads [`BaseBoardSnapshot`](../core/BaseBoardSnapshot.md) from the firmware tables in /sys/class/dmi/id. |
| [BatterySnapshotProvider](BatterySnapshotProvider.md) | Reads [`BatterySnapshot`](../core/BatterySnapshot.md) from /sys/class/power_supply. |
| [BiosSnapshotProvider](BiosSnapshotProvider.md) | Reads [`BiosSnapshot`](../core/BiosSnapshot.md) from the firmware tables in /sys/class/dmi/id. |
| [ComputerSystemProductSnapshotProvider](ComputerSystemProductSnapshotProvider.md) | Reads [`ComputerSystemProductSnapshot`](../core/ComputerSystemProductSnapshot.md) from the firmware tables in /sys/class/dmi/id. |
| [ComputerSystemSnapshotProvider](ComputerSystemSnapshotProvider.md) | Reads [`ComputerSystemSnapshot`](../core/ComputerSystemSnapshot.md) from /proc and /sys/class/dmi/id. |
| [DesktopMonitorSnapshotProvider](DesktopMonitorSnapshotProvider.md) | Reads [`DesktopMonitorSnapshot`](../core/DesktopMonitorSnapshot.md) from the connected outputs in /sys/class/drm. |
| [DiskDriveSnapshotProvider](DiskDriveSnapshotProvider.md) | Reads [`DiskDriveSnapshot`](../core/DiskDriveSnapshot.md) from /sys/block and the udev database. |
| [DiskPartitionSnapshotProvider](DiskPartitionSnapshotProvider.md) | Reads [`DiskPartitionSnapshot`](../core/DiskPartitionSnapshot.md) from /sys/block and the udev database. |
| [EnvironmentVariableSnapshotProvider](EnvironmentVariableSnapshotProvider.md) | Reads [`EnvironmentVariableSnapshot`](../core/EnvironmentVariableSnapshot.md) from /proc/self/environ: the variables this process was started with. |
| [FanSnapshotProvider](FanSnapshotProvider.md) | Reads [`FanSnapshot`](../core/FanSnapshot.md) from the hardware monitors in /sys/class/hwmon. |
| [LogicalDiskSnapshotProvider](LogicalDiskSnapshotProvider.md) | Reads [`LogicalDiskSnapshot`](../core/LogicalDiskSnapshot.md), one for each mounted disk or network share. |
| [NetworkAdapterConfigurationSnapshotProvider](NetworkAdapterConfigurationSnapshotProvider.md) | Reads [`NetworkAdapterConfigurationSnapshot`](../core/NetworkAdapterConfigurationSnapshot.md) from /proc/net, /sys/class/net and resolv.conf. |
| [NetworkAdapterSnapshotProvider](NetworkAdapterSnapshotProvider.md) | Reads [`NetworkAdapterSnapshot`](../core/NetworkAdapterSnapshot.md) from /sys/class/net. |
| [OperatingSystemSnapshotProvider](OperatingSystemSnapshotProvider.md) | Reads [`OperatingSystemSnapshot`](../core/OperatingSystemSnapshot.md) from /etc/os-release and /proc. |
| [PhysicalMemorySnapshotProvider](PhysicalMemorySnapshotProvider.md) | Reads [`PhysicalMemorySnapshot`](../core/PhysicalMemorySnapshot.md) from the SMBIOS table. |
| [PrinterSnapshotProvider](PrinterSnapshotProvider.md) | Reads [`PrinterSnapshot`](../core/PrinterSnapshot.md) from the CUPS configuration. |
| [ProcessSnapshotProvider](ProcessSnapshotProvider.md) | Reads [`ProcessSnapshot`](../core/ProcessSnapshot.md) from /proc/[pid]. |
| [ProcessorSnapshotProvider](ProcessorSnapshotProvider.md) | Reads [`ProcessorSnapshot`](../core/ProcessorSnapshot.md) from /proc/cpuinfo, /proc/stat and /sys/devices/system/cpu. |
| [ServiceSnapshotProvider](ServiceSnapshotProvider.md) | Reads [`ServiceSnapshot`](../core/ServiceSnapshot.md) from the systemd unit files, and which services have running processes from the control groups. |
| [SoundDeviceSnapshotProvider](SoundDeviceSnapshotProvider.md) | Reads [`SoundDeviceSnapshot`](../core/SoundDeviceSnapshot.md) from the ALSA cards in /proc/asound/cards. |
| [StartupCommandSnapshotProvider](StartupCommandSnapshotProvider.md) | Reads [`StartupCommandSnapshot`](../core/StartupCommandSnapshot.md) from the desktop autostart entries shared by all users, and those of each local account. |
| [ThermalZoneSnapshotProvider](ThermalZoneSnapshotProvider.md) | Reads [`ThermalZoneSnapshot`](../core/ThermalZoneSnapshot.md) from /sys/class/thermal. |
| [TimeZoneSnapshotProvider](TimeZoneSnapshotProvider.md) | Reads [`TimeZoneSnapshot`](../core/TimeZoneSnapshot.md) from the local time zone, which .NET loads from /etc/localtime. |
| [UserAccountSnapshotProvider](UserAccountSnapshotProvider.md) | Reads [`UserAccountSnapshot`](../core/UserAccountSnapshot.md) from the local accounts in /etc/passwd. |
| [VideoControllerSnapshotProvider](VideoControllerSnapshotProvider.md) | Reads [`VideoControllerSnapshot`](../core/VideoControllerSnapshot.md) from /sys/class/drm. |
| [VolumeSnapshotProvider](VolumeSnapshotProvider.md) | Reads [`VolumeSnapshot`](../core/VolumeSnapshot.md), one for each local file system, including those that are not mounted. |

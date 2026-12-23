---
hide:
  - toc
---

# Vaporsoft.Akira.MacOS

Reads IOKit, `sysctl` and other system libraries.

## Main types

| Type | Description |
| --- | --- |
| [AudioDeviceInfo](AudioDeviceInfo.md) | A device that plays or records sound. |
| [DisplayInfo](DisplayInfo.md) | A connected display. |
| [IMacOSSystem](IMacOSSystem.md) | The parts of macOS that the providers read. |
| [MacOSSnapshotProvider&lt;TSnapshot&gt;](MacOSSnapshotProvider.md) | Base class for the macOS providers. |
| [MacOSSystem](MacOSSystem.md) | Default [`IMacOSSystem`](IMacOSSystem.md) implementation that reads the running system. |
| [MachineSnapshotCollector](MachineSnapshotCollector.md) | Collects a [`MachineSnapshot`](../core/MachineSnapshot.md) from the kernel, the drivers and the system libraries. |
| [MountedFileSystem](MountedFileSystem.md) | A mounted file system. |
| [NetworkInterfaceInfo](NetworkInterfaceInfo.md) | A network interface. |
| [ProcessInfo](ProcessInfo.md) | A running process. |
| [ProcessUsage](ProcessUsage.md) | The resources a process uses. |
| [RegistryEntry](RegistryEntry.md) | A device or driver in the IOKit registry. |
| [UserInfo](UserInfo.md) | A user account. |

## Providers

| Type | Description |
| --- | --- |
| [BaseBoardSnapshotProvider](BaseBoardSnapshotProvider.md) | Reads [`BaseBoardSnapshot`](../core/BaseBoardSnapshot.md) from the platform device. |
| [BatterySnapshotProvider](BatterySnapshotProvider.md) | Reads [`BatterySnapshot`](../core/BatterySnapshot.md) from the battery driver. |
| [BiosSnapshotProvider](BiosSnapshotProvider.md) | Reads [`BiosSnapshot`](../core/BiosSnapshot.md) from the device tree. |
| [ComputerSystemProductSnapshotProvider](ComputerSystemProductSnapshotProvider.md) | Reads [`ComputerSystemProductSnapshot`](../core/ComputerSystemProductSnapshot.md) from the platform device. |
| [ComputerSystemSnapshotProvider](ComputerSystemSnapshotProvider.md) | Reads [`ComputerSystemSnapshot`](../core/ComputerSystemSnapshot.md) from the platform device and the kernel. |
| [DesktopMonitorSnapshotProvider](DesktopMonitorSnapshotProvider.md) | Reads [`DesktopMonitorSnapshot`](../core/DesktopMonitorSnapshot.md) for each connected display. |
| [DiskDriveSnapshotProvider](DiskDriveSnapshotProvider.md) | Reads [`DiskDriveSnapshot`](../core/DiskDriveSnapshot.md) from the storage drivers. |
| [DiskPartitionSnapshotProvider](DiskPartitionSnapshotProvider.md) | Reads [`DiskPartitionSnapshot`](../core/DiskPartitionSnapshot.md) from the storage drivers. |
| [EnvironmentVariableSnapshotProvider](EnvironmentVariableSnapshotProvider.md) | Reads [`EnvironmentVariableSnapshot`](../core/EnvironmentVariableSnapshot.md): the variables of this process. |
| [FanSnapshotProvider](FanSnapshotProvider.md) | Reads [`FanSnapshot`](../core/FanSnapshot.md) from the system management controller. |
| [LogicalDiskSnapshotProvider](LogicalDiskSnapshotProvider.md) | Reads [`LogicalDiskSnapshot`](../core/LogicalDiskSnapshot.md), one for each mounted disk or network share. |
| [NetworkAdapterConfigurationSnapshotProvider](NetworkAdapterConfigurationSnapshotProvider.md) | Reads [`NetworkAdapterConfigurationSnapshot`](../core/NetworkAdapterConfigurationSnapshot.md) for each network interface except loopback. |
| [NetworkAdapterSnapshotProvider](NetworkAdapterSnapshotProvider.md) | Reads [`NetworkAdapterSnapshot`](../core/NetworkAdapterSnapshot.md) for each network interface except loopback. |
| [OperatingSystemSnapshotProvider](OperatingSystemSnapshotProvider.md) | Reads [`OperatingSystemSnapshot`](../core/OperatingSystemSnapshot.md) from the version file and the kernel. |
| [PhysicalMemorySnapshotProvider](PhysicalMemorySnapshotProvider.md) | Reads [`PhysicalMemorySnapshot`](../core/PhysicalMemorySnapshot.md) from the SMBIOS table of Intel Macs. |
| [PrinterSnapshotProvider](PrinterSnapshotProvider.md) | Reads [`PrinterSnapshot`](../core/PrinterSnapshot.md) from the CUPS configuration. |
| [ProcessSnapshotProvider](ProcessSnapshotProvider.md) | Reads [`ProcessSnapshot`](../core/ProcessSnapshot.md) for each running process. |
| [ProcessorSnapshotProvider](ProcessorSnapshotProvider.md) | Reads [`ProcessorSnapshot`](../core/ProcessorSnapshot.md) from the kernel. |
| [ServiceSnapshotProvider](ServiceSnapshotProvider.md) | Reads [`ServiceSnapshot`](../core/ServiceSnapshot.md) from the daemons that launchd manages. |
| [SoundDeviceSnapshotProvider](SoundDeviceSnapshotProvider.md) | Reads [`SoundDeviceSnapshot`](../core/SoundDeviceSnapshot.md), including virtual devices added by applications. |
| [StartupCommandSnapshotProvider](StartupCommandSnapshotProvider.md) | Reads [`StartupCommandSnapshot`](../core/StartupCommandSnapshot.md) from the launch agents shared by all users, and those of each account. |
| [ThermalZoneSnapshotProvider](ThermalZoneSnapshotProvider.md) | Reads [`ThermalZoneSnapshot`](../core/ThermalZoneSnapshot.md) from the system management controller. |
| [TimeZoneSnapshotProvider](TimeZoneSnapshotProvider.md) | Reads [`TimeZoneSnapshot`](../core/TimeZoneSnapshot.md) from the local time zone, which .NET loads from /etc/localtime. |
| [UserAccountSnapshotProvider](UserAccountSnapshotProvider.md) | Reads [`UserAccountSnapshot`](../core/UserAccountSnapshot.md) for each account, including those of the system. |
| [VideoControllerSnapshotProvider](VideoControllerSnapshotProvider.md) | Reads [`VideoControllerSnapshot`](../core/VideoControllerSnapshot.md) from the graphics drivers. |
| [VolumeSnapshotProvider](VolumeSnapshotProvider.md) | Reads [`VolumeSnapshot`](../core/VolumeSnapshot.md), one for each local volume, including those that are not mounted. |

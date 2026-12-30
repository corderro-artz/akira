---
hide:
  - toc
---

# Vaporsoft.Akira.MacOS

Reads IOKit, `sysctl` and other system libraries.

## Main types

| Type | Description |
| --- | --- |
| [MacOSReader](MacOSReader.md) | Reads values for one snapshot from a macOS system. |
| [MacOSSnapshotProvider&lt;TSnapshot&gt;](MacOSSnapshotProvider.md) | Members that are not public. Base class for the macOS providers. |
| [MacOSSystem](MacOSSystem.md) | Members that are not public. Default [`IMacOSSystem`](../../reference/macos/IMacOSSystem.md) implementation that reads the running system. |
| [MachineSnapshotCollector](MachineSnapshotCollector.md) | Members that are not public. Collects a [`MachineSnapshot`](../../reference/core/MachineSnapshot.md) from the kernel, the drivers and the system libraries. |
| [Properties](Properties.md) | Reads values from property lists and the registry. |

## Providers

| Type | Description |
| --- | --- |
| [BaseBoardSnapshotProvider](BaseBoardSnapshotProvider.md) | Members that are not public. Reads [`BaseBoardSnapshot`](../../reference/core/BaseBoardSnapshot.md) from the platform device. |
| [BatterySnapshotProvider](BatterySnapshotProvider.md) | Members that are not public. Reads [`BatterySnapshot`](../../reference/core/BatterySnapshot.md) from the battery driver. |
| [BiosSnapshotProvider](BiosSnapshotProvider.md) | Members that are not public. Reads [`BiosSnapshot`](../../reference/core/BiosSnapshot.md) from the device tree. |
| [ComputerSystemProductSnapshotProvider](ComputerSystemProductSnapshotProvider.md) | Members that are not public. Reads [`ComputerSystemProductSnapshot`](../../reference/core/ComputerSystemProductSnapshot.md) from the platform device. |
| [ComputerSystemSnapshotProvider](ComputerSystemSnapshotProvider.md) | Members that are not public. Reads [`ComputerSystemSnapshot`](../../reference/core/ComputerSystemSnapshot.md) from the platform device and the kernel. |
| [DesktopMonitorSnapshotProvider](DesktopMonitorSnapshotProvider.md) | Members that are not public. Reads [`DesktopMonitorSnapshot`](../../reference/core/DesktopMonitorSnapshot.md) for each connected display. |
| [DiskDriveSnapshotProvider](DiskDriveSnapshotProvider.md) | Members that are not public. Reads [`DiskDriveSnapshot`](../../reference/core/DiskDriveSnapshot.md) from the storage drivers. |
| [DiskPartitionSnapshotProvider](DiskPartitionSnapshotProvider.md) | Members that are not public. Reads [`DiskPartitionSnapshot`](../../reference/core/DiskPartitionSnapshot.md) from the storage drivers. |
| [EnvironmentVariableSnapshotProvider](EnvironmentVariableSnapshotProvider.md) | Members that are not public. Reads [`EnvironmentVariableSnapshot`](../../reference/core/EnvironmentVariableSnapshot.md): the variables of this process. |
| [FanSnapshotProvider](FanSnapshotProvider.md) | Members that are not public. Reads [`FanSnapshot`](../../reference/core/FanSnapshot.md) from the system management controller. |
| [LogicalDiskSnapshotProvider](LogicalDiskSnapshotProvider.md) | Members that are not public. Reads [`LogicalDiskSnapshot`](../../reference/core/LogicalDiskSnapshot.md), one for each mounted disk or network share. |
| [NetworkAdapterConfigurationSnapshotProvider](NetworkAdapterConfigurationSnapshotProvider.md) | Members that are not public. Reads [`NetworkAdapterConfigurationSnapshot`](../../reference/core/NetworkAdapterConfigurationSnapshot.md) for each network interface except loopback. |
| [NetworkAdapterSnapshotProvider](NetworkAdapterSnapshotProvider.md) | Members that are not public. Reads [`NetworkAdapterSnapshot`](../../reference/core/NetworkAdapterSnapshot.md) for each network interface except loopback. |
| [OperatingSystemSnapshotProvider](OperatingSystemSnapshotProvider.md) | Members that are not public. Reads [`OperatingSystemSnapshot`](../../reference/core/OperatingSystemSnapshot.md) from the version file and the kernel. |
| [PhysicalMemorySnapshotProvider](PhysicalMemorySnapshotProvider.md) | Members that are not public. Reads [`PhysicalMemorySnapshot`](../../reference/core/PhysicalMemorySnapshot.md) from the SMBIOS table of Intel Macs. |
| [PrinterSnapshotProvider](PrinterSnapshotProvider.md) | Members that are not public. Reads [`PrinterSnapshot`](../../reference/core/PrinterSnapshot.md) from the CUPS configuration. |
| [ProcessSnapshotProvider](ProcessSnapshotProvider.md) | Members that are not public. Reads [`ProcessSnapshot`](../../reference/core/ProcessSnapshot.md) for each running process. |
| [ProcessorSnapshotProvider](ProcessorSnapshotProvider.md) | Members that are not public. Reads [`ProcessorSnapshot`](../../reference/core/ProcessorSnapshot.md) from the kernel. |
| [ServiceSnapshotProvider](ServiceSnapshotProvider.md) | Members that are not public. Reads [`ServiceSnapshot`](../../reference/core/ServiceSnapshot.md) from the daemons that launchd manages. |
| [SoundDeviceSnapshotProvider](SoundDeviceSnapshotProvider.md) | Members that are not public. Reads [`SoundDeviceSnapshot`](../../reference/core/SoundDeviceSnapshot.md), including virtual devices added by applications. |
| [StartupCommandSnapshotProvider](StartupCommandSnapshotProvider.md) | Members that are not public. Reads [`StartupCommandSnapshot`](../../reference/core/StartupCommandSnapshot.md) from the launch agents shared by all users, and those of each account. |
| [ThermalZoneSnapshotProvider](ThermalZoneSnapshotProvider.md) | Members that are not public. Reads [`ThermalZoneSnapshot`](../../reference/core/ThermalZoneSnapshot.md) from the system management controller. |
| [TimeZoneSnapshotProvider](TimeZoneSnapshotProvider.md) | Members that are not public. Reads [`TimeZoneSnapshot`](../../reference/core/TimeZoneSnapshot.md) from the local time zone, which .NET loads from /etc/localtime. |
| [UserAccountSnapshotProvider](UserAccountSnapshotProvider.md) | Members that are not public. Reads [`UserAccountSnapshot`](../../reference/core/UserAccountSnapshot.md) for each account, including those of the system. |
| [VideoControllerSnapshotProvider](VideoControllerSnapshotProvider.md) | Members that are not public. Reads [`VideoControllerSnapshot`](../../reference/core/VideoControllerSnapshot.md) from the graphics drivers. |
| [VolumeSnapshotProvider](VolumeSnapshotProvider.md) | Members that are not public. Reads [`VolumeSnapshot`](../../reference/core/VolumeSnapshot.md), one for each local volume, including those that are not mounted. |

## Sources

| Type | Description |
| --- | --- |
| [CoreFoundation](CoreFoundation.md) | Converts the values that macOS frameworks return. |
| [Disks](Disks.md) | Disks, partitions and volumes, which macOS all presents as media. |
| [Kernel](Kernel.md) | Reads values of the kernel, as the `sysctl` command does. |
| [Kernel.Query](Kernel.Query.md) | Asks the kernel for a value, or only for its size. |
| [LaunchJob](LaunchJob.md) | A program that launchd starts. |
| [LaunchJobs](LaunchJobs.md) | The programs that launchd starts. |
| [Mounts](Mounts.md) | Mounted file systems that hold files on a disk or a server. |
| [NativeMethods](NativeMethods.md) | Functions of the macOS system libraries, named as in their documentation. |
| [NativeMethods.AudioProperty](NativeMethods.AudioProperty.md) | A property of a sound device (AudioObjectPropertyAddress). |
| [NativeMethods.DisplayBounds](NativeMethods.DisplayBounds.md) | Native CGRect on supported 64-bit macOS architectures. |
| [NativeMethods.Password](NativeMethods.Password.md) | A user account (struct passwd). |
| [NativeMethods.TextRange](NativeMethods.TextRange.md) | A part of a text (CFRange). |
| [Processes](Processes.md) | Lists processes. |
| [Registry](Registry.md) | Reads the IOKit registry, which holds the devices and their drivers. |
| [Sensors](Sensors.md) | Reads the system management controller (SMC), which measures temperatures and controls the fans. |

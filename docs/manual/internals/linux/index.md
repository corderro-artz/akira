---
hide:
  - toc
---

# Vaporsoft.Akira.Linux

Reads `/proc`, `/sys` and `/etc`.

## Main types

| Type | Description |
| --- | --- |
| [LinuxReader](LinuxReader.md) | Reads values for one snapshot from a Linux system. |
| [LinuxSnapshotProvider&lt;TSnapshot&gt;](LinuxSnapshotProvider.md) | Members that are not public. Base class for the Linux providers. |
| [LinuxSystem](LinuxSystem.md) | Members that are not public. Default [`ILinuxSystem`](../../reference/linux/ILinuxSystem.md) implementation that reads the running system. |
| [MachineSnapshotCollector](MachineSnapshotCollector.md) | Members that are not public. Collects a [`MachineSnapshot`](../../reference/core/MachineSnapshot.md) from /proc, /sys and /etc. |

## Providers

| Type | Description |
| --- | --- |
| [BaseBoardSnapshotProvider](BaseBoardSnapshotProvider.md) | Members that are not public. Reads [`BaseBoardSnapshot`](../../reference/core/BaseBoardSnapshot.md) from the firmware tables in /sys/class/dmi/id. |
| [BatterySnapshotProvider](BatterySnapshotProvider.md) | Members that are not public. Reads [`BatterySnapshot`](../../reference/core/BatterySnapshot.md) from /sys/class/power_supply. |
| [BiosSnapshotProvider](BiosSnapshotProvider.md) | Members that are not public. Reads [`BiosSnapshot`](../../reference/core/BiosSnapshot.md) from the firmware tables in /sys/class/dmi/id. |
| [ComputerSystemProductSnapshotProvider](ComputerSystemProductSnapshotProvider.md) | Members that are not public. Reads [`ComputerSystemProductSnapshot`](../../reference/core/ComputerSystemProductSnapshot.md) from the firmware tables in /sys/class/dmi/id. |
| [ComputerSystemSnapshotProvider](ComputerSystemSnapshotProvider.md) | Members that are not public. Reads [`ComputerSystemSnapshot`](../../reference/core/ComputerSystemSnapshot.md) from /proc and /sys/class/dmi/id. |
| [DesktopMonitorSnapshotProvider](DesktopMonitorSnapshotProvider.md) | Members that are not public. Reads [`DesktopMonitorSnapshot`](../../reference/core/DesktopMonitorSnapshot.md) from the connected outputs in /sys/class/drm. |
| [DiskDriveSnapshotProvider](DiskDriveSnapshotProvider.md) | Members that are not public. Reads [`DiskDriveSnapshot`](../../reference/core/DiskDriveSnapshot.md) from /sys/block and the udev database. |
| [DiskPartitionSnapshotProvider](DiskPartitionSnapshotProvider.md) | Members that are not public. Reads [`DiskPartitionSnapshot`](../../reference/core/DiskPartitionSnapshot.md) from /sys/block and the udev database. |
| [EnvironmentVariableSnapshotProvider](EnvironmentVariableSnapshotProvider.md) | Members that are not public. Reads [`EnvironmentVariableSnapshot`](../../reference/core/EnvironmentVariableSnapshot.md) from /proc/self/environ: the variables this process was started with. |
| [FanSnapshotProvider](FanSnapshotProvider.md) | Members that are not public. Reads [`FanSnapshot`](../../reference/core/FanSnapshot.md) from the hardware monitors in /sys/class/hwmon. |
| [LogicalDiskSnapshotProvider](LogicalDiskSnapshotProvider.md) | Members that are not public. Reads [`LogicalDiskSnapshot`](../../reference/core/LogicalDiskSnapshot.md), one for each mounted disk or network share. |
| [NetworkAdapterConfigurationSnapshotProvider](NetworkAdapterConfigurationSnapshotProvider.md) | Members that are not public. Reads [`NetworkAdapterConfigurationSnapshot`](../../reference/core/NetworkAdapterConfigurationSnapshot.md) from /proc/net, /sys/class/net and resolv.conf. |
| [NetworkAdapterSnapshotProvider](NetworkAdapterSnapshotProvider.md) | Members that are not public. Reads [`NetworkAdapterSnapshot`](../../reference/core/NetworkAdapterSnapshot.md) from /sys/class/net. |
| [OperatingSystemSnapshotProvider](OperatingSystemSnapshotProvider.md) | Members that are not public. Reads [`OperatingSystemSnapshot`](../../reference/core/OperatingSystemSnapshot.md) from /etc/os-release and /proc. |
| [PhysicalMemorySnapshotProvider](PhysicalMemorySnapshotProvider.md) | Members that are not public. Reads [`PhysicalMemorySnapshot`](../../reference/core/PhysicalMemorySnapshot.md) from the SMBIOS table. |
| [PrinterSnapshotProvider](PrinterSnapshotProvider.md) | Members that are not public. Reads [`PrinterSnapshot`](../../reference/core/PrinterSnapshot.md) from the CUPS configuration. |
| [ProcessSnapshotProvider](ProcessSnapshotProvider.md) | Members that are not public. Reads [`ProcessSnapshot`](../../reference/core/ProcessSnapshot.md) from /proc/[pid]. |
| [ProcessorSnapshotProvider](ProcessorSnapshotProvider.md) | Members that are not public. Reads [`ProcessorSnapshot`](../../reference/core/ProcessorSnapshot.md) from /proc/cpuinfo, /proc/stat and /sys/devices/system/cpu. |
| [ServiceSnapshotProvider](ServiceSnapshotProvider.md) | Members that are not public. Reads [`ServiceSnapshot`](../../reference/core/ServiceSnapshot.md) from the systemd unit files, and which services have running processes from the control groups. |
| [SoundDeviceSnapshotProvider](SoundDeviceSnapshotProvider.md) | Members that are not public. Reads [`SoundDeviceSnapshot`](../../reference/core/SoundDeviceSnapshot.md) from the ALSA cards in /proc/asound/cards. |
| [StartupCommandSnapshotProvider](StartupCommandSnapshotProvider.md) | Members that are not public. Reads [`StartupCommandSnapshot`](../../reference/core/StartupCommandSnapshot.md) from the desktop autostart entries shared by all users, and those of each local account. |
| [ThermalZoneSnapshotProvider](ThermalZoneSnapshotProvider.md) | Members that are not public. Reads [`ThermalZoneSnapshot`](../../reference/core/ThermalZoneSnapshot.md) from /sys/class/thermal. |
| [TimeZoneSnapshotProvider](TimeZoneSnapshotProvider.md) | Members that are not public. Reads [`TimeZoneSnapshot`](../../reference/core/TimeZoneSnapshot.md) from the local time zone, which .NET loads from /etc/localtime. |
| [UserAccountSnapshotProvider](UserAccountSnapshotProvider.md) | Members that are not public. Reads [`UserAccountSnapshot`](../../reference/core/UserAccountSnapshot.md) from the local accounts in /etc/passwd. |
| [VideoControllerSnapshotProvider](VideoControllerSnapshotProvider.md) | Members that are not public. Reads [`VideoControllerSnapshot`](../../reference/core/VideoControllerSnapshot.md) from /sys/class/drm. |
| [VolumeSnapshotProvider](VolumeSnapshotProvider.md) | Members that are not public. Reads [`VolumeSnapshot`](../../reference/core/VolumeSnapshot.md), one for each local file system, including those that are not mounted. |

## Sources

| Type | Description |
| --- | --- |
| [Account](Account.md) | A local user account. |
| [Accounts](Accounts.md) | Local user accounts, from /etc/passwd. |
| [BlockDevices](BlockDevices.md) | Disks and partitions, from /sys/block. |
| [CpuInfo](CpuInfo.md) | The processors, from /proc/cpuinfo. |
| [CpuPackage](CpuPackage.md) | One physical processor. |
| [Dmi](Dmi.md) | Firmware (SMBIOS) values the kernel exposes. |
| [Drm](Drm.md) | Graphics cards and their connectors, from /sys/class/drm. |
| [DrmMode](DrmMode.md) | Read-only libdrm mode queries. |
| [DrmMode.Connector](DrmMode.Connector.md) | Native connector. |
| [DrmMode.Crtc](DrmMode.Crtc.md) | Native crtc. |
| [DrmMode.Encoder](DrmMode.Encoder.md) | Native encoder. |
| [DrmMode.Mode](DrmMode.Mode.md) | Native mode. |
| [MemInfo](MemInfo.md) | Reads /proc/meminfo. |
| [Mount](Mount.md) | A mounted file system. |
| [Mounts](Mounts.md) | Mounted file systems that hold files on a disk or a server. |
| [Network](Network.md) | Network interfaces, from /sys/class/net. |
| [PciIds](PciIds.md) | Looks up vendor and device names in the PCI ID database that most distributions install. |
| [Processes](Processes.md) | The processes and the start time of the system, from /proc. |

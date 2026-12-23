---
hide:
  - toc
---

# Platforms

The three platform packages have the same collector and the same 26 providers. What differs is where the
values come from, and which ones exist.

## Sources

| Type | Windows | Linux | macOS |
| --- | --- | --- | --- |
| [`BaseBoard`](../reference/core/BaseBoardSnapshot.md) | `Win32_BaseBoard` | `/sys/class/dmi/id` | `IOPlatformExpertDevice` |
| [`Batteries`](../reference/core/BatterySnapshot.md) | `Win32_Battery` | `/sys/class/power_supply` | `AppleSmartBattery` |
| [`Bios`](../reference/core/BiosSnapshot.md) | `Win32_BIOS` | `/sys/class/dmi/id` | Device tree |
| [`ComputerSystemProduct`](../reference/core/ComputerSystemProductSnapshot.md) | `Win32_ComputerSystemProduct` | `/sys/class/dmi/id` | `IOPlatformExpertDevice` |
| [`ComputerSystem`](../reference/core/ComputerSystemSnapshot.md) | `Win32_ComputerSystem` | `/sys/class/dmi/id`, `/proc/cpuinfo`, `/proc/meminfo` | `IOPlatformExpertDevice`, `sysctl` |
| [`DesktopMonitors`](../reference/core/DesktopMonitorSnapshot.md) | `Win32_DesktopMonitor` | `/sys/class/drm` (EDID) | CoreGraphics, `IOMobileFramebuffer`, `IODisplay` |
| [`DiskDrives`](../reference/core/DiskDriveSnapshot.md) | `Win32_DiskDrive` | `/sys/block`, `/run/udev/data` | `IOMedia` |
| [`DiskPartitions`](../reference/core/DiskPartitionSnapshot.md) | `Win32_DiskPartition` | `/sys/block`, `/run/udev/data` | `IOMedia` |
| [`EnvironmentVariables`](../reference/core/EnvironmentVariableSnapshot.md) | `Win32_Environment` | `/proc/self/environ` | Variables of the process |
| [`Fans`](../reference/core/FanSnapshot.md) | `Win32_Fan` | `/sys/class/hwmon` | `AppleSMC` |
| [`LogicalDisks`](../reference/core/LogicalDiskSnapshot.md) | `Win32_LogicalDisk` | `/proc/self/mounts`, `/dev/disk` | `getfsstat` |
| [`NetworkAdapterConfigurations`](../reference/core/NetworkAdapterConfigurationSnapshot.md) | `Win32_NetworkAdapterConfiguration` | `/sys/class/net`, `/proc/net`, `resolv.conf` | `getifaddrs`, `resolv.conf` |
| [`NetworkAdapters`](../reference/core/NetworkAdapterSnapshot.md) | `Win32_NetworkAdapter` | `/sys/class/net` | `getifaddrs`, SystemConfiguration, `IONetworkInterface` |
| [`OperatingSystem`](../reference/core/OperatingSystemSnapshot.md) | `Win32_OperatingSystem` | `/etc/os-release`, `/proc` | `SystemVersion.plist`, `sysctl` |
| [`PhysicalMemory`](../reference/core/PhysicalMemorySnapshot.md) | `Win32_PhysicalMemory` | `/sys/firmware/dmi/tables/DMI` | `AppleSMBIOS` (Intel) |
| [`Printers`](../reference/core/PrinterSnapshot.md) | `Win32_Printer` | `/etc/cups/printers.conf` | `/etc/cups/printers.conf` |
| [`Processes`](../reference/core/ProcessSnapshot.md) | `Win32_Process` | `/proc/[pid]` | `sysctl kern.proc`, `libproc` |
| [`Processors`](../reference/core/ProcessorSnapshot.md) | `Win32_Processor` | `/proc/cpuinfo`, `/sys/devices/system/cpu` | `sysctl hw`, `machdep.cpu` |
| [`Services`](../reference/core/ServiceSnapshot.md) | `Win32_Service` | systemd unit files, `/sys/fs/cgroup` | `LaunchDaemons` property lists |
| [`SoundDevices`](../reference/core/SoundDeviceSnapshot.md) | `Win32_SoundDevice` | `/proc/asound/cards` | CoreAudio |
| [`StartupCommands`](../reference/core/StartupCommandSnapshot.md) | `Win32_StartupCommand` | `/etc/xdg/autostart`, `.config/autostart` of each user | `/Library/LaunchAgents`, and those of each user |
| [`ThermalZones`](../reference/core/ThermalZoneSnapshot.md) | `MSAcpi_ThermalZoneTemperature` | `/sys/class/thermal` | `AppleSMC` |
| [`TimeZone`](../reference/core/TimeZoneSnapshot.md) | `Win32_TimeZone` | `/etc/localtime` | `/etc/localtime` |
| [`UserAccounts`](../reference/core/UserAccountSnapshot.md) | `Win32_UserAccount` | `/etc/passwd` | `getpwent` |
| [`VideoControllers`](../reference/core/VideoControllerSnapshot.md) | `Win32_VideoController`, driver registry key | `/sys/class/drm`, `pci.ids` | `IOAccelerator` |
| [`Volumes`](../reference/core/VolumeSnapshot.md) | `Win32_Volume` | `/dev/disk`, `/proc/self/mounts` | `getfsstat`, `IOMedia` |

Units and codes are the same everywhere. For example, `DriveType` is `Fixed` for a local disk on every
platform. A property without an equivalent on a platform is `null` there.

---
hide:
  - toc
---

# Vaporsoft.Akira.Windows

Reads WMI.

## Main types

| Type | Description |
| --- | --- |
| [IWmiQueryExecutor](IWmiQueryExecutor.md) | Executes WMI queries and returns each result as a property dictionary. |
| [MachineSnapshotCollector](MachineSnapshotCollector.md) | Collects a [`MachineSnapshot`](../core/MachineSnapshot.md) from WMI. |
| [WmiCollectionSnapshotProvider&lt;TSnapshot&gt;](WmiCollectionSnapshotProvider.md) | Base class for providers of a WMI class that can have several objects, such as Win32_DiskDrive. |
| [WmiProvider&lt;TSnapshot, TResult&gt;](WmiProvider.md) | What [`WmiSnapshotProvider<TSnapshot>`](WmiSnapshotProvider.md) and [`WmiCollectionSnapshotProvider<TSnapshot>`](WmiCollectionSnapshotProvider.md) have in common: they query a WMI class, map its objects, and turn errors into results. |
| [WmiQueryExecutor](WmiQueryExecutor.md) | Default [`IWmiQueryExecutor`](IWmiQueryExecutor.md) implementation that calls real WMI. |
| [WmiRow](WmiRow.md) | The properties of one WMI object, read by name as .NET values. |
| [WmiSnapshotProvider&lt;TSnapshot&gt;](WmiSnapshotProvider.md) | Base class for providers of a WMI class with one object, such as Win32_OperatingSystem. |

## Providers

| Type | Description |
| --- | --- |
| [BaseBoardSnapshotProvider](BaseBoardSnapshotProvider.md) | WMI provider for [`BaseBoardSnapshot`](../core/BaseBoardSnapshot.md). |
| [BatterySnapshotProvider](BatterySnapshotProvider.md) | WMI provider for [`BatterySnapshot`](../core/BatterySnapshot.md). |
| [BiosSnapshotProvider](BiosSnapshotProvider.md) | WMI provider for [`BiosSnapshot`](../core/BiosSnapshot.md). |
| [ComputerSystemProductSnapshotProvider](ComputerSystemProductSnapshotProvider.md) | WMI provider for [`ComputerSystemProductSnapshot`](../core/ComputerSystemProductSnapshot.md). |
| [ComputerSystemSnapshotProvider](ComputerSystemSnapshotProvider.md) | WMI provider for [`ComputerSystemSnapshot`](../core/ComputerSystemSnapshot.md). |
| [DesktopMonitorSnapshotProvider](DesktopMonitorSnapshotProvider.md) | Display provider for [`DesktopMonitorSnapshot`](../core/DesktopMonitorSnapshot.md). |
| [DiskDriveSnapshotProvider](DiskDriveSnapshotProvider.md) | WMI provider for [`DiskDriveSnapshot`](../core/DiskDriveSnapshot.md). |
| [DiskPartitionSnapshotProvider](DiskPartitionSnapshotProvider.md) | WMI provider for [`DiskPartitionSnapshot`](../core/DiskPartitionSnapshot.md). |
| [EnvironmentVariableSnapshotProvider](EnvironmentVariableSnapshotProvider.md) | WMI provider for [`EnvironmentVariableSnapshot`](../core/EnvironmentVariableSnapshot.md). |
| [FanSnapshotProvider](FanSnapshotProvider.md) | WMI provider for [`FanSnapshot`](../core/FanSnapshot.md). |
| [LogicalDiskSnapshotProvider](LogicalDiskSnapshotProvider.md) | WMI provider for [`LogicalDiskSnapshot`](../core/LogicalDiskSnapshot.md). |
| [NetworkAdapterConfigurationSnapshotProvider](NetworkAdapterConfigurationSnapshotProvider.md) | WMI provider for [`NetworkAdapterConfigurationSnapshot`](../core/NetworkAdapterConfigurationSnapshot.md). |
| [NetworkAdapterSnapshotProvider](NetworkAdapterSnapshotProvider.md) | WMI provider for [`NetworkAdapterSnapshot`](../core/NetworkAdapterSnapshot.md). |
| [OperatingSystemSnapshotProvider](OperatingSystemSnapshotProvider.md) | WMI provider for [`OperatingSystemSnapshot`](../core/OperatingSystemSnapshot.md). |
| [PhysicalMemorySnapshotProvider](PhysicalMemorySnapshotProvider.md) | WMI provider for [`PhysicalMemorySnapshot`](../core/PhysicalMemorySnapshot.md). |
| [PrinterSnapshotProvider](PrinterSnapshotProvider.md) | WMI provider for [`PrinterSnapshot`](../core/PrinterSnapshot.md). |
| [ProcessSnapshotProvider](ProcessSnapshotProvider.md) | WMI provider for [`ProcessSnapshot`](../core/ProcessSnapshot.md). |
| [ProcessorSnapshotProvider](ProcessorSnapshotProvider.md) | WMI provider for [`ProcessorSnapshot`](../core/ProcessorSnapshot.md). |
| [ServiceSnapshotProvider](ServiceSnapshotProvider.md) | WMI provider for [`ServiceSnapshot`](../core/ServiceSnapshot.md). |
| [SoundDeviceSnapshotProvider](SoundDeviceSnapshotProvider.md) | WMI provider for [`SoundDeviceSnapshot`](../core/SoundDeviceSnapshot.md). |
| [StartupCommandSnapshotProvider](StartupCommandSnapshotProvider.md) | WMI provider for [`StartupCommandSnapshot`](../core/StartupCommandSnapshot.md). |
| [ThermalZoneSnapshotProvider](ThermalZoneSnapshotProvider.md) | WMI provider for [`ThermalZoneSnapshot`](../core/ThermalZoneSnapshot.md). |
| [TimeZoneSnapshotProvider](TimeZoneSnapshotProvider.md) | WMI provider for [`TimeZoneSnapshot`](../core/TimeZoneSnapshot.md). |
| [UserAccountSnapshotProvider](UserAccountSnapshotProvider.md) | WMI provider for [`UserAccountSnapshot`](../core/UserAccountSnapshot.md). |
| [VideoControllerSnapshotProvider](VideoControllerSnapshotProvider.md) | WMI provider for [`VideoControllerSnapshot`](../core/VideoControllerSnapshot.md). |
| [VolumeSnapshotProvider](VolumeSnapshotProvider.md) | WMI provider for [`VolumeSnapshot`](../core/VolumeSnapshot.md). |

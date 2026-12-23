---
hide:
  - toc
---

# MachineSnapshotProviders

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/MachineSnapshotProviders.cs)

```csharp
public sealed class MachineSnapshotProviders
```

The providers that collect each part of a [`MachineSnapshot`](MachineSnapshot.md). The part of a provider that is `null` is not collected.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `BaseBoard` | [`ISnapshotProvider<BaseBoardSnapshot>?`](BaseBoardSnapshot.md) | Provider for [`MachineSnapshot.BaseBoard`](MachineSnapshot.md#properties). |
| `Batteries` | [`ISnapshotProvider<BatterySnapshot[]>?`](BatterySnapshot.md) | Provider for [`MachineSnapshot.Batteries`](MachineSnapshot.md#properties). |
| `Bios` | [`ISnapshotProvider<BiosSnapshot>?`](BiosSnapshot.md) | Provider for [`MachineSnapshot.Bios`](MachineSnapshot.md#properties). |
| `ComputerSystem` | [`ISnapshotProvider<ComputerSystemSnapshot>?`](ComputerSystemSnapshot.md) | Provider for [`MachineSnapshot.ComputerSystem`](MachineSnapshot.md#properties). |
| `ComputerSystemProduct` | [`ISnapshotProvider<ComputerSystemProductSnapshot>?`](ComputerSystemProductSnapshot.md) | Provider for [`MachineSnapshot.ComputerSystemProduct`](MachineSnapshot.md#properties). |
| `DesktopMonitors` | [`ISnapshotProvider<DesktopMonitorSnapshot[]>?`](DesktopMonitorSnapshot.md) | Provider for [`MachineSnapshot.DesktopMonitors`](MachineSnapshot.md#properties). |
| `DiskDrives` | [`ISnapshotProvider<DiskDriveSnapshot[]>?`](DiskDriveSnapshot.md) | Provider for [`MachineSnapshot.DiskDrives`](MachineSnapshot.md#properties). |
| `DiskPartitions` | [`ISnapshotProvider<DiskPartitionSnapshot[]>?`](DiskPartitionSnapshot.md) | Provider for [`MachineSnapshot.DiskPartitions`](MachineSnapshot.md#properties). |
| `EnvironmentVariables` | [`ISnapshotProvider<EnvironmentVariableSnapshot[]>?`](EnvironmentVariableSnapshot.md) | Provider for [`MachineSnapshot.EnvironmentVariables`](MachineSnapshot.md#properties). |
| `Fans` | [`ISnapshotProvider<FanSnapshot[]>?`](FanSnapshot.md) | Provider for [`MachineSnapshot.Fans`](MachineSnapshot.md#properties). |
| `LogicalDisks` | [`ISnapshotProvider<LogicalDiskSnapshot[]>?`](LogicalDiskSnapshot.md) | Provider for [`MachineSnapshot.LogicalDisks`](MachineSnapshot.md#properties). |
| `NetworkAdapterConfigurations` | [`ISnapshotProvider<NetworkAdapterConfigurationSnapshot[]>?`](NetworkAdapterConfigurationSnapshot.md) | Provider for [`MachineSnapshot.NetworkAdapterConfigurations`](MachineSnapshot.md#properties). |
| `NetworkAdapters` | [`ISnapshotProvider<NetworkAdapterSnapshot[]>?`](NetworkAdapterSnapshot.md) | Provider for [`MachineSnapshot.NetworkAdapters`](MachineSnapshot.md#properties). |
| `OperatingSystem` | [`ISnapshotProvider<OperatingSystemSnapshot>?`](OperatingSystemSnapshot.md) | Provider for [`MachineSnapshot.OperatingSystem`](MachineSnapshot.md#properties). |
| `PhysicalMemory` | [`ISnapshotProvider<PhysicalMemorySnapshot[]>?`](PhysicalMemorySnapshot.md) | Provider for [`MachineSnapshot.PhysicalMemory`](MachineSnapshot.md#properties). |
| `Printers` | [`ISnapshotProvider<PrinterSnapshot[]>?`](PrinterSnapshot.md) | Provider for [`MachineSnapshot.Printers`](MachineSnapshot.md#properties). |
| `Processes` | [`ISnapshotProvider<ProcessSnapshot[]>?`](ProcessSnapshot.md) | Provider for [`MachineSnapshot.Processes`](MachineSnapshot.md#properties). |
| `Processors` | [`ISnapshotProvider<ProcessorSnapshot[]>?`](ProcessorSnapshot.md) | Provider for [`MachineSnapshot.Processors`](MachineSnapshot.md#properties). |
| `Services` | [`ISnapshotProvider<ServiceSnapshot[]>?`](ServiceSnapshot.md) | Provider for [`MachineSnapshot.Services`](MachineSnapshot.md#properties). |
| `SoundDevices` | [`ISnapshotProvider<SoundDeviceSnapshot[]>?`](SoundDeviceSnapshot.md) | Provider for [`MachineSnapshot.SoundDevices`](MachineSnapshot.md#properties). |
| `StartupCommands` | [`ISnapshotProvider<StartupCommandSnapshot[]>?`](StartupCommandSnapshot.md) | Provider for [`MachineSnapshot.StartupCommands`](MachineSnapshot.md#properties). |
| `ThermalZones` | [`ISnapshotProvider<ThermalZoneSnapshot[]>?`](ThermalZoneSnapshot.md) | Provider for [`MachineSnapshot.ThermalZones`](MachineSnapshot.md#properties). |
| `TimeZone` | [`ISnapshotProvider<TimeZoneSnapshot>?`](TimeZoneSnapshot.md) | Provider for [`MachineSnapshot.TimeZone`](MachineSnapshot.md#properties). |
| `UserAccounts` | [`ISnapshotProvider<UserAccountSnapshot[]>?`](UserAccountSnapshot.md) | Provider for [`MachineSnapshot.UserAccounts`](MachineSnapshot.md#properties). |
| `VideoControllers` | [`ISnapshotProvider<VideoControllerSnapshot[]>?`](VideoControllerSnapshot.md) | Provider for [`MachineSnapshot.VideoControllers`](MachineSnapshot.md#properties). |
| `Volumes` | [`ISnapshotProvider<VolumeSnapshot[]>?`](VolumeSnapshot.md) | Provider for [`MachineSnapshot.Volumes`](MachineSnapshot.md#properties). |

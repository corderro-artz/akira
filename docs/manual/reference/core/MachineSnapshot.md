# MachineSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/MachineSnapshot.cs)

```csharp
public sealed class MachineSnapshot
```

A serializable master snapshot that wraps all individual snapshots together with machine identification, timestamps, and collection metadata. A snapshot that was not selected in [`MachineSnapshotOptions.Types`](MachineSnapshotOptions.md#properties) is `null`.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `AkiraVersion` | `string?` | Version of the Akira library that produced this snapshot. |
| `BaseBoard` | [`SnapshotResult<BaseBoardSnapshot>?`](BaseBoardSnapshot.md) | Baseboard (motherboard) snapshot result. Maps to Win32_BaseBoard. |
| `Batteries` | [`SnapshotResult<BatterySnapshot[]>?`](BatterySnapshot.md) | Battery snapshot results. Maps to Win32_Battery. |
| `Bios` | [`SnapshotResult<BiosSnapshot>?`](BiosSnapshot.md) | BIOS snapshot result. Maps to Win32_BIOS. |
| `CollectedAtUtc` | `DateTimeOffset` | UTC timestamp when the overall collection started. |
| `ComputerSystem` | [`SnapshotResult<ComputerSystemSnapshot>?`](ComputerSystemSnapshot.md) | Computer system snapshot result. Maps to Win32_ComputerSystem. |
| `ComputerSystemProduct` | [`SnapshotResult<ComputerSystemProductSnapshot>?`](ComputerSystemProductSnapshot.md) | Computer system product snapshot result. Maps to Win32_ComputerSystemProduct. |
| `DesktopMonitors` | [`SnapshotResult<DesktopMonitorSnapshot[]>?`](DesktopMonitorSnapshot.md) | Desktop monitor snapshot results. Maps to Win32_DesktopMonitor. |
| `DiskDrives` | [`SnapshotResult<DiskDriveSnapshot[]>?`](DiskDriveSnapshot.md) | Disk drive snapshot results. Maps to Win32_DiskDrive. |
| `DiskPartitions` | [`SnapshotResult<DiskPartitionSnapshot[]>?`](DiskPartitionSnapshot.md) | Disk partition snapshot results. Maps to Win32_DiskPartition. |
| `DnsHostName` | `string?` | DNS host name of the machine. |
| `Domain` | `string?` | Domain or workgroup of the machine, taken from `ComputerSystem`. `null` if that was not selected or could not be read. |
| `EnvironmentVariables` | [`SnapshotResult<EnvironmentVariableSnapshot[]>?`](EnvironmentVariableSnapshot.md) | Environment variable snapshot results. Maps to Win32_Environment. |
| `Fans` | [`SnapshotResult<FanSnapshot[]>?`](FanSnapshot.md) | Fan snapshot results. Maps to Win32_Fan. |
| `LogicalDisks` | [`SnapshotResult<LogicalDiskSnapshot[]>?`](LogicalDiskSnapshot.md) | Logical disk snapshot results. Maps to Win32_LogicalDisk. |
| `MachineName` | `string?` | Name of the machine the snapshot was collected from. |
| `NetworkAdapterConfigurations` | [`SnapshotResult<NetworkAdapterConfigurationSnapshot[]>?`](NetworkAdapterConfigurationSnapshot.md) | Network adapter configuration snapshot results. Maps to Win32_NetworkAdapterConfiguration. |
| `NetworkAdapters` | [`SnapshotResult<NetworkAdapterSnapshot[]>?`](NetworkAdapterSnapshot.md) | Network adapter snapshot results. Maps to Win32_NetworkAdapter. |
| `OperatingSystem` | [`SnapshotResult<OperatingSystemSnapshot>?`](OperatingSystemSnapshot.md) | Operating system snapshot result. Maps to Win32_OperatingSystem. |
| `OSDescription` | `string?` | Operating system description (e.g. "Microsoft Windows 11 Pro"). |
| `OSVersion` | `string?` | Operating system version string. |
| `PhysicalMemory` | [`SnapshotResult<PhysicalMemorySnapshot[]>?`](PhysicalMemorySnapshot.md) | Physical memory snapshot results. Maps to Win32_PhysicalMemory. |
| `Printers` | [`SnapshotResult<PrinterSnapshot[]>?`](PrinterSnapshot.md) | Printer snapshot results. Maps to Win32_Printer. |
| `Processes` | [`SnapshotResult<ProcessSnapshot[]>?`](ProcessSnapshot.md) | Process snapshot results. Maps to Win32_Process. |
| `Processors` | [`SnapshotResult<ProcessorSnapshot[]>?`](ProcessorSnapshot.md) | Processor snapshot results. Maps to Win32_Processor. |
| `RuntimeDescription` | `string?` | Runtime framework description (e.g. ".NET 10.0.0"). |
| `Services` | [`SnapshotResult<ServiceSnapshot[]>?`](ServiceSnapshot.md) | Service snapshot results. Maps to Win32_Service. |
| `SoundDevices` | [`SnapshotResult<SoundDeviceSnapshot[]>?`](SoundDeviceSnapshot.md) | Sound device snapshot results. Maps to Win32_SoundDevice. |
| `StartupCommands` | [`SnapshotResult<StartupCommandSnapshot[]>?`](StartupCommandSnapshot.md) | Startup command snapshot results. Maps to Win32_StartupCommand. |
| `ThermalZones` | [`SnapshotResult<ThermalZoneSnapshot[]>?`](ThermalZoneSnapshot.md) | Thermal zone temperature snapshot results. Maps to MSAcpi_ThermalZoneTemperature. |
| `TimeZone` | [`SnapshotResult<TimeZoneSnapshot>?`](TimeZoneSnapshot.md) | Time zone snapshot result. Maps to Win32_TimeZone. |
| `UserAccounts` | [`SnapshotResult<UserAccountSnapshot[]>?`](UserAccountSnapshot.md) | User account snapshot results. Maps to Win32_UserAccount. |
| `VideoControllers` | [`SnapshotResult<VideoControllerSnapshot[]>?`](VideoControllerSnapshot.md) | Video controller (GPU) snapshot results. Maps to Win32_VideoController. |
| `Volumes` | [`SnapshotResult<VolumeSnapshot[]>?`](VolumeSnapshot.md) | Volume snapshot results. Maps to Win32_Volume. |

## Methods

### FromJson(string) { #fromjson-string }

```csharp
public static MachineSnapshot FromJson(string json)
```

Reads a snapshot that [`ToJson`](#tojson) wrote, for example on another machine.

**Parameters**

- `json` - The JSON text.

**Returns**

The snapshot.

**Exceptions**

- `JsonException` - The text is not a snapshot.

### ToJson() { #tojson }

```csharp
public string ToJson()
```

Returns the snapshot as indented JSON, without the values that are `null`. To write to a stream or with other options, use [`AkiraJsonContext`](AkiraJsonContext.md).

**Returns**

The JSON text.

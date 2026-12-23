---
hide:
  - toc
---

# Vaporsoft.Akira

The snapshots, the options and everything that all platforms share.

## Main types

| Type | Description |
| --- | --- |
| [AkiraJsonContext](AkiraJsonContext.md) | Source-generated JSON serialization context for all Akira snapshot types. |
| [IMachineSnapshotCollector](IMachineSnapshotCollector.md) | Collects the snapshots available on the current platform into one [`MachineSnapshot`](MachineSnapshot.md). |
| [ISnapshotProvider&lt;TSnapshot&gt;](ISnapshotProvider.md) | Defines a provider that collects a typed system snapshot. |
| [MachineSnapshotCollectorBase](MachineSnapshotCollectorBase.md) | Runs the providers of a platform package and combines their results into one [`MachineSnapshot`](MachineSnapshot.md). |
| [MachineSnapshotOptions](MachineSnapshotOptions.md) | Controls what a [`MachineSnapshot`](MachineSnapshot.md) includes: which types, values that often hold secrets, such as passwords and access tokens, and values that need administrator or root rights. |
| [MachineSnapshotProviders](MachineSnapshotProviders.md) | The providers that collect each part of a [`MachineSnapshot`](MachineSnapshot.md). |
| [SnapshotResult&lt;T&gt;](SnapshotResult.md) | Wraps the result of a snapshot collection attempt with metadata, timing, and error information. |
| [SnapshotTypes](SnapshotTypes.md) | Selects which parts of a [`MachineSnapshot`](MachineSnapshot.md) to collect. |

## Snapshots

| Type | Description |
| --- | --- |
| [BaseBoardSnapshot](BaseBoardSnapshot.md) | Snapshot of the system baseboard (motherboard). |
| [BatterySnapshot](BatterySnapshot.md) | Snapshot of a battery. |
| [BiosSnapshot](BiosSnapshot.md) | Snapshot of the system BIOS. |
| [ComputerSystemProductSnapshot](ComputerSystemProductSnapshot.md) | Snapshot of the computer system product. |
| [ComputerSystemSnapshot](ComputerSystemSnapshot.md) | Snapshot of the computer system. |
| [DesktopMonitorSnapshot](DesktopMonitorSnapshot.md) | Snapshot of a desktop monitor. |
| [DiskDriveSnapshot](DiskDriveSnapshot.md) | Snapshot of a physical disk drive. |
| [DiskPartitionSnapshot](DiskPartitionSnapshot.md) | Snapshot of a disk partition. |
| [EnvironmentVariableSnapshot](EnvironmentVariableSnapshot.md) | Snapshot of an environment variable. |
| [FanSnapshot](FanSnapshot.md) | Snapshot of a cooling fan. |
| [LogicalDiskSnapshot](LogicalDiskSnapshot.md) | Snapshot of a logical disk volume. |
| [MachineSnapshot](MachineSnapshot.md) | A serializable master snapshot that wraps all individual snapshots together with machine identification, timestamps, and collection metadata. |
| [NetworkAdapterConfigurationSnapshot](NetworkAdapterConfigurationSnapshot.md) | Snapshot of a network adapter configuration. |
| [NetworkAdapterSnapshot](NetworkAdapterSnapshot.md) | Snapshot of a network adapter. |
| [OperatingSystemSnapshot](OperatingSystemSnapshot.md) | Snapshot of the operating system. |
| [PhysicalMemorySnapshot](PhysicalMemorySnapshot.md) | Snapshot of a physical memory module. |
| [PrinterSnapshot](PrinterSnapshot.md) | Snapshot of a printer. |
| [ProcessSnapshot](ProcessSnapshot.md) | Snapshot of a running process. |
| [ProcessorSnapshot](ProcessorSnapshot.md) | Snapshot of a processor. |
| [ServiceSnapshot](ServiceSnapshot.md) | Snapshot of a Windows service. |
| [SoundDeviceSnapshot](SoundDeviceSnapshot.md) | Snapshot of a sound device. |
| [StartupCommandSnapshot](StartupCommandSnapshot.md) | Snapshot of a startup command. |
| [ThermalZoneSnapshot](ThermalZoneSnapshot.md) | Snapshot of a thermal zone temperature. |
| [TimeZoneSnapshot](TimeZoneSnapshot.md) | Snapshot of the time zone configuration. |
| [UserAccountSnapshot](UserAccountSnapshot.md) | Snapshot of a user account. |
| [VideoControllerSnapshot](VideoControllerSnapshot.md) | Snapshot of a video controller (GPU). |
| [VolumeSnapshot](VolumeSnapshot.md) | Snapshot of a storage volume. |

## Codes

| Type | Description |
| --- | --- |
| [AcceleratorCapability](AcceleratorCapability.md) | What the accelerator of a video adapter can do. |
| [Availability](Availability.md) | Whether a device is working and how much power it uses. |
| [BatteryChemistry](BatteryChemistry.md) | What a battery is made of. |
| [BatteryStatus](BatteryStatus.md) | What a battery is doing. |
| [ChassisState](ChassisState.md) | The state of the case, its power supply or its temperature when the computer last started. |
| [ComputerPowerState](ComputerPowerState.md) | The power state of a computer. |
| [CpuStatus](CpuStatus.md) | Whether a processor is in use. |
| [DataExecutionPreventionPolicy](DataExecutionPreventionPolicy.md) | Which programs Windows protects with Data Execution Prevention. |
| [DeviceProblem](DeviceProblem.md) | Why a device does not work. |
| [DiskCapability](DiskCapability.md) | What a disk drive can do. |
| [DisplayType](DisplayType.md) | The kind of a monitor. |
| [DomainRole](DomainRole.md) | The role of a computer in a Windows domain. |
| [ExtendedPrinterErrorState](ExtendedPrinterErrorState.md) | The error that a printer reports, in more detail. |
| [HardwareSecurityStatus](HardwareSecurityStatus.md) | The setting of a password or button that the firmware protects. |
| [IgmpLevel](IgmpLevel.md) | How far a network connection supports multicast. |
| [MemoryFormFactor](MemoryFormFactor.md) | The shape of a memory module. |
| [MemoryType](MemoryType.md) | The kind of memory, as WMI defines it. |
| [NetConnectionStatus](NetConnectionStatus.md) | The state of a network connection. |
| [NetbiosOption](NetbiosOption.md) | Whether NetBIOS over TCP/IP is used. |
| [NetworkAdapterType](NetworkAdapterType.md) | The network technology of an adapter. |
| [OSType](OSType.md) | The family of an operating system. |
| [PCSystemType](PCSystemType.md) | What kind of computer it is. |
| [PowerManagementCapability](PowerManagementCapability.md) | What a device can do to save power. |
| [PrinterCapability](PrinterCapability.md) | What a printer can do. |
| [PrinterErrorState](PrinterErrorState.md) | The error that a printer reports. |
| [PrinterStatus](PrinterStatus.md) | What a printer is doing. |
| [ProcessorArchitecture](ProcessorArchitecture.md) | The instruction set of a processor. |
| [ProcessorType](ProcessorType.md) | What a processor is for. |
| [ProductType](ProductType.md) | Whether an operating system is meant for a workstation or a server. |
| [ResetCapability](ResetCapability.md) | Whether the reset button of a computer works. |
| [ScanMode](ScanMode.md) | How a display draws its lines. |
| [SidType](SidType.md) | What a security identifier (SID) stands for. |
| [SmbiosMemoryType](SmbiosMemoryType.md) | The kind of memory, as the firmware reports it. |
| [StatusInfo](StatusInfo.md) | Whether a logical device is enabled. |
| [StorageAccess](StorageAccess.md) | How a disk or volume can be accessed. |
| [VideoArchitecture](VideoArchitecture.md) | The graphics standard of a video adapter. |
| [VideoMemoryType](VideoMemoryType.md) | The kind of memory of a video adapter. |
| [WakeUpType](WakeUpType.md) | What switched the computer on. |

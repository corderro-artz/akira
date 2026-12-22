namespace Vaporsoft.Akira;

/// <summary>
/// The providers that collect each part of a <see cref="MachineSnapshot"/>. The part of a provider
/// that is <c>null</c> is not collected.
/// </summary>
public sealed class MachineSnapshotProviders
{
    /// <summary>Provider for <see cref="MachineSnapshot.BIOS"/>.</summary>
    public ISnapshotProvider<BIOSSnapshot>? BIOS { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.BaseBoard"/>.</summary>
    public ISnapshotProvider<BaseBoardSnapshot>? BaseBoard { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.Batteries"/>.</summary>
    public ISnapshotProvider<BatterySnapshot[]>? Batteries { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.ComputerSystem"/>.</summary>
    public ISnapshotProvider<ComputerSystemSnapshot>? ComputerSystem { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.ComputerSystemProduct"/>.</summary>
    public ISnapshotProvider<ComputerSystemProductSnapshot>? ComputerSystemProduct { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.DesktopMonitors"/>.</summary>
    public ISnapshotProvider<DesktopMonitorSnapshot[]>? DesktopMonitors { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.DiskDrives"/>.</summary>
    public ISnapshotProvider<DiskDriveSnapshot[]>? DiskDrives { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.DiskPartitions"/>.</summary>
    public ISnapshotProvider<DiskPartitionSnapshot[]>? DiskPartitions { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.EnvironmentVariables"/>.</summary>
    public ISnapshotProvider<EnvironmentSnapshot[]>? EnvironmentVariables { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.Fans"/>.</summary>
    public ISnapshotProvider<FanSnapshot[]>? Fans { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.LogicalDisks"/>.</summary>
    public ISnapshotProvider<LogicalDiskSnapshot[]>? LogicalDisks { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.NetworkAdapters"/>.</summary>
    public ISnapshotProvider<NetworkAdapterSnapshot[]>? NetworkAdapters { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.NetworkAdapterConfigurations"/>.</summary>
    public ISnapshotProvider<NetworkAdapterConfigurationSnapshot[]>? NetworkAdapterConfigurations { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.OperatingSystem"/>.</summary>
    public ISnapshotProvider<OperatingSystemSnapshot>? OperatingSystem { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.PhysicalMemory"/>.</summary>
    public ISnapshotProvider<PhysicalMemorySnapshot[]>? PhysicalMemory { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.Printers"/>.</summary>
    public ISnapshotProvider<PrinterSnapshot[]>? Printers { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.Processors"/>.</summary>
    public ISnapshotProvider<ProcessorSnapshot[]>? Processors { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.Processes"/>.</summary>
    public ISnapshotProvider<ProcessSnapshot[]>? Processes { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.Services"/>.</summary>
    public ISnapshotProvider<ServiceSnapshot[]>? Services { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.SoundDevices"/>.</summary>
    public ISnapshotProvider<SoundDeviceSnapshot[]>? SoundDevices { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.StartupCommands"/>.</summary>
    public ISnapshotProvider<StartupCommandSnapshot[]>? StartupCommands { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.ThermalZones"/>.</summary>
    public ISnapshotProvider<ThermalZoneTemperatureSnapshot[]>? ThermalZones { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.TimeZone"/>.</summary>
    public ISnapshotProvider<TimeZoneSnapshot>? TimeZone { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.UserAccounts"/>.</summary>
    public ISnapshotProvider<UserAccountSnapshot[]>? UserAccounts { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.VideoControllers"/>.</summary>
    public ISnapshotProvider<VideoControllerSnapshot[]>? VideoControllers { get; init; }

    /// <summary>Provider for <see cref="MachineSnapshot.Volumes"/>.</summary>
    public ISnapshotProvider<VolumeSnapshot[]>? Volumes { get; init; }
}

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

    /// <summary>Returns only the providers of the given types, or <c>null</c> if there are none.</summary>
    internal MachineSnapshotProviders? Select(SnapshotTypes types)
    {
        var isEmpty = true;
        var selected = new MachineSnapshotProviders
        {
            BIOS = Pick(SnapshotTypes.BIOS, BIOS),
            BaseBoard = Pick(SnapshotTypes.BaseBoard, BaseBoard),
            Batteries = Pick(SnapshotTypes.Batteries, Batteries),
            ComputerSystem = Pick(SnapshotTypes.ComputerSystem, ComputerSystem),
            ComputerSystemProduct = Pick(SnapshotTypes.ComputerSystemProduct, ComputerSystemProduct),
            DesktopMonitors = Pick(SnapshotTypes.DesktopMonitors, DesktopMonitors),
            DiskDrives = Pick(SnapshotTypes.DiskDrives, DiskDrives),
            DiskPartitions = Pick(SnapshotTypes.DiskPartitions, DiskPartitions),
            EnvironmentVariables = Pick(SnapshotTypes.EnvironmentVariables, EnvironmentVariables),
            Fans = Pick(SnapshotTypes.Fans, Fans),
            LogicalDisks = Pick(SnapshotTypes.LogicalDisks, LogicalDisks),
            NetworkAdapters = Pick(SnapshotTypes.NetworkAdapters, NetworkAdapters),
            NetworkAdapterConfigurations = Pick(SnapshotTypes.NetworkAdapterConfigurations, NetworkAdapterConfigurations),
            OperatingSystem = Pick(SnapshotTypes.OperatingSystem, OperatingSystem),
            PhysicalMemory = Pick(SnapshotTypes.PhysicalMemory, PhysicalMemory),
            Printers = Pick(SnapshotTypes.Printers, Printers),
            Processors = Pick(SnapshotTypes.Processors, Processors),
            Processes = Pick(SnapshotTypes.Processes, Processes),
            Services = Pick(SnapshotTypes.Services, Services),
            SoundDevices = Pick(SnapshotTypes.SoundDevices, SoundDevices),
            StartupCommands = Pick(SnapshotTypes.StartupCommands, StartupCommands),
            ThermalZones = Pick(SnapshotTypes.ThermalZones, ThermalZones),
            TimeZone = Pick(SnapshotTypes.TimeZone, TimeZone),
            UserAccounts = Pick(SnapshotTypes.UserAccounts, UserAccounts),
            VideoControllers = Pick(SnapshotTypes.VideoControllers, VideoControllers),
            Volumes = Pick(SnapshotTypes.Volumes, Volumes),
        };
        return isEmpty ? null : selected;

        ISnapshotProvider<T>? Pick<T>(SnapshotTypes type, ISnapshotProvider<T>? provider)
        {
            if (provider is null || !types.HasFlag(type))
                return null;

            isEmpty = false;
            return provider;
        }
    }
}

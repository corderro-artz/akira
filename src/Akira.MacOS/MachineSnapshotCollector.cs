namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Collects a <see cref="MachineSnapshot"/> from the kernel, the drivers and the system
/// libraries. Printers, and details of other users, need root.
/// </summary>
/// <param name="options">What to include, or <c>null</c> for the defaults.</param>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class MachineSnapshotCollector(MachineSnapshotOptions? options = null, IMacOSSystem? system = null)
    : MachineSnapshotCollectorBase(options)
{
    /// <summary>The system that all providers read.</summary>
    private readonly IMacOSSystem _system = system ?? new MacOSSystem();

    /// <inheritdoc />
    protected override SnapshotTypes ProtectedTypes => SnapshotTypes.Printers | SnapshotTypes.Processes
        | SnapshotTypes.StartupCommands;

    /// <inheritdoc />
    protected override MachineSnapshotProviders CreateProviders(MachineSnapshotOptions options) => new()
    {
        Bios = new BiosSnapshotProvider(_system),
        BaseBoard = new BaseBoardSnapshotProvider(_system),
        Batteries = new BatterySnapshotProvider(_system),
        ComputerSystem = new ComputerSystemSnapshotProvider(_system),
        ComputerSystemProduct = new ComputerSystemProductSnapshotProvider(_system),
        DesktopMonitors = new DesktopMonitorSnapshotProvider(_system),
        DiskDrives = new DiskDriveSnapshotProvider(_system),
        DiskPartitions = new DiskPartitionSnapshotProvider(_system),
        EnvironmentVariables = new EnvironmentVariableSnapshotProvider(_system, options.IncludeEnvironmentValues),
        Fans = new FanSnapshotProvider(_system),
        LogicalDisks = new LogicalDiskSnapshotProvider(_system),
        NetworkAdapters = new NetworkAdapterSnapshotProvider(_system),
        NetworkAdapterConfigurations = new NetworkAdapterConfigurationSnapshotProvider(_system),
        OperatingSystem = new OperatingSystemSnapshotProvider(_system),
        PhysicalMemory = new PhysicalMemorySnapshotProvider(_system),
        Printers = new PrinterSnapshotProvider(_system),
        Processors = new ProcessorSnapshotProvider(_system),
        Processes = new ProcessSnapshotProvider(_system, options.IncludeProcessCommandLines),
        Services = new ServiceSnapshotProvider(_system),
        SoundDevices = new SoundDeviceSnapshotProvider(_system),
        StartupCommands = new StartupCommandSnapshotProvider(_system),
        ThermalZones = new ThermalZoneSnapshotProvider(_system),
        TimeZone = new TimeZoneSnapshotProvider(_system),
        UserAccounts = new UserAccountSnapshotProvider(_system),
        VideoControllers = new VideoControllerSnapshotProvider(_system),
        Volumes = new VolumeSnapshotProvider(_system),
    };
}

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// Collects a complete <see cref="MachineSnapshot"/> from WMI. The path and command line of other
/// users' processes, and temperatures on some machines, need administrator rights.
/// </summary>
/// <param name="executor">Runs the WMI queries.</param>
/// <param name="options">What to include, or <c>null</c> for the defaults.</param>
public sealed class MachineSnapshotCollector(IWmiQueryExecutor executor, MachineSnapshotOptions? options = null)
    : MachineSnapshotCollectorBase(options)
{
    /// <inheritdoc />
    protected override MachineSnapshotProviders CreateProviders(MachineSnapshotOptions options) => new()
    {
        BIOS = new BIOSSnapshotProvider(executor),
        BaseBoard = new BaseBoardSnapshotProvider(executor),
        Batteries = new BatterySnapshotProvider(executor),
        ComputerSystem = new ComputerSystemSnapshotProvider(executor),
        ComputerSystemProduct = new ComputerSystemProductSnapshotProvider(executor),
        DesktopMonitors = new DesktopMonitorSnapshotProvider(executor),
        DiskDrives = new DiskDriveSnapshotProvider(executor),
        DiskPartitions = new DiskPartitionSnapshotProvider(executor),
        EnvironmentVariables = new EnvironmentSnapshotProvider(executor, options.IncludeEnvironmentValues),
        Fans = new FanSnapshotProvider(executor),
        LogicalDisks = new LogicalDiskSnapshotProvider(executor),
        NetworkAdapters = new NetworkAdapterSnapshotProvider(executor),
        NetworkAdapterConfigurations = new NetworkAdapterConfigurationSnapshotProvider(executor),
        OperatingSystem = new OperatingSystemSnapshotProvider(executor),
        PhysicalMemory = new PhysicalMemorySnapshotProvider(executor),
        Printers = new PrinterSnapshotProvider(executor),
        Processors = new ProcessorSnapshotProvider(executor),
        Processes = new ProcessSnapshotProvider(executor, options.IncludeProcessCommandLines),
        Services = new ServiceSnapshotProvider(executor),
        SoundDevices = new SoundDeviceSnapshotProvider(executor),
        StartupCommands = new StartupCommandSnapshotProvider(executor),
        ThermalZones = new ThermalZoneTemperatureSnapshotProvider(executor),
        TimeZone = new TimeZoneSnapshotProvider(executor),
        UserAccounts = new UserAccountSnapshotProvider(executor),
        VideoControllers = new VideoControllerSnapshotProvider(executor),
        Volumes = new VolumeSnapshotProvider(executor),
    };

    /// <inheritdoc />
    protected override MachineSnapshotProviders CreateProtectedProviders(MachineSnapshotOptions options) => new()
    {
        Processes = new ProcessSnapshotProvider(executor, options.IncludeProcessCommandLines),
        ThermalZones = new ThermalZoneTemperatureSnapshotProvider(executor),
    };
}

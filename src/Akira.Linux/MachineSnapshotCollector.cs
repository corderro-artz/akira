namespace Vaporsoft.Akira.Linux;

/// <summary>
/// Collects a complete <see cref="MachineSnapshot"/> from /proc, /sys and /etc. Serial numbers,
/// memory modules, printers, and details of other users need root.
/// </summary>
/// <param name="system">The system to read.</param>
/// <param name="options">What to include, or <c>null</c> for the defaults.</param>
public sealed class MachineSnapshotCollector(ILinuxSystem system, MachineSnapshotOptions? options = null)
    : MachineSnapshotCollectorBase(options)
{
    /// <inheritdoc />
    protected override MachineSnapshotProviders CreateProviders(MachineSnapshotOptions options) => new()
    {
        BIOS = new BIOSSnapshotProvider(system),
        BaseBoard = new BaseBoardSnapshotProvider(system),
        Batteries = new BatterySnapshotProvider(system),
        ComputerSystem = new ComputerSystemSnapshotProvider(system),
        ComputerSystemProduct = new ComputerSystemProductSnapshotProvider(system),
        DesktopMonitors = new DesktopMonitorSnapshotProvider(system),
        DiskDrives = new DiskDriveSnapshotProvider(system),
        DiskPartitions = new DiskPartitionSnapshotProvider(system),
        EnvironmentVariables = new EnvironmentSnapshotProvider(system, options.IncludeEnvironmentValues),
        Fans = new FanSnapshotProvider(system),
        LogicalDisks = new LogicalDiskSnapshotProvider(system),
        NetworkAdapters = new NetworkAdapterSnapshotProvider(system),
        NetworkAdapterConfigurations = new NetworkAdapterConfigurationSnapshotProvider(system),
        OperatingSystem = new OperatingSystemSnapshotProvider(system),
        PhysicalMemory = new PhysicalMemorySnapshotProvider(system),
        Printers = new PrinterSnapshotProvider(system),
        Processors = new ProcessorSnapshotProvider(system),
        Processes = new ProcessSnapshotProvider(system, options.IncludeProcessCommandLines),
        Services = new ServiceSnapshotProvider(system),
        SoundDevices = new SoundDeviceSnapshotProvider(system),
        StartupCommands = new StartupCommandSnapshotProvider(system),
        ThermalZones = new ThermalZoneTemperatureSnapshotProvider(system),
        TimeZone = new TimeZoneSnapshotProvider(system),
        UserAccounts = new UserAccountSnapshotProvider(system),
        VideoControllers = new VideoControllerSnapshotProvider(system),
        Volumes = new VolumeSnapshotProvider(system),
    };

    /// <inheritdoc />
    protected override MachineSnapshotProviders CreateProtectedProviders(MachineSnapshotOptions options) => new()
    {
        BIOS = new BIOSSnapshotProvider(system),
        BaseBoard = new BaseBoardSnapshotProvider(system),
        ComputerSystemProduct = new ComputerSystemProductSnapshotProvider(system),
        PhysicalMemory = new PhysicalMemorySnapshotProvider(system),
        Printers = new PrinterSnapshotProvider(system),
        Processes = new ProcessSnapshotProvider(system, options.IncludeProcessCommandLines),
        StartupCommands = new StartupCommandSnapshotProvider(system),
    };
}

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// Collects a <see cref="MachineSnapshot"/> from WMI. The path and command line of other
/// users' processes, and temperatures on some machines, need administrator rights.
/// </summary>
/// <param name="options">What to include, or <c>null</c> for the defaults.</param>
/// <param name="executor">Runs the WMI queries, or <c>null</c> for WMI itself.</param>
public sealed class MachineSnapshotCollector(MachineSnapshotOptions? options = null, IWmiQueryExecutor? executor = null)
    : MachineSnapshotCollectorBase(options)
{
    /// <summary>Runs the queries of all providers.</summary>
    private readonly IWmiQueryExecutor _executor = executor ?? new WmiQueryExecutor();

    /// <summary>Use native display data only for the actual machine, not an injected WMI fixture.</summary>
    private readonly bool _nativeDisplay = executor is null;

    /// <inheritdoc />
    protected override SnapshotTypes ProtectedTypes => SnapshotTypes.Processes | SnapshotTypes.ThermalZones;

    /// <inheritdoc />
    protected override MachineSnapshotProviders CreateProviders(MachineSnapshotOptions options) => new()
    {
        Bios = new BiosSnapshotProvider(_executor),
        BaseBoard = new BaseBoardSnapshotProvider(_executor),
        Batteries = new BatterySnapshotProvider(_executor),
        ComputerSystem = new ComputerSystemSnapshotProvider(_executor),
        ComputerSystemProduct = new ComputerSystemProductSnapshotProvider(_executor),
        DesktopMonitors = new DesktopMonitorSnapshotProvider(_nativeDisplay ? null : _executor),
        DiskDrives = new DiskDriveSnapshotProvider(_executor),
        DiskPartitions = new DiskPartitionSnapshotProvider(_executor),
        EnvironmentVariables = new EnvironmentVariableSnapshotProvider(_executor, options.IncludeEnvironmentValues),
        Fans = new FanSnapshotProvider(_executor),
        LogicalDisks = new LogicalDiskSnapshotProvider(_executor),
        NetworkAdapters = new NetworkAdapterSnapshotProvider(_executor),
        NetworkAdapterConfigurations = new NetworkAdapterConfigurationSnapshotProvider(_executor),
        OperatingSystem = new OperatingSystemSnapshotProvider(_executor),
        PhysicalMemory = new PhysicalMemorySnapshotProvider(_executor),
        Printers = new PrinterSnapshotProvider(_executor),
        Processors = new ProcessorSnapshotProvider(_executor),
        Processes = new ProcessSnapshotProvider(_executor, options.IncludeProcessCommandLines),
        Services = new ServiceSnapshotProvider(_executor),
        SoundDevices = new SoundDeviceSnapshotProvider(_executor),
        StartupCommands = new StartupCommandSnapshotProvider(_executor),
        ThermalZones = new ThermalZoneSnapshotProvider(_executor),
        TimeZone = new TimeZoneSnapshotProvider(_executor),
        UserAccounts = new UserAccountSnapshotProvider(_executor),
        VideoControllers = new VideoControllerSnapshotProvider(_nativeDisplay ? null : _executor),
        Volumes = new VolumeSnapshotProvider(_executor),
    };
}

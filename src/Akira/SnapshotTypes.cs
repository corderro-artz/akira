namespace Vaporsoft.Akira;

/// <summary>
/// Selects which parts of a <see cref="MachineSnapshot"/> to collect. Combine types and categories
/// with <c>|</c>. Each type is named after its <see cref="MachineSnapshot"/> property and is in
/// exactly one category.
/// </summary>
[Flags]
public enum SnapshotTypes : long
{
    /// <summary>Nothing except the metadata of the snapshot.</summary>
    None = 0,

    // ── Types ─────────────────────────────────────────────────────────

    /// <summary>Selects <see cref="MachineSnapshot.Bios"/>.</summary>
    Bios = 1L << 0,

    /// <summary>Selects <see cref="MachineSnapshot.BaseBoard"/>.</summary>
    BaseBoard = 1L << 1,

    /// <summary>Selects <see cref="MachineSnapshot.Batteries"/>.</summary>
    Batteries = 1L << 2,

    /// <summary>Selects <see cref="MachineSnapshot.ComputerSystem"/>.</summary>
    ComputerSystem = 1L << 3,

    /// <summary>Selects <see cref="MachineSnapshot.ComputerSystemProduct"/>.</summary>
    ComputerSystemProduct = 1L << 4,

    /// <summary>Selects <see cref="MachineSnapshot.DesktopMonitors"/>.</summary>
    DesktopMonitors = 1L << 5,

    /// <summary>Selects <see cref="MachineSnapshot.DiskDrives"/>.</summary>
    DiskDrives = 1L << 6,

    /// <summary>Selects <see cref="MachineSnapshot.DiskPartitions"/>.</summary>
    DiskPartitions = 1L << 7,

    /// <summary>Selects <see cref="MachineSnapshot.EnvironmentVariables"/>.</summary>
    EnvironmentVariables = 1L << 8,

    /// <summary>Selects <see cref="MachineSnapshot.Fans"/>.</summary>
    Fans = 1L << 9,

    /// <summary>Selects <see cref="MachineSnapshot.LogicalDisks"/>.</summary>
    LogicalDisks = 1L << 10,

    /// <summary>Selects <see cref="MachineSnapshot.NetworkAdapters"/>.</summary>
    NetworkAdapters = 1L << 11,

    /// <summary>Selects <see cref="MachineSnapshot.NetworkAdapterConfigurations"/>.</summary>
    NetworkAdapterConfigurations = 1L << 12,

    /// <summary>Selects <see cref="MachineSnapshot.OperatingSystem"/>.</summary>
    OperatingSystem = 1L << 13,

    /// <summary>Selects <see cref="MachineSnapshot.PhysicalMemory"/>.</summary>
    PhysicalMemory = 1L << 14,

    /// <summary>Selects <see cref="MachineSnapshot.Printers"/>.</summary>
    Printers = 1L << 15,

    /// <summary>Selects <see cref="MachineSnapshot.Processors"/>.</summary>
    Processors = 1L << 16,

    /// <summary>Selects <see cref="MachineSnapshot.Processes"/>.</summary>
    Processes = 1L << 17,

    /// <summary>Selects <see cref="MachineSnapshot.Services"/>.</summary>
    Services = 1L << 18,

    /// <summary>Selects <see cref="MachineSnapshot.SoundDevices"/>.</summary>
    SoundDevices = 1L << 19,

    /// <summary>Selects <see cref="MachineSnapshot.StartupCommands"/>.</summary>
    StartupCommands = 1L << 20,

    /// <summary>Selects <see cref="MachineSnapshot.ThermalZones"/>.</summary>
    ThermalZones = 1L << 21,

    /// <summary>Selects <see cref="MachineSnapshot.TimeZone"/>.</summary>
    TimeZone = 1L << 22,

    /// <summary>Selects <see cref="MachineSnapshot.UserAccounts"/>.</summary>
    UserAccounts = 1L << 23,

    /// <summary>Selects <see cref="MachineSnapshot.VideoControllers"/>.</summary>
    VideoControllers = 1L << 24,

    /// <summary>Selects <see cref="MachineSnapshot.Volumes"/>.</summary>
    Volumes = 1L << 25,

    // ── Categories ────────────────────────────────────────────────────

    /// <summary>The parts and the firmware of the machine.</summary>
    Hardware = Bios | BaseBoard | ComputerSystem | ComputerSystemProduct
        | PhysicalMemory | Processors | VideoControllers,

    /// <summary>Batteries, fans and temperatures.</summary>
    Sensors = Batteries | Fans | ThermalZones,

    /// <summary>Disks, and the partitions and file systems on them.</summary>
    Storage = DiskDrives | DiskPartitions | LogicalDisks | Volumes,

    /// <summary>Network adapters and their settings.</summary>
    Network = NetworkAdapters | NetworkAdapterConfigurations,

    /// <summary>Monitors, printers and sound devices.</summary>
    Peripherals = DesktopMonitors | Printers | SoundDevices,

    /// <summary>The operating system, its settings and its user accounts.</summary>
    System = EnvironmentVariables | OperatingSystem | TimeZone | UserAccounts,

    /// <summary>Running programs, services, and programs that start with the system.</summary>
    Software = Processes | Services | StartupCommands,

    /// <summary>Every type.</summary>
    All = Hardware | Sensors | Storage | Network | Peripherals | System | Software,
}

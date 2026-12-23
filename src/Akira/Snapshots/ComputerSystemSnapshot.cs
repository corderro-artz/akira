namespace Vaporsoft.Akira;

/// <summary>
/// Snapshot of the computer system. Maps to Win32_ComputerSystem.
/// </summary>
public sealed class ComputerSystemSnapshot
{
    /// <summary>Whether the firmware has an administrator password.</summary>
    public HardwareSecurityStatus? AdminPasswordStatus { get; init; }

    /// <summary>Whether the pagefile is automatically managed.</summary>
    public bool? AutomaticManagedPagefile { get; init; }

    /// <summary>Whether the automatic reset boot option is enabled.</summary>
    public bool? AutomaticResetBootOption { get; init; }

    /// <summary>Whether the automatic reset is enabled.</summary>
    public bool? AutomaticResetCapability { get; init; }

    /// <summary>System action to take when the boot count limit is reached.</summary>
    public ushort? BootOptionOnLimit { get; init; }

    /// <summary>System action to take when the watchdog timer reaches the limit.</summary>
    public ushort? BootOptionOnWatchDog { get; init; }

    /// <summary>Whether a boot ROM is supported.</summary>
    public bool? BootRomSupported { get; init; }

    /// <summary>Array of boot status values from the last system boot.</summary>
    public ushort[]? BootStatus { get; init; }

    /// <summary>Status of the system at the last boot (e.g. "Normal boot").</summary>
    public string? BootupState { get; init; }

    /// <summary>Short description of the computer system.</summary>
    public string? Caption { get; init; }

    /// <summary>State of the case when the computer last started.</summary>
    public ChassisState? ChassisBootupState { get; init; }

    /// <summary>Stock-keeping unit number of the chassis.</summary>
    public string? ChassisSkuNumber { get; init; }

    /// <summary>Name of the first concrete class in the inheritance chain.</summary>
    public string? CreationClassName { get; init; }

    /// <summary>Amount of time the unitary computer system is offset from UTC.</summary>
    public short? CurrentTimeZone { get; init; }

    /// <summary>Whether daylight saving time is currently in effect.</summary>
    public bool? DaylightInEffect { get; init; }

    /// <summary>Description of the computer system.</summary>
    public string? Description { get; init; }

    /// <summary>DNS host name of the local computer.</summary>
    public string? DnsHostName { get; init; }

    /// <summary>Name of the domain to which the computer belongs.</summary>
    public string? Domain { get; init; }

    /// <summary>Role of the computer in a Windows domain.</summary>
    public DomainRole? DomainRole { get; init; }

    /// <summary>Whether daylight savings mode is enabled.</summary>
    public bool? EnableDaylightSavingsTime { get; init; }

    /// <summary>Whether the reset button on the front works.</summary>
    public HardwareSecurityStatus? FrontPanelResetStatus { get; init; }

    /// <summary>Whether a hypervisor is present.</summary>
    public bool? HypervisorPresent { get; init; }

    /// <summary>Whether an infrared (IR) port is available on the system.</summary>
    public bool? InfraredSupported { get; init; }

    /// <summary>Data needed to find an initial load device or boot service.</summary>
    public string[]? InitialLoadInfo { get; init; }

    /// <summary>Date and time the computer system was installed.</summary>
    public DateTime? InstallDate { get; init; }

    /// <summary>Whether the firmware has a keyboard password.</summary>
    public HardwareSecurityStatus? KeyboardPasswordStatus { get; init; }

    /// <summary>Data for the last attempted load of the operating system.</summary>
    public string? LastLoadInfo { get; init; }

    /// <summary>Manufacturer of the computer system.</summary>
    public string? Manufacturer { get; init; }

    /// <summary>Product name of the computer system.</summary>
    public string? Model { get; init; }

    /// <summary>Name of the computer system.</summary>
    public string? Name { get; init; }

    /// <summary>Identifies how the computer system name is generated.</summary>
    public string? NameFormat { get; init; }

    /// <summary>Whether network server mode is enabled.</summary>
    public bool? NetworkServerModeEnabled { get; init; }

    /// <summary>Number of logical processors available on the computer.</summary>
    public uint? NumberOfLogicalProcessors { get; init; }

    /// <summary>Number of physical processors currently installed.</summary>
    public uint? NumberOfProcessors { get; init; }

    /// <summary>OEM logo bitmap data.</summary>
    public byte[]? OemLogoBitmap { get; init; }

    /// <summary>Array of free-form OEM-defined strings.</summary>
    public string[]? OemStringArray { get; init; }

    /// <summary>Whether the computer is part of a domain (true) or workgroup (false).</summary>
    public bool? PartOfDomain { get; init; }

    /// <summary>Time delay in milliseconds before a reboot is initiated after a system power cycle.</summary>
    public long? PauseAfterReset { get; init; }

    /// <summary>What kind of computer it is.</summary>
    public PCSystemType? PCSystemType { get; init; }

    /// <summary>What kind of computer it is, including tablets.</summary>
    public PCSystemType? PCSystemTypeEx { get; init; }

    /// <summary>What the device can do to save power.</summary>
    public PowerManagementCapability[]? PowerManagementCapabilities { get; init; }

    /// <summary>Whether the device supports power management.</summary>
    public bool? PowerManagementSupported { get; init; }

    /// <summary>Whether the firmware asks for a password when the computer starts.</summary>
    public HardwareSecurityStatus? PowerOnPasswordStatus { get; init; }

    /// <summary>Current power state of the computer.</summary>
    public ComputerPowerState? PowerState { get; init; }

    /// <summary>State of the power supply when the computer last started.</summary>
    public ChassisState? PowerSupplyState { get; init; }

    /// <summary>Contact information for the primary system owner.</summary>
    public string? PrimaryOwnerContact { get; init; }

    /// <summary>Name of the primary system owner.</summary>
    public string? PrimaryOwnerName { get; init; }

    /// <summary>Whether the reset button works.</summary>
    public ResetCapability? ResetCapability { get; init; }

    /// <summary>Number of automatic resets since the last intentional reset.</summary>
    public short? ResetCount { get; init; }

    /// <summary>Number of consecutive times a system reset is attempted.</summary>
    public short? ResetLimit { get; init; }

    /// <summary>Array of the system roles (e.g. "LM_Workstation", "LM_Server").</summary>
    public string[]? Roles { get; init; }

    /// <summary>Current status of the computer system.</summary>
    public string? Status { get; init; }

    /// <summary>Array of the support contact descriptions.</summary>
    public string[]? SupportContactDescription { get; init; }

    /// <summary>Family the computer belongs to, set by the manufacturer.</summary>
    public string? SystemFamily { get; init; }

    /// <summary>Stock-keeping unit number of the computer, which identifies its configuration for sale.</summary>
    public string? SystemSkuNumber { get; init; }

    /// <summary>Time to delay before starting the operating system, in seconds.</summary>
    public ushort? SystemStartupDelay { get; init; }

    /// <summary>Options for starting up the computer system.</summary>
    public string[]? SystemStartupOptions { get; init; }

    /// <summary>Index of the default start profile.</summary>
    public byte? SystemStartupSetting { get; init; }

    /// <summary>System architecture type (e.g. "x64-based PC").</summary>
    public string? SystemType { get; init; }

    /// <summary>State of the temperature when the computer last started.</summary>
    public ChassisState? ThermalState { get; init; }

    /// <summary>Total amount of physical memory available to the OS in bytes.</summary>
    public ulong? TotalPhysicalMemory { get; init; }

    /// <summary>Name of the currently logged-on user (DOMAIN\username).</summary>
    public string? UserName { get; init; }

    /// <summary>What switched the computer on.</summary>
    public WakeUpType? WakeUpType { get; init; }

    /// <summary>Name of the workgroup (if the computer is not part of a domain).</summary>
    public string? Workgroup { get; init; }
}

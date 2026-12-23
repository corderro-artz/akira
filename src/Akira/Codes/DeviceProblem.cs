namespace Vaporsoft.Akira;

/// <summary>
/// Why a device does not work. The numbers are the error codes of the Windows Device Manager.
/// </summary>
public enum DeviceProblem
{
    /// <summary>The device works.</summary>
    None = 0,

    /// <summary>The device has no driver, or is not configured correctly.</summary>
    NotConfigured = 1,

    /// <summary>Windows could not load the driver.</summary>
    LoaderFailed = 2,

    /// <summary>The driver is damaged, or the system has too little memory.</summary>
    OutOfMemory = 3,

    /// <summary>The driver or the registry is damaged.</summary>
    WrongEntryType = 4,

    /// <summary>The driver needs a resource that Windows cannot manage.</summary>
    NoArbitrator = 5,

    /// <summary>The boot configuration conflicts with another device.</summary>
    BootConfigurationConflict = 6,

    /// <summary>A filter of the driver failed.</summary>
    FilterFailed = 7,

    /// <summary>The loader of the driver is missing.</summary>
    LoaderNotFound = 8,

    /// <summary>The firmware reports the resources of the device incorrectly.</summary>
    InvalidData = 9,

    /// <summary>The device could not start.</summary>
    FailedStart = 10,

    /// <summary>The device failed.</summary>
    FailedDevice = 11,

    /// <summary>There are not enough free resources for the device.</summary>
    ResourceConflict = 12,

    /// <summary>Windows could not check the resources of the device.</summary>
    ResourcesNotVerified = 13,

    /// <summary>The device works after a restart of the computer.</summary>
    NeedsRestart = 14,

    /// <summary>Windows probably had a problem when it searched for devices again.</summary>
    ReenumerationFailed = 15,

    /// <summary>Windows could not identify all resources of the device.</summary>
    PartialConfiguration = 16,

    /// <summary>The device asks for a resource type that Windows does not know.</summary>
    UnknownResource = 17,

    /// <summary>The driver has to be installed again.</summary>
    NeedsReinstall = 18,

    /// <summary>The configuration in the registry is incomplete or damaged.</summary>
    RegistryDamaged = 19,

    /// <summary>The loader for virtual device drivers failed.</summary>
    VirtualDriverFailed = 20,

    /// <summary>Windows is removing the device.</summary>
    BeingRemoved = 21,

    /// <summary>The device is switched off in Windows.</summary>
    Disabled = 22,

    /// <summary>The loader of the driver is not ready.</summary>
    LoaderNotReady = 23,

    /// <summary>The device is missing, does not work, or lacks a driver.</summary>
    NotPresent = 24,

    /// <summary>Windows is still setting up the device.</summary>
    SetupIncomplete = 25,

    /// <summary>Windows is still setting up the device.</summary>
    SetupTooEarly = 26,

    /// <summary>The device has no valid resource configuration.</summary>
    NoValidConfiguration = 27,

    /// <summary>The device has no driver.</summary>
    DriverNotInstalled = 28,

    /// <summary>The firmware did not give the device its resources.</summary>
    DisabledByFirmware = 29,

    /// <summary>The device uses an interrupt that another device uses.</summary>
    InterruptConflict = 30,

    /// <summary>Windows could not load the drivers that the device needs.</summary>
    AddFailed = 31,

    /// <summary>The service of the driver is switched off.</summary>
    DriverServiceDisabled = 32,

    /// <summary>Windows could not find out which resources the device needs.</summary>
    ResourceTranslationFailed = 33,

    /// <summary>The device needs to be configured by hand.</summary>
    NoSoftwareConfiguration = 34,

    /// <summary>The firmware lacks information that the device needs.</summary>
    MissingFromFirmwareTable = 35,

    /// <summary>The device and the firmware disagree about the interrupt.</summary>
    InterruptTranslationFailed = 36,

    /// <summary>The driver could not initialize.</summary>
    DriverEntryFailed = 37,

    /// <summary>An older instance of the driver is still in memory.</summary>
    PreviousDriverLoaded = 38,

    /// <summary>The driver is damaged or missing.</summary>
    DriverLoadFailed = 39,

    /// <summary>The entry of the driver in the registry is damaged.</summary>
    InvalidServiceKey = 40,

    /// <summary>The driver was loaded, but did not find the device.</summary>
    DeviceNotFound = 41,

    /// <summary>The same device is already running.</summary>
    DuplicateDevice = 42,

    /// <summary>The device reported a problem and was stopped.</summary>
    FailedPostStart = 43,

    /// <summary>An application or a service stopped the device.</summary>
    Halted = 44,

    /// <summary>The device is not connected.</summary>
    NotConnected = 45,

    /// <summary>The system is shutting down.</summary>
    SystemShutdown = 46,

    /// <summary>The device is ready to be removed.</summary>
    HeldForEject = 47,

    /// <summary>The driver is blocked, because it is known to cause problems.</summary>
    DriverBlocked = 48,

    /// <summary>The registry has reached its largest size.</summary>
    RegistryTooLarge = 49,

    /// <summary>Windows could not apply the properties of the device.</summary>
    SetPropertiesFailed = 50,

    /// <summary>The device waits for another device to start.</summary>
    WaitingOnDependency = 51,

    /// <summary>The digital signature of the driver could not be checked.</summary>
    UnsignedDriver = 52,

    /// <summary>The kernel debugger uses the device.</summary>
    UsedByDebugger = 53,

    /// <summary>The device failed and is being reset.</summary>
    ResetPending = 54,

    /// <summary>The device is blocked while the computer is locked.</summary>
    BlockedWhileLocked = 55,

    /// <summary>The device class is not configured completely.</summary>
    NeedsClassConfiguration = 56,

    /// <summary>The device could not be assigned to a virtual machine.</summary>
    GuestAssignmentFailed = 57,
}

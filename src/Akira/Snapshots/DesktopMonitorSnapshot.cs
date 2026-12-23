namespace Vaporsoft.Akira;

/// <summary>
/// Snapshot of a desktop monitor. Maps to Win32_DesktopMonitor.
/// </summary>
public sealed class DesktopMonitorSnapshot
{
    /// <summary>Whether the device is working and how much power it uses.</summary>
    public Availability? Availability { get; init; }

    /// <summary>Monitor bandwidth in MHz.</summary>
    public uint? Bandwidth { get; init; }

    /// <summary>Short description of the monitor.</summary>
    public string? Caption { get; init; }

    /// <summary>Why the device does not work, or <see cref="DeviceProblem.None"/>.</summary>
    public DeviceProblem? ConfigManagerErrorCode { get; init; }

    /// <summary>Whether the device uses a user-defined configuration.</summary>
    public bool? ConfigManagerUserConfig { get; init; }

    /// <summary>Name of the first concrete class in the inheritance chain.</summary>
    public string? CreationClassName { get; init; }

    /// <summary>Description of the monitor.</summary>
    public string? Description { get; init; }

    /// <summary>Unique identifier of the monitor.</summary>
    public string? DeviceId { get; init; }

    /// <summary>Kind of the monitor.</summary>
    public DisplayType? DisplayType { get; init; }

    /// <summary>Whether the error reported in LastErrorCode has been cleared.</summary>
    public bool? ErrorCleared { get; init; }

    /// <summary>Free-form string about the last error.</summary>
    public string? ErrorDescription { get; init; }

    /// <summary>Date and time the object was installed.</summary>
    public DateTime? InstallDate { get; init; }

    /// <summary>Whether the monitor is locked (preventing user input).</summary>
    public bool? IsLocked { get; init; }

    /// <summary>Last error code reported by the logical device.</summary>
    public uint? LastErrorCode { get; init; }

    /// <summary>Name of the monitor manufacturer.</summary>
    public string? MonitorManufacturer { get; init; }

    /// <summary>Type of monitor.</summary>
    public string? MonitorType { get; init; }

    /// <summary>Label by which the object is known.</summary>
    public string? Name { get; init; }

    /// <summary>Horizontal resolution of the monitor in pixels per logical inch.</summary>
    public uint? PixelsPerXLogicalInch { get; init; }

    /// <summary>Vertical resolution of the monitor in pixels per logical inch.</summary>
    public uint? PixelsPerYLogicalInch { get; init; }

    /// <summary>Windows Plug and Play device identifier.</summary>
    public string? PnpDeviceId { get; init; }

    /// <summary>What the device can do to save power.</summary>
    public PowerManagementCapability[]? PowerManagementCapabilities { get; init; }

    /// <summary>Whether the device can be power-managed.</summary>
    public bool? PowerManagementSupported { get; init; }

    /// <summary>Logical height of the display in screen coordinates.</summary>
    public uint? ScreenHeight { get; init; }

    /// <summary>Logical width of the display in screen coordinates.</summary>
    public uint? ScreenWidth { get; init; }

    /// <summary>Current status of the object.</summary>
    public string? Status { get; init; }

    /// <summary>Whether the logical device is enabled.</summary>
    public StatusInfo? StatusInfo { get; init; }

    /// <summary>CreationClassName of the scoping computer system.</summary>
    public string? SystemCreationClassName { get; init; }

    /// <summary>Name of the scoping system.</summary>
    public string? SystemName { get; init; }
}

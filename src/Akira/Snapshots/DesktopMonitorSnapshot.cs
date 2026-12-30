namespace Vaporsoft.Akira;

/// <summary>
/// Snapshot of a desktop monitor. Maps to Win32_DesktopMonitor.
/// </summary>
public sealed class DesktopMonitorSnapshot
{
    /// <summary>Opaque, nonsecret display target key within the current machine session. May change after reconnect or restart.</summary>
    public string? DisplayId { get; init; }

    /// <summary>Topology-side adapter key when known. Only links to a graphics inventory entry if that entry exposes the same key.</summary>
    public string? AdapterId { get; init; }

    /// <summary>Desktop source key when known. Multiple mirrored displays can share a source.</summary>
    public string? SourceId { get; init; }

    /// <summary>Whether a connected display is evidenced by the platform.</summary>
    public bool? IsConnected { get; init; }

    /// <summary>Whether the display is participating in the applied display topology, not whether its panel is awake.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Whether the display is on the primary desktop source.</summary>
    public bool? IsPrimary { get; init; }

    /// <summary>Whether the display shares a mirrored desktop source.</summary>
    public bool? IsMirrored { get; init; }

    /// <summary>Platform-reported connector or connection technology.</summary>
    public string? Connector { get; init; }

    /// <summary>Source of the current display-mode evidence. Null when not measured.</summary>
    public string? ModeSource { get; init; }

    /// <summary>Desktop source left coordinate in the platform's desktop coordinate space.</summary>
    public int? LogicalX { get; init; }

    /// <summary>Desktop source top coordinate in the platform's desktop coordinate space.</summary>
    public int? LogicalY { get; init; }

    /// <summary>Width of the desktop source in desktop coordinates, not necessarily signal pixels.</summary>
    public uint? LogicalWidth { get; init; }

    /// <summary>Height of the desktop source in desktop coordinates, not necessarily signal pixels.</summary>
    public uint? LogicalHeight { get; init; }

    /// <summary>Width in pixels of the current display signal or platform-reported active pixel mode.</summary>
    public uint? ActivePixelWidth { get; init; }

    /// <summary>Height in pixels of the current display signal or platform-reported active pixel mode.</summary>
    public uint? ActivePixelHeight { get; init; }

    /// <summary>Width in pixels of an explicitly reported preferred mode, not a measurement of the current mode.</summary>
    public uint? PreferredPixelWidth { get; init; }

    /// <summary>Height in pixels of an explicitly reported preferred mode, not a measurement of the current mode.</summary>
    public uint? PreferredPixelHeight { get; init; }

    /// <summary>Nominal current display-mode refresh in hertz, not an instantaneous variable refresh measurement.</summary>
    public double? RefreshRateHz { get; init; }

    /// <summary>Numerator of the nominal refresh rate when the platform reports an exact rational.</summary>
    public uint? RefreshRateNumerator { get; init; }

    /// <summary>Nonzero denominator of the nominal refresh rate when the platform reports an exact rational.</summary>
    public uint? RefreshRateDenominator { get; init; }

    /// <summary>Platform-reported display rotation in degrees.</summary>
    public int? RotationDegrees { get; init; }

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

    /// <summary>Legacy provider-reported height. For actual signal pixels or desktop dimensions, use the corresponding explicit mode fields.</summary>
    public uint? ScreenHeight { get; init; }

    /// <summary>Legacy provider-reported width. For actual signal pixels or desktop dimensions, use the corresponding explicit mode fields.</summary>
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

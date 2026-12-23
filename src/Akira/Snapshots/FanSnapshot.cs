namespace Vaporsoft.Akira;

/// <summary>
/// Snapshot of a cooling fan. Maps to Win32_Fan.
/// </summary>
public sealed class FanSnapshot
{
    /// <summary>Whether the fan provides active (true) or passive (false) cooling.</summary>
    public bool? ActiveCooling { get; init; }

    /// <summary>Whether the device is working and how much power it uses.</summary>
    public Availability? Availability { get; init; }

    /// <summary>Short description of the fan.</summary>
    public string? Caption { get; init; }

    /// <summary>Why the device does not work, or <see cref="DeviceProblem.None"/>.</summary>
    public DeviceProblem? ConfigManagerErrorCode { get; init; }

    /// <summary>Whether the device is using a user-defined configuration.</summary>
    public bool? ConfigManagerUserConfig { get; init; }

    /// <summary>Name of the first concrete class in the inheritance chain.</summary>
    public string? CreationClassName { get; init; }

    /// <summary>Description of the fan.</summary>
    public string? Description { get; init; }

    /// <summary>Desired speed of the fan in revolutions per minute.</summary>
    public ulong? DesiredSpeed { get; init; }

    /// <summary>Unique identifier of the fan.</summary>
    public string? DeviceId { get; init; }

    /// <summary>Whether the error reported in LastErrorCode has been cleared.</summary>
    public bool? ErrorCleared { get; init; }

    /// <summary>Free-form string providing information about the last error.</summary>
    public string? ErrorDescription { get; init; }

    /// <summary>Date and time the fan was installed.</summary>
    public DateTime? InstallDate { get; init; }

    /// <summary>Last error code reported by the logical device.</summary>
    public uint? LastErrorCode { get; init; }

    /// <summary>Name of the fan.</summary>
    public string? Name { get; init; }

    /// <summary>Windows Plug and Play device identifier.</summary>
    public string? PnpDeviceId { get; init; }

    /// <summary>What the device can do to save power.</summary>
    public PowerManagementCapability[]? PowerManagementCapabilities { get; init; }

    /// <summary>Whether the device supports power management.</summary>
    public bool? PowerManagementSupported { get; init; }

    /// <summary>Current status of the fan.</summary>
    public string? Status { get; init; }

    /// <summary>Whether the logical device is enabled.</summary>
    public StatusInfo? StatusInfo { get; init; }

    /// <summary>Scoping system's CreationClassName.</summary>
    public string? SystemCreationClassName { get; init; }

    /// <summary>Name of the scoping system.</summary>
    public string? SystemName { get; init; }

    /// <summary>Whether the fan speed can be varied.</summary>
    public bool? VariableSpeed { get; init; }
}

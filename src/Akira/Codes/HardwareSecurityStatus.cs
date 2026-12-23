namespace Vaporsoft.Akira;

/// <summary>The setting of a password or button that the firmware protects.</summary>
public enum HardwareSecurityStatus
{
    /// <summary>Switched off.</summary>
    Disabled = 0,

    /// <summary>Switched on.</summary>
    Enabled = 1,

    /// <summary>The firmware does not have it.</summary>
    NotImplemented = 2,

    /// <summary>The setting is not known.</summary>
    Unknown = 3,
}

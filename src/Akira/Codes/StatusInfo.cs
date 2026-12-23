namespace Vaporsoft.Akira;

/// <summary>Whether a logical device is enabled.</summary>
public enum StatusInfo
{
    /// <summary>Another state.</summary>
    Other = 1,

    /// <summary>The state is not known.</summary>
    Unknown = 2,

    /// <summary>The device is enabled.</summary>
    Enabled = 3,

    /// <summary>The device is disabled.</summary>
    Disabled = 4,

    /// <summary>The device cannot be enabled or disabled.</summary>
    NotApplicable = 5,
}

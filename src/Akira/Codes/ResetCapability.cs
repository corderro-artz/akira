namespace Vaporsoft.Akira;

/// <summary>Whether the reset button of a computer works.</summary>
public enum ResetCapability
{
    /// <summary>Another setting.</summary>
    Other = 1,

    /// <summary>The setting is not known.</summary>
    Unknown = 2,

    /// <summary>The button is switched off.</summary>
    Disabled = 3,

    /// <summary>The button is switched on.</summary>
    Enabled = 4,

    /// <summary>The computer does not have it.</summary>
    NotImplemented = 5,
}

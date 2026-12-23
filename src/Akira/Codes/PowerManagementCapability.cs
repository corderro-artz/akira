namespace Vaporsoft.Akira;

/// <summary>What a device can do to save power.</summary>
public enum PowerManagementCapability
{
    /// <summary>The capabilities are not known.</summary>
    Unknown = 0,

    /// <summary>The device cannot save power.</summary>
    NotSupported = 1,

    /// <summary>The device can save power, but this is switched off.</summary>
    Disabled = 2,

    /// <summary>The device can save power, and this is switched on.</summary>
    Enabled = 3,

    /// <summary>The device decides itself when to save power.</summary>
    AutomaticPowerSaving = 4,

    /// <summary>Software can change the power state.</summary>
    PowerStateSettable = 5,

    /// <summary>Software can switch the device off and on again.</summary>
    PowerCyclingSupported = 6,

    /// <summary>The device can switch itself on at a set time.</summary>
    TimedPowerOnSupported = 7,
}

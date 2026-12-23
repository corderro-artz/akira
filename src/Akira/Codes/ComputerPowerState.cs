namespace Vaporsoft.Akira;

/// <summary>The power state of a computer.</summary>
public enum ComputerPowerState
{
    /// <summary>The state is not known.</summary>
    Unknown = 0,

    /// <summary>Running with full power.</summary>
    FullPower = 1,

    /// <summary>Saving power, and still working.</summary>
    LowPowerMode = 2,

    /// <summary>Saving power in standby.</summary>
    Standby = 3,

    /// <summary>Saving power, without details.</summary>
    PowerSave = 4,

    /// <summary>Being switched off and on again.</summary>
    PowerCycle = 5,

    /// <summary>Switched off.</summary>
    PowerOff = 6,

    /// <summary>Saving power, and with a warning.</summary>
    PowerSaveWarning = 7,

    /// <summary>Hibernating.</summary>
    Hibernate = 8,

    /// <summary>Switched off by software.</summary>
    SoftOff = 9,
}

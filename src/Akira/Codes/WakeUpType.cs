namespace Vaporsoft.Akira;

/// <summary>What switched the computer on.</summary>
public enum WakeUpType
{
    /// <summary>Another event.</summary>
    Other = 1,

    /// <summary>The event is not known.</summary>
    Unknown = 2,

    /// <summary>A timer of the power management.</summary>
    ApmTimer = 3,

    /// <summary>A call to the modem.</summary>
    ModemRing = 4,

    /// <summary>A message from the network.</summary>
    LanRemote = 5,

    /// <summary>The power button.</summary>
    PowerSwitch = 6,

    /// <summary>A PCI device.</summary>
    PciPme = 7,

    /// <summary>The return of the power after a failure.</summary>
    ACPowerRestored = 8,
}

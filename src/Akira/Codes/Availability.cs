namespace Vaporsoft.Akira;

/// <summary>Whether a device is working and how much power it uses.</summary>
public enum Availability
{
    /// <summary>Another state, which <c>Status</c> can describe.</summary>
    Other = 1,

    /// <summary>The state is not known.</summary>
    Unknown = 2,

    /// <summary>Running with full power.</summary>
    Running = 3,

    /// <summary>Running, but with a warning.</summary>
    Warning = 4,

    /// <summary>Being tested.</summary>
    InTest = 5,

    /// <summary>The device has no such state.</summary>
    NotApplicable = 6,

    /// <summary>Switched off.</summary>
    PowerOff = 7,

    /// <summary>Not connected to the system.</summary>
    Offline = 8,

    /// <summary>Working, but not in use.</summary>
    OffDuty = 9,

    /// <summary>Running with less than its full function.</summary>
    Degraded = 10,

    /// <summary>Not installed.</summary>
    NotInstalled = 11,

    /// <summary>The installation failed.</summary>
    InstallError = 12,

    /// <summary>Saving power, without details.</summary>
    PowerSave = 13,

    /// <summary>Saving power, and still working.</summary>
    LowPowerMode = 14,

    /// <summary>Not working, but ready to continue quickly.</summary>
    Standby = 15,

    /// <summary>Being switched off and on again.</summary>
    PowerCycle = 16,

    /// <summary>Saving power, and with a warning.</summary>
    PowerSaveWarning = 17,

    /// <summary>Paused.</summary>
    Paused = 18,

    /// <summary>Not ready.</summary>
    NotReady = 19,

    /// <summary>Not configured.</summary>
    NotConfigured = 20,

    /// <summary>Not accepting new work.</summary>
    Quiesced = 21,
}

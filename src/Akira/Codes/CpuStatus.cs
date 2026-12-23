namespace Vaporsoft.Akira;

/// <summary>Whether a processor is in use.</summary>
public enum CpuStatus
{
    /// <summary>The state is not known.</summary>
    Unknown = 0,

    /// <summary>The processor is enabled.</summary>
    Enabled = 1,

    /// <summary>Switched off in the settings of the firmware.</summary>
    DisabledByUser = 2,

    /// <summary>Switched off by the firmware after an error.</summary>
    DisabledByFirmware = 3,

    /// <summary>The processor is idle.</summary>
    Idle = 4,

    /// <summary>Another state.</summary>
    Other = 7,
}

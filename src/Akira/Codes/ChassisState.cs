namespace Vaporsoft.Akira;

/// <summary>
/// The state of the case, its power supply or its temperature when the computer last started.
/// </summary>
public enum ChassisState
{
    /// <summary>Another state.</summary>
    Other = 1,

    /// <summary>The state is not known.</summary>
    Unknown = 2,

    /// <summary>Everything was in order.</summary>
    Safe = 3,

    /// <summary>There was a warning.</summary>
    Warning = 4,

    /// <summary>The state was critical.</summary>
    Critical = 5,

    /// <summary>The state could not be recovered.</summary>
    NonRecoverable = 6,
}

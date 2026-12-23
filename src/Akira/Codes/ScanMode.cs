namespace Vaporsoft.Akira;

/// <summary>How a display draws its lines.</summary>
public enum ScanMode
{
    /// <summary>Another way.</summary>
    Other = 1,

    /// <summary>The way is not known.</summary>
    Unknown = 2,

    /// <summary>Every second line in turn.</summary>
    Interlaced = 3,

    /// <summary>All lines at once.</summary>
    NonInterlaced = 4,
}

namespace Vaporsoft.Akira;

/// <summary>
/// The family of an operating system. Other numbers are older systems, on which Akira does not run.
/// </summary>
public enum OSType
{
    /// <summary>The family is not known.</summary>
    Unknown = 0,

    /// <summary>Another family.</summary>
    Other = 1,

    /// <summary>macOS.</summary>
    MacOS = 2,

    /// <summary>Every current version of Windows.</summary>
    WindowsNT = 18,

    /// <summary>Linux.</summary>
    Linux = 36,
}

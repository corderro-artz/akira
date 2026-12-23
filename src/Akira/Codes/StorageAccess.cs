namespace Vaporsoft.Akira;

/// <summary>How a disk or volume can be accessed.</summary>
public enum StorageAccess
{
    /// <summary>The access is not known.</summary>
    Unknown = 0,

    /// <summary>It can only be read.</summary>
    Readable = 1,

    /// <summary>It can only be written.</summary>
    Writable = 2,

    /// <summary>It can be read and written.</summary>
    ReadWrite = 3,

    /// <summary>It can be written once.</summary>
    WriteOnce = 4,
}

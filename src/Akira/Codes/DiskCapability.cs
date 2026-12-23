namespace Vaporsoft.Akira;

/// <summary>What a disk drive can do.</summary>
public enum DiskCapability
{
    /// <summary>The capabilities are not known.</summary>
    Unknown = 0,

    /// <summary>Another capability.</summary>
    Other = 1,

    /// <summary>Reads and writes in sequence.</summary>
    SequentialAccess = 2,

    /// <summary>Reads and writes anywhere.</summary>
    RandomAccess = 3,

    /// <summary>Can be written.</summary>
    SupportsWriting = 4,

    /// <summary>Encrypts data.</summary>
    Encryption = 5,

    /// <summary>Compresses data.</summary>
    Compression = 6,

    /// <summary>Uses media that can be removed.</summary>
    SupportsRemovableMedia = 7,

    /// <summary>Has to be cleaned by hand.</summary>
    ManualCleaning = 8,

    /// <summary>Cleans itself.</summary>
    AutomaticCleaning = 9,

    /// <summary>Reports expected failures through SMART.</summary>
    SmartNotification = 10,

    /// <summary>Uses media with two sides.</summary>
    SupportsDualSidedMedia = 11,

    /// <summary>Can eject media that are still mounted.</summary>
    EjectWithoutDismount = 12,
}

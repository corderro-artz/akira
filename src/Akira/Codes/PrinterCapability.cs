namespace Vaporsoft.Akira;

/// <summary>What a printer can do.</summary>
public enum PrinterCapability
{
    /// <summary>The capabilities are not known.</summary>
    Unknown = 0,

    /// <summary>Another capability.</summary>
    Other = 1,

    /// <summary>Prints in color.</summary>
    ColorPrinting = 2,

    /// <summary>Prints on both sides.</summary>
    DuplexPrinting = 3,

    /// <summary>Makes copies of a job.</summary>
    Copies = 4,

    /// <summary>Sorts copies.</summary>
    Collation = 5,

    /// <summary>Staples.</summary>
    Stapling = 6,

    /// <summary>Prints on transparent film.</summary>
    TransparencyPrinting = 7,

    /// <summary>Punches holes.</summary>
    Punch = 8,

    /// <summary>Adds a cover.</summary>
    Cover = 9,

    /// <summary>Binds.</summary>
    Bind = 10,

    /// <summary>Prints in black and white.</summary>
    BlackAndWhitePrinting = 11,

    /// <summary>Prints on one side.</summary>
    OneSided = 12,

    /// <summary>Prints on both sides, to be turned on the long edge.</summary>
    TwoSidedLongEdge = 13,

    /// <summary>Prints on both sides, to be turned on the short edge.</summary>
    TwoSidedShortEdge = 14,

    /// <summary>Prints in portrait format.</summary>
    Portrait = 15,

    /// <summary>Prints in landscape format.</summary>
    Landscape = 16,

    /// <summary>Prints in portrait format, upside down.</summary>
    ReversePortrait = 17,

    /// <summary>Prints in landscape format, upside down.</summary>
    ReverseLandscape = 18,

    /// <summary>Prints with high quality.</summary>
    QualityHigh = 19,

    /// <summary>Prints with normal quality.</summary>
    QualityNormal = 20,

    /// <summary>Prints with low quality.</summary>
    QualityLow = 21,
}

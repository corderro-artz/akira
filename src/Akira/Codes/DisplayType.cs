namespace Vaporsoft.Akira;

/// <summary>The kind of a monitor.</summary>
public enum DisplayType
{
    /// <summary>The kind is not known.</summary>
    Unknown = 0,

    /// <summary>Another kind.</summary>
    Other = 1,

    /// <summary>Color, with several scan rates.</summary>
    MultiscanColor = 2,

    /// <summary>Monochrome, with several scan rates.</summary>
    MultiscanMonochrome = 3,

    /// <summary>Color, with one scan rate.</summary>
    FixedFrequencyColor = 4,

    /// <summary>Monochrome, with one scan rate.</summary>
    FixedFrequencyMonochrome = 5,
}

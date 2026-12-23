namespace Vaporsoft.Akira;

/// <summary>What a processor is for.</summary>
public enum ProcessorType
{
    /// <summary>Another purpose.</summary>
    Other = 1,

    /// <summary>The purpose is not known.</summary>
    Unknown = 2,

    /// <summary>The main processor (CPU).</summary>
    Central = 3,

    /// <summary>A math processor.</summary>
    Math = 4,

    /// <summary>A digital signal processor.</summary>
    Dsp = 5,

    /// <summary>A video processor.</summary>
    Video = 6,
}

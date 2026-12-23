namespace Vaporsoft.Akira;

/// <summary>The graphics standard of a video adapter.</summary>
public enum VideoArchitecture
{
    /// <summary>Another standard.</summary>
    Other = 1,

    /// <summary>The standard is not known.</summary>
    Unknown = 2,

    /// <summary>CGA.</summary>
    Cga = 3,

    /// <summary>EGA.</summary>
    Ega = 4,

    /// <summary>VGA. Every current adapter reports it.</summary>
    Vga = 5,

    /// <summary>SVGA.</summary>
    Svga = 6,

    /// <summary>MDA.</summary>
    Mda = 7,

    /// <summary>HGC.</summary>
    Hgc = 8,

    /// <summary>MCGA.</summary>
    Mcga = 9,

    /// <summary>8514/A.</summary>
    Ibm8514A = 10,

    /// <summary>XGA.</summary>
    Xga = 11,

    /// <summary>A linear frame buffer.</summary>
    LinearFrameBuffer = 12,

    /// <summary>PC-98.</summary>
    PC98 = 160,
}

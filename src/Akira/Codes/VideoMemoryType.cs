namespace Vaporsoft.Akira;

/// <summary>The kind of memory of a video adapter. For current adapters it is unknown.</summary>
public enum VideoMemoryType
{
    /// <summary>Another kind.</summary>
    Other = 1,

    /// <summary>The kind is not known.</summary>
    Unknown = 2,

    /// <summary>VRAM.</summary>
    Vram = 3,

    /// <summary>DRAM.</summary>
    Dram = 4,

    /// <summary>SRAM.</summary>
    Sram = 5,

    /// <summary>WRAM.</summary>
    Wram = 6,

    /// <summary>EDO RAM.</summary>
    EdoRam = 7,

    /// <summary>Burst synchronous DRAM.</summary>
    BurstSynchronousDram = 8,

    /// <summary>Pipelined burst SRAM.</summary>
    PipelinedBurstSram = 9,

    /// <summary>CDRAM.</summary>
    Cdram = 10,

    /// <summary>3DRAM.</summary>
    ThreeDram = 11,

    /// <summary>SDRAM.</summary>
    Sdram = 12,

    /// <summary>SGRAM.</summary>
    Sgram = 13,
}

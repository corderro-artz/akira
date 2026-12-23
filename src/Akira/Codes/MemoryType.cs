namespace Vaporsoft.Akira;

/// <summary>
/// The kind of memory, as WMI defines it. For DDR3 and newer it is unknown, so prefer
/// <see cref="SmbiosMemoryType"/>.
/// </summary>
public enum MemoryType
{
    /// <summary>The kind is not known.</summary>
    Unknown = 0,

    /// <summary>Another kind.</summary>
    Other = 1,

    /// <summary>DRAM.</summary>
    Dram = 2,

    /// <summary>Synchronous DRAM.</summary>
    SynchronousDram = 3,

    /// <summary>Cache DRAM.</summary>
    CacheDram = 4,

    /// <summary>EDO.</summary>
    Edo = 5,

    /// <summary>EDRAM.</summary>
    Edram = 6,

    /// <summary>VRAM.</summary>
    Vram = 7,

    /// <summary>SRAM.</summary>
    Sram = 8,

    /// <summary>RAM.</summary>
    Ram = 9,

    /// <summary>ROM.</summary>
    Rom = 10,

    /// <summary>Flash memory.</summary>
    Flash = 11,

    /// <summary>EEPROM.</summary>
    Eeprom = 12,

    /// <summary>FEPROM.</summary>
    Feprom = 13,

    /// <summary>EPROM.</summary>
    Eprom = 14,

    /// <summary>CDRAM.</summary>
    Cdram = 15,

    /// <summary>3DRAM.</summary>
    ThreeDram = 16,

    /// <summary>SDRAM.</summary>
    Sdram = 17,

    /// <summary>SGRAM.</summary>
    Sgram = 18,

    /// <summary>RDRAM.</summary>
    Rdram = 19,

    /// <summary>DDR.</summary>
    Ddr = 20,

    /// <summary>DDR2.</summary>
    Ddr2 = 21,

    /// <summary>DDR2 FB-DIMM.</summary>
    Ddr2FBDimm = 22,

    /// <summary>DDR3.</summary>
    Ddr3 = 24,

    /// <summary>FBD2.</summary>
    Fbd2 = 25,
}

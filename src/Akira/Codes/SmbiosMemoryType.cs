namespace Vaporsoft.Akira;

/// <summary>The kind of memory, as the firmware reports it.</summary>
public enum SmbiosMemoryType
{
    /// <summary>The firmware does not report it.</summary>
    Unspecified = 0,

    /// <summary>Another kind.</summary>
    Other = 1,

    /// <summary>The kind is not known.</summary>
    Unknown = 2,

    /// <summary>DRAM.</summary>
    Dram = 3,

    /// <summary>EDRAM.</summary>
    Edram = 4,

    /// <summary>VRAM.</summary>
    Vram = 5,

    /// <summary>SRAM.</summary>
    Sram = 6,

    /// <summary>RAM.</summary>
    Ram = 7,

    /// <summary>ROM.</summary>
    Rom = 8,

    /// <summary>Flash memory.</summary>
    Flash = 9,

    /// <summary>EEPROM.</summary>
    Eeprom = 10,

    /// <summary>FEPROM.</summary>
    Feprom = 11,

    /// <summary>EPROM.</summary>
    Eprom = 12,

    /// <summary>CDRAM.</summary>
    Cdram = 13,

    /// <summary>3DRAM.</summary>
    ThreeDram = 14,

    /// <summary>SDRAM.</summary>
    Sdram = 15,

    /// <summary>SGRAM.</summary>
    Sgram = 16,

    /// <summary>RDRAM.</summary>
    Rdram = 17,

    /// <summary>DDR.</summary>
    Ddr = 18,

    /// <summary>DDR2.</summary>
    Ddr2 = 19,

    /// <summary>DDR2 FB-DIMM.</summary>
    Ddr2FBDimm = 20,

    /// <summary>DDR3.</summary>
    Ddr3 = 24,

    /// <summary>FBD2.</summary>
    Fbd2 = 25,

    /// <summary>DDR4.</summary>
    Ddr4 = 26,

    /// <summary>LPDDR.</summary>
    Lpddr = 27,

    /// <summary>LPDDR2.</summary>
    Lpddr2 = 28,

    /// <summary>LPDDR3.</summary>
    Lpddr3 = 29,

    /// <summary>LPDDR4.</summary>
    Lpddr4 = 30,

    /// <summary>Memory that keeps its content without power.</summary>
    LogicalNonVolatile = 31,

    /// <summary>HBM.</summary>
    Hbm = 32,

    /// <summary>HBM2.</summary>
    Hbm2 = 33,

    /// <summary>DDR5.</summary>
    Ddr5 = 34,

    /// <summary>LPDDR5.</summary>
    Lpddr5 = 35,

    /// <summary>HBM3.</summary>
    Hbm3 = 36,
}

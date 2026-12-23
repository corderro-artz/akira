namespace Vaporsoft.Akira;

/// <summary>The shape of a memory module.</summary>
public enum MemoryFormFactor
{
    /// <summary>The shape is not known.</summary>
    Unknown = 0,

    /// <summary>Another shape.</summary>
    Other = 1,

    /// <summary>SIP.</summary>
    Sip = 2,

    /// <summary>DIP.</summary>
    Dip = 3,

    /// <summary>ZIP.</summary>
    Zip = 4,

    /// <summary>SOJ.</summary>
    Soj = 5,

    /// <summary>A shape that only the manufacturer uses.</summary>
    Proprietary = 6,

    /// <summary>SIMM.</summary>
    Simm = 7,

    /// <summary>DIMM, as in desktop computers.</summary>
    Dimm = 8,

    /// <summary>TSOP.</summary>
    Tsop = 9,

    /// <summary>PGA.</summary>
    Pga = 10,

    /// <summary>RIMM.</summary>
    Rimm = 11,

    /// <summary>SO-DIMM, as in laptops.</summary>
    Sodimm = 12,

    /// <summary>SRIMM.</summary>
    Srimm = 13,

    /// <summary>SMD.</summary>
    Smd = 14,

    /// <summary>SSMP.</summary>
    Ssmp = 15,

    /// <summary>QFP.</summary>
    Qfp = 16,

    /// <summary>TQFP.</summary>
    Tqfp = 17,

    /// <summary>SOIC.</summary>
    Soic = 18,

    /// <summary>LCC.</summary>
    Lcc = 19,

    /// <summary>PLCC.</summary>
    Plcc = 20,

    /// <summary>BGA.</summary>
    Bga = 21,

    /// <summary>FPBGA.</summary>
    Fpbga = 22,

    /// <summary>LGA.</summary>
    Lga = 23,

    /// <summary>FB-DIMM.</summary>
    FBDimm = 24,
}

namespace Vaporsoft.Akira;

/// <summary>What kind of computer it is.</summary>
public enum PCSystemType
{
    /// <summary>The manufacturer did not specify it.</summary>
    Unspecified = 0,

    /// <summary>A desktop computer.</summary>
    Desktop = 1,

    /// <summary>A laptop or another portable computer.</summary>
    Mobile = 2,

    /// <summary>A workstation.</summary>
    Workstation = 3,

    /// <summary>A server for a large company.</summary>
    EnterpriseServer = 4,

    /// <summary>A server for a small or home office.</summary>
    SohoServer = 5,

    /// <summary>A computer for one purpose.</summary>
    AppliancePC = 6,

    /// <summary>A server for demanding work.</summary>
    PerformanceServer = 7,

    /// <summary>A tablet. Only <see cref="ComputerSystemSnapshot.PCSystemTypeEx"/> reports it.</summary>
    Slate = 8,
}

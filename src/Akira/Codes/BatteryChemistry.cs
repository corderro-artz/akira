namespace Vaporsoft.Akira;

/// <summary>What a battery is made of.</summary>
public enum BatteryChemistry
{
    /// <summary>Another material.</summary>
    Other = 1,

    /// <summary>The material is not known.</summary>
    Unknown = 2,

    /// <summary>Lead-acid.</summary>
    LeadAcid = 3,

    /// <summary>Nickel-cadmium (NiCd).</summary>
    NickelCadmium = 4,

    /// <summary>Nickel-metal hydride (NiMH).</summary>
    NickelMetalHydride = 5,

    /// <summary>Lithium-ion (Li-ion).</summary>
    LithiumIon = 6,

    /// <summary>Zinc-air.</summary>
    ZincAir = 7,

    /// <summary>Lithium polymer (Li-poly).</summary>
    LithiumPolymer = 8,
}

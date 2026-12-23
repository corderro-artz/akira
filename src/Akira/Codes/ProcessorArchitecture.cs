namespace Vaporsoft.Akira;

/// <summary>The instruction set of a processor.</summary>
public enum ProcessorArchitecture
{
    /// <summary>x86, 32-bit.</summary>
    X86 = 0,

    /// <summary>MIPS.</summary>
    Mips = 1,

    /// <summary>Alpha.</summary>
    Alpha = 2,

    /// <summary>PowerPC.</summary>
    PowerPC = 3,

    /// <summary>ARM, 32-bit.</summary>
    Arm = 5,

    /// <summary>Itanium.</summary>
    IA64 = 6,

    /// <summary>x64, 64-bit.</summary>
    X64 = 9,

    /// <summary>ARM, 64-bit.</summary>
    Arm64 = 12,
}

namespace Vaporsoft.Akira;

/// <summary>What a security identifier (SID) stands for.</summary>
public enum SidType
{
    /// <summary>A user.</summary>
    User = 1,

    /// <summary>A group.</summary>
    Group = 2,

    /// <summary>A domain.</summary>
    Domain = 3,

    /// <summary>An alias, such as a local group.</summary>
    Alias = 4,

    /// <summary>A group that every Windows has.</summary>
    WellKnownGroup = 5,

    /// <summary>An account that was deleted.</summary>
    DeletedAccount = 6,

    /// <summary>The identifier is not valid.</summary>
    Invalid = 7,

    /// <summary>The type is not known.</summary>
    Unknown = 8,

    /// <summary>A computer.</summary>
    Computer = 9,
}

namespace Vaporsoft.Akira;

/// <summary>The role of a computer in a Windows domain.</summary>
public enum DomainRole
{
    /// <summary>A workstation without a domain.</summary>
    StandaloneWorkstation = 0,

    /// <summary>A workstation in a domain.</summary>
    MemberWorkstation = 1,

    /// <summary>A server without a domain.</summary>
    StandaloneServer = 2,

    /// <summary>A server in a domain.</summary>
    MemberServer = 3,

    /// <summary>A backup domain controller.</summary>
    BackupDomainController = 4,

    /// <summary>The primary domain controller.</summary>
    PrimaryDomainController = 5,
}

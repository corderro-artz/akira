namespace Vaporsoft.Akira;

/// <summary>Whether an operating system is meant for a workstation or a server.</summary>
public enum ProductType
{
    /// <summary>A workstation.</summary>
    Workstation = 1,

    /// <summary>A server that is a domain controller.</summary>
    DomainController = 2,

    /// <summary>Another server.</summary>
    Server = 3,
}

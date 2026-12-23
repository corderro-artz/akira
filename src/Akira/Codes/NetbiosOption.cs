namespace Vaporsoft.Akira;

/// <summary>Whether NetBIOS over TCP/IP is used.</summary>
public enum NetbiosOption
{
    /// <summary>The DHCP server decides.</summary>
    Dhcp = 0,

    /// <summary>It is used.</summary>
    Enabled = 1,

    /// <summary>It is not used.</summary>
    Disabled = 2,
}

namespace Vaporsoft.Akira;

/// <summary>How far a network connection supports multicast.</summary>
public enum IgmpLevel
{
    /// <summary>No multicast.</summary>
    None = 0,

    /// <summary>IP multicast.</summary>
    Multicast = 1,

    /// <summary>IP multicast and IGMP.</summary>
    MulticastAndIgmp = 2,
}

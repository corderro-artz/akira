using System.Net;

namespace Vaporsoft.Akira.MacOS;

/// <summary>A network interface.</summary>
/// <param name="Name">Interface name, such as <c>en0</c>.</param>
public sealed record NetworkInterfaceInfo(string Name)
{
    /// <summary>Name shown in the system settings, such as <c>Wi-Fi</c>, or <c>null</c> if it is not there.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Type in the system settings, such as <c>Ethernet</c> or <c>IEEE80211</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Interface index.</summary>
    public uint? Index { get; init; }

    /// <summary>Hardware address, or <c>null</c> if it has none.</summary>
    public string? MacAddress { get; init; }

    /// <summary>Largest packet in bytes.</summary>
    public uint? Mtu { get; init; }

    /// <summary>Link speed in bits per second, or <c>null</c> if it is not known.</summary>
    public ulong? Speed { get; init; }

    /// <summary>Whether the interface is connected.</summary>
    public bool Up { get; init; }

    /// <summary>Whether this is the loopback interface.</summary>
    public bool Loopback { get; init; }

    /// <summary>The IP addresses, each with the length of its network prefix in bits.</summary>
    public IReadOnlyList<(IPAddress Address, int PrefixLength)> Addresses { get; init; } = [];

    /// <summary>The routers used to reach other networks.</summary>
    public IReadOnlyList<IPAddress> Gateways { get; init; } = [];
}

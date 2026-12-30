using System.Net;

namespace Vaporsoft.Akira.Linux;

/// <summary>An IP address assigned to a network interface.</summary>
/// <param name="Interface">Interface name, such as <c>eth0</c>.</param>
/// <param name="Address">The address.</param>
/// <param name="PrefixLength">Length of the network prefix in bits.</param>
public sealed record InterfaceAddress(string Interface, IPAddress Address, int PrefixLength);

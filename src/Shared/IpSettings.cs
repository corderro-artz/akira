using System.Globalization;
using System.Net;
using System.Net.Sockets;

namespace Vaporsoft.Akira.Shared;

/// <summary>Formats network settings as Windows reports them.</summary>
internal static class IpSettings
{
    /// <summary>Returns the values of a setting in resolv.conf, or <c>null</c> if it has none.</summary>
    /// <param name="resolver">The lines of resolv.conf.</param>
    /// <param name="key">The name of the setting, such as <c>nameserver</c>.</param>
    /// <returns>The values, in the order of the file.</returns>
    public static string[]? Resolver(string[] resolver, string key)
    {
        var values = resolver
            .Select(line => line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            .Where(parts => parts.Length > 1 && parts[0] == key)
            .SelectMany(parts => parts.Skip(1))
            .Where(value => value != ".")
            .ToArray();
        return values.Length == 0 ? null : values;
    }

    /// <summary>Formats an address without the scope, such as %eth0, that .NET adds to link-local ones.</summary>
    /// <param name="address">The address.</param>
    /// <returns>The text.</returns>
    public static string Format(IPAddress address) => address.ToString().Split('%')[0];

    /// <summary>Returns what Windows reports: a mask for IPv4, and the prefix length for IPv6.</summary>
    /// <param name="address">An address in the network.</param>
    /// <param name="prefixLength">The length of the network prefix, in bits.</param>
    /// <returns>The mask or the length.</returns>
    public static string Subnet(IPAddress address, int prefixLength)
    {
        if (address.AddressFamily != AddressFamily.InterNetwork)
            return prefixLength.ToString(CultureInfo.InvariantCulture);

        var mask = prefixLength == 0 ? 0 : uint.MaxValue << (32 - prefixLength);
        return new IPAddress([(byte)(mask >> 24), (byte)(mask >> 16), (byte)(mask >> 8), (byte)mask]).ToString();
    }
}

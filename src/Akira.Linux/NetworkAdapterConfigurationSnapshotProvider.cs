using System.Globalization;
using System.Net;
using System.Net.Sockets;

namespace Vaporsoft.Akira.Linux;

/// <summary>
/// Reads <see cref="NetworkAdapterConfigurationSnapshot"/> from /proc/net, /sys/class/net and
/// resolv.conf. DHCP details are available only when systemd-networkd manages the interface.
/// </summary>
/// <param name="system">The system to read.</param>
public sealed class NetworkAdapterConfigurationSnapshotProvider(ILinuxSystem system)
    : LinuxSnapshotProvider<NetworkAdapterConfigurationSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Network.Path;

    private protected override NetworkAdapterConfigurationSnapshot[] Read(LinuxReader reader)
    {
        var addresses = reader.System.GetInterfaceAddresses().ToLookup(a => a.Interface);
        var gateways = Gateways(reader).ToLookup(g => g.Interface);
        // With systemd-resolved, /etc/resolv.conf names a local stub instead of the real servers.
        var resolver = reader.Lines("/run/systemd/resolve/resolv.conf");
        if (resolver.Length == 0)
            resolver = reader.Lines("/etc/resolv.conf");
        var servers = Values(resolver, "nameserver");
        var search = Values(resolver, "search");
        var ttl = reader.Number("/proc/sys/net/ipv4/ip_default_ttl");
        var host = reader.HostName;

        return [.. Network.Interfaces(reader).Select(name =>
        {
            var index = Network.Index(reader, name);
            var own = addresses[name].ToArray();
            var routes = gateways[name].ToArray();
            var lease = reader.KeyValues($"/run/systemd/netif/leases/{index}", '=');
            return new NetworkAdapterConfigurationSnapshot
            {
                Caption = name,
                DefaultIPGateway = routes.Length == 0 ? null : [.. routes.Select(r => r.Address)],
                DefaultTTL = ttl is <= byte.MaxValue ? (byte)ttl : null,
                Description = name,
                DHCPEnabled = lease.Count > 0 ? true : null,
                DHCPServer = lease.Get("SERVER_ADDRESS"),
                DNSDomainSuffixSearchOrder = search,
                DNSHostName = host,
                DNSServerSearchOrder = own.Length == 0 ? null : servers,
                GatewayCostMetric = routes.Length == 0 ? null : [.. routes.Select(r => r.Metric)],
                Index = index,
                InterfaceIndex = index,
                // Without the scope, such as %eth0, that .NET adds to link-local addresses.
                IPAddress = own.Length == 0 ? null : [.. own.Select(a => a.Address.ToString().Split('%')[0])],
                IPEnabled = own.Length > 0,
                IPSubnet = own.Length == 0 ? null : [.. own.Select(Subnet)],
                MACAddress = Network.MacAddress(reader, name),
                MTU = Parse.UInt(reader.Number($"{Network.Path}/{name}/mtu")),
                ServiceName = reader.LinkName($"{Network.Path}/{name}/device/driver"),
            };
        })];
    }

    private static string[]? Values(string[] resolver, string key)
    {
        var values = resolver
            .Select(line => line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            .Where(parts => parts.Length > 1 && parts[0] == key)
            .SelectMany(parts => parts.Skip(1))
            .Where(value => value != ".")
            .ToArray();
        return values.Length == 0 ? null : values;
    }

    // As on Windows: a mask for IPv4, and the prefix length for IPv6.
    private static string Subnet(InterfaceAddress address)
    {
        if (address.Address.AddressFamily != AddressFamily.InterNetwork)
            return address.PrefixLength.ToString(CultureInfo.InvariantCulture);

        var mask = address.PrefixLength == 0 ? 0 : uint.MaxValue << (32 - address.PrefixLength);
        return new IPAddress([(byte)(mask >> 24), (byte)(mask >> 16), (byte)(mask >> 8), (byte)mask]).ToString();
    }

    private static IEnumerable<(string Interface, string Address, ushort Metric)> Gateways(LinuxReader reader)
    {
        foreach (var line in reader.Lines("/proc/net/route").Skip(1))
        {
            // Interface, destination, gateway, flags, references, use, metric, mask, ...
            var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 8 && parts[1] == "00000000" && parts[7] == "00000000" && parts[2] != "00000000" &&
                uint.TryParse(parts[2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var gateway))
            {
                // The kernel prints the address as a number in the byte order of the processor.
                yield return (parts[0], new IPAddress(BitConverter.GetBytes(gateway)).ToString(),
                    Parse.UShort(Parse.Number(parts[6])) ?? 0);
            }
        }

        foreach (var line in reader.Lines("/proc/net/ipv6_route"))
        {
            // Destination, its prefix length, source, its prefix length, next hop, metric, ..., interface.
            var parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 10 && parts[1] == "00" && parts[0].All(c => c == '0') &&
                parts[4].Length == 32 && parts[4].Any(c => c != '0') &&
                uint.TryParse(parts[5], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var metric))
            {
                yield return (parts[9], new IPAddress(Convert.FromHexString(parts[4])).ToString(),
                    Parse.UShort(metric) ?? 0);
            }
        }
    }
}

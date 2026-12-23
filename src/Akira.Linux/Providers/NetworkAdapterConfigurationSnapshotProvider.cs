using System.Globalization;
using System.Net;

namespace Vaporsoft.Akira.Linux;

/// <summary>
/// Reads <see cref="NetworkAdapterConfigurationSnapshot"/> from /proc/net, /sys/class/net and
/// resolv.conf. DHCP details are available only when systemd-networkd manages the interface.
/// </summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class NetworkAdapterConfigurationSnapshotProvider(ILinuxSystem? system = null)
    : LinuxSnapshotProvider<NetworkAdapterConfigurationSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Network.Path;

    /// <inheritdoc />
    private protected override NetworkAdapterConfigurationSnapshot[] Read(LinuxReader reader)
    {
        var addresses = reader.System.GetInterfaceAddresses().ToLookup(a => a.Interface);
        var gateways = Gateways(reader).ToLookup(g => g.Interface);
        // With systemd-resolved, /etc/resolv.conf names a local stub instead of the real servers.
        var resolver = reader.Lines("/run/systemd/resolve/resolv.conf");
        if (resolver.Length == 0)
            resolver = reader.Lines("/etc/resolv.conf");
        var servers = IpSettings.Resolver(resolver, "nameserver");
        var search = IpSettings.Resolver(resolver, "search");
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
                DefaultTtl = ttl is <= byte.MaxValue ? (byte)ttl : null,
                Description = name,
                DhcpEnabled = lease.Count > 0 ? true : null,
                DhcpServer = lease.Get("SERVER_ADDRESS"),
                DnsDomainSuffixSearchOrder = search,
                DnsHostName = host,
                DnsServerSearchOrder = own.Length == 0 ? null : servers,
                GatewayCostMetric = routes.Length == 0 ? null : [.. routes.Select(r => r.Metric)],
                Index = index,
                InterfaceIndex = index,
                IPAddress = own.Length == 0 ? null : [.. own.Select(a => IpSettings.Format(a.Address))],
                IPEnabled = own.Length > 0,
                IPSubnet = own.Length == 0 ? null : [.. own.Select(a => IpSettings.Subnet(a.Address, a.PrefixLength))],
                MacAddress = Network.MacAddress(reader, name),
                Mtu = Parse.UInt(reader.Number($"{Network.Path}/{name}/mtu")),
                ServiceName = reader.LinkName($"{Network.Path}/{name}/device/driver"),
            };
        })];
    }

    /// <summary>Reads the default routes from the routing tables of the kernel.</summary>
    /// <param name="reader">Reads the tables.</param>
    /// <returns>The gateways with their interface and metric.</returns>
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

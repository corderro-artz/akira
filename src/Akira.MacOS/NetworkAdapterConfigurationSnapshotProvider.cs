namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Reads <see cref="NetworkAdapterConfigurationSnapshot"/> for each network interface except
/// loopback. The name servers are those macOS uses by default, not those of a single VPN.
/// </summary>
/// <param name="system">The system to read.</param>
public sealed class NetworkAdapterConfigurationSnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<NetworkAdapterConfigurationSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "getifaddrs";

    private protected override NetworkAdapterConfigurationSnapshot[] Read(MacOSReader reader)
    {
        var resolver = reader.Lines("/etc/resolv.conf");
        var servers = IpSettings.Resolver(resolver, "nameserver");
        var search = IpSettings.Resolver(resolver, "search");
        var ttl = reader.KernelNumber("net.inet.ip.ttl");
        var host = reader.HostName;
        return [.. reader.System.GetNetworkInterfaces().Where(item => !item.Loopback).Select(item =>
        {
            var enabled = item.Addresses.Count > 0;
            return new NetworkAdapterConfigurationSnapshot
            {
                Caption = item.DisplayName ?? item.Name,
                DefaultIPGateway = item.Gateways.Count == 0 ? null : [.. item.Gateways.Select(IpSettings.Format)],
                DefaultTTL = ttl is <= byte.MaxValue ? (byte)ttl : null,
                Description = item.Name,
                DNSDomainSuffixSearchOrder = search,
                DNSHostName = host,
                DNSServerSearchOrder = enabled ? servers : null,
                Index = item.Index,
                InterfaceIndex = item.Index,
                IPAddress = enabled ? [.. item.Addresses.Select(a => IpSettings.Format(a.Address))] : null,
                IPEnabled = enabled,
                IPSubnet = enabled ? [.. item.Addresses.Select(a => IpSettings.Subnet(a.Address, a.PrefixLength))] : null,
                MACAddress = item.MacAddress,
                MTU = item.Mtu,
            };
        })];
    }
}

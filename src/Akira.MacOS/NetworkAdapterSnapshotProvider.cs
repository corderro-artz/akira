namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="NetworkAdapterSnapshot"/> for each network interface except loopback.</summary>
/// <param name="system">The system to read.</param>
public sealed class NetworkAdapterSnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<NetworkAdapterSnapshot[]>(system)
{
    private const string Interfaces = "IONetworkInterface";

    /// <inheritdoc />
    protected override string SourceName => Interfaces;

    private protected override NetworkAdapterSnapshot[] Read(MacOSReader reader)
    {
        var drivers = reader.System.GetRegistryEntries(Interfaces).ToLookup(e => e.Properties.Text("BSD Name"));
        return [.. reader.System.GetNetworkInterfaces()
            .Where(item => !item.Loopback)
            .Select(item => Map(item, drivers[item.Name].FirstOrDefault(), reader.HostName))];
    }

    private static NetworkAdapterSnapshot Map(NetworkInterfaceInfo item, RegistryEntry? device, string? host)
    {
        var name = item.DisplayName ?? item.Name;
        return new NetworkAdapterSnapshot
        {
            AdapterType = item.Type switch { "Ethernet" => "Ethernet 802.3", "IEEE80211" => "Wireless", _ => null },
            AdapterTypeId = item.Type switch { "Ethernet" => 0, "IEEE80211" => 9, _ => (ushort?)null },
            Caption = name,
            DeviceID = item.Name,
            Index = item.Index,
            Installed = true,
            InterfaceIndex = item.Index,
            MACAddress = item.MacAddress,
            Name = name,
            NetConnectionID = item.Name,
            NetConnectionStatus = item.Up ? (ushort)2 : (ushort)0, // Connected or disconnected.
            NetEnabled = item.Up,
            PhysicalAdapter = item.Type is "Ethernet" or "IEEE80211",
            ServiceName = device?.WithParents().Skip(1)
                .Select(parent => parent.Properties.Text("CFBundleIdentifier"))
                .FirstOrDefault(driver => driver is not null),
            Speed = item.Speed,
            SystemName = host,
        };
    }
}

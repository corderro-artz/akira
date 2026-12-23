namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="NetworkAdapterSnapshot"/> for each network interface except loopback.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class NetworkAdapterSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<NetworkAdapterSnapshot[]>(system)
{
    /// <summary>The registry class of all network interfaces.</summary>
    private const string Interfaces = "IONetworkInterface";

    /// <inheritdoc />
    protected override string SourceName => Interfaces;

    /// <inheritdoc />
    private protected override NetworkAdapterSnapshot[] Read(MacOSReader reader)
    {
        var drivers = reader.System.GetRegistryEntries(Interfaces).ToLookup(e => e.Properties.Text("BSD Name"));
        return [.. reader.System.GetNetworkInterfaces()
            .Where(item => !item.Loopback)
            .Select(item => Map(item, drivers[item.Name].FirstOrDefault(), reader.HostName))];
    }

    /// <summary>Reads one network interface.</summary>
    /// <param name="item">The interface.</param>
    /// <param name="device">Its entry in the registry, or <c>null</c> if it has none.</param>
    /// <param name="host">The name of the computer.</param>
    /// <returns>The snapshot.</returns>
    private static NetworkAdapterSnapshot Map(NetworkInterfaceInfo item, RegistryEntry? device, string? host)
    {
        var name = item.DisplayName ?? item.Name;
        return new NetworkAdapterSnapshot
        {
            AdapterType = item.Type switch { "Ethernet" => "Ethernet 802.3", "IEEE80211" => "Wireless", _ => null },
            AdapterTypeId = item.Type switch
            {
                "Ethernet" => NetworkAdapterType.Ethernet,
                "IEEE80211" => NetworkAdapterType.Wireless,
                _ => null,
            },
            Caption = name,
            DeviceId = item.Name,
            Index = item.Index,
            Installed = true,
            InterfaceIndex = item.Index,
            MacAddress = item.MacAddress,
            Name = name,
            NetConnectionId = item.Name,
            NetConnectionStatus = item.Up ? NetConnectionStatus.Connected : NetConnectionStatus.Disconnected,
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

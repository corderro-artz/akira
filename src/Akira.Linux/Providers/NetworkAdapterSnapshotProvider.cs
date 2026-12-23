namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="NetworkAdapterSnapshot"/> from /sys/class/net.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class NetworkAdapterSnapshotProvider(ILinuxSystem? system = null)
    : LinuxSnapshotProvider<NetworkAdapterSnapshot[]>(system)
{
    /// <summary>The type of Ethernet and Wi-Fi interfaces (ARPHRD_ETHER).</summary>
    private const string Ethernet = "1";

    /// <inheritdoc />
    protected override string SourceName => Network.Path;

    /// <inheritdoc />
    private protected override NetworkAdapterSnapshot[] Read(LinuxReader reader) =>
        [.. Network.Interfaces(reader).Select(name => Map(reader, name))];

    /// <summary>Reads one network interface.</summary>
    /// <param name="reader">Reads the files.</param>
    /// <param name="name">The name of the interface, such as <c>eth0</c>.</param>
    /// <returns>The snapshot.</returns>
    private static NetworkAdapterSnapshot Map(LinuxReader reader, string name)
    {
        var path = $"{Network.Path}/{name}";
        var (vendor, product) = PciIds.Find(reader, $"{path}/device");
        var device = reader.LinkName($"{path}/device");
        var state = reader.Text($"{path}/operstate");
        var index = Network.Index(reader, name);
        var wireless = reader.System.List($"{path}/wireless") is not null;
        return new NetworkAdapterSnapshot
        {
            AdapterType = wireless ? "Wireless" : reader.Text($"{path}/type") == Ethernet ? "Ethernet 802.3" : null,
            AdapterTypeId = wireless ? NetworkAdapterType.Wireless
                : reader.Text($"{path}/type") == Ethernet ? NetworkAdapterType.Ethernet : null,
            Caption = product ?? name,
            DeviceId = name,
            Index = index,
            Installed = true,
            InterfaceIndex = index,
            MacAddress = Network.MacAddress(reader, name),
            Manufacturer = vendor,
            Name = product ?? name,
            NetConnectionId = name,
            NetConnectionStatus = state switch
            {
                "up" => NetConnectionStatus.Connected,
                "down" => reader.Text($"{path}/carrier") == "0"
                    ? NetConnectionStatus.MediaDisconnected
                    : NetConnectionStatus.Disconnected,
                "lowerlayerdown" => NetConnectionStatus.MediaDisconnected,
                _ => null,
            },
            NetEnabled = state switch { "up" => true, "down" or "lowerlayerdown" => false, _ => null },
            PhysicalAdapter = device is not null,
            PnpDeviceId = device,
            ProductName = product,
            ServiceName = reader.LinkName($"{path}/device/driver"),
            // In megabits per second. Reads as -1 when there is no link.
            Speed = reader.Number($"{path}/speed") * 1_000_000,
            SystemName = reader.HostName,
        };
    }
}

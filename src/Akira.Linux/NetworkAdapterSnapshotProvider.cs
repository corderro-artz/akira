namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="NetworkAdapterSnapshot"/> from /sys/class/net.</summary>
/// <param name="system">The system to read.</param>
public sealed class NetworkAdapterSnapshotProvider(ILinuxSystem system)
    : LinuxSnapshotProvider<NetworkAdapterSnapshot[]>(system)
{
    private const string Ethernet = "1";

    /// <inheritdoc />
    protected override string SourceName => Network.Path;

    private protected override NetworkAdapterSnapshot[] Read(LinuxReader reader) =>
        [.. Network.Interfaces(reader).Select(name => Map(reader, name))];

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
            AdapterTypeId = wireless ? (ushort)9 : reader.Text($"{path}/type") == Ethernet ? (ushort)0 : null,
            Caption = product ?? name,
            DeviceID = name,
            Index = index,
            Installed = true,
            InterfaceIndex = index,
            MACAddress = Network.MacAddress(reader, name),
            Manufacturer = vendor,
            Name = product ?? name,
            NetConnectionID = name,
            // 0 = disconnected, 2 = connected, 7 = media disconnected.
            NetConnectionStatus = state switch
            {
                "up" => 2,
                "down" => reader.Text($"{path}/carrier") == "0" ? (ushort)7 : (ushort)0,
                "lowerlayerdown" => 7,
                _ => null,
            },
            NetEnabled = state switch { "up" => true, "down" or "lowerlayerdown" => false, _ => null },
            PhysicalAdapter = device is not null,
            PNPDeviceID = device,
            ProductName = product,
            ServiceName = reader.LinkName($"{path}/device/driver"),
            // In megabits per second. Reads as -1 when there is no link.
            Speed = reader.Number($"{path}/speed") * 1_000_000,
            SystemName = reader.HostName,
        };
    }
}

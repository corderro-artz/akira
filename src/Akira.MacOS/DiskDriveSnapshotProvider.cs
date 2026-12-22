namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="DiskDriveSnapshot"/> from the storage drivers.</summary>
/// <param name="system">The system to read.</param>
public sealed class DiskDriveSnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<DiskDriveSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Disks.Source;

    private protected override DiskDriveSnapshot[] Read(MacOSReader reader)
    {
        var media = Disks.Media(reader);
        return [.. Disks.Drives(media).Select(disk => Map(disk, media, reader.HostName))];
    }

    private static DiskDriveSnapshot Map(RegistryEntry disk, IReadOnlyList<RegistryEntry> media, string? host)
    {
        var path = Disks.Path(disk);
        // The driver of the device holds these, somewhere above the disk.
        var device = Group(disk, "Device Characteristics");
        var protocol = Group(disk, "Protocol Characteristics");
        var model = device.Text("Product Name");
        var size = disk.Properties.Number("Size");
        var sector = disk.Properties.Number("Preferred Block Size");
        return new DiskDriveSnapshot
        {
            BytesPerSector = Parse.UInt(sector),
            Caption = model ?? path,
            DeviceID = path,
            FirmwareRevision = device.Text("Product Revision Level"),
            Index = Disks.Number(disk),
            InterfaceType = protocol.Text("Physical Interconnect"),
            Manufacturer = device.Text("Vendor Name"),
            MediaLoaded = size is null ? null : size > 0,
            MediaType = disk.Properties.Flag("Removable") == true ? "Removable media"
                : protocol.Text("Physical Interconnect Location") switch
                {
                    "Internal" => "Fixed hard disk media",
                    "External" => "External hard disk media",
                    _ => null,
                },
            Model = model,
            Name = path,
            Partitions = (uint)Disks.Partitions(media, disk).Count(),
            SerialNumber = device.Text("Serial Number"),
            Size = size,
            SystemName = host,
            TotalSectors = sector is > 0 ? size / sector : null,
        };
    }

    private static IReadOnlyDictionary<string, object?> Group(RegistryEntry disk, string key) =>
        (disk.WithParents().FirstOrDefault(e => e.Properties.ContainsKey(key)) ?? disk).Properties.Group(key);
}

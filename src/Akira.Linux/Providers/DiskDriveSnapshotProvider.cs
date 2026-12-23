namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="DiskDriveSnapshot"/> from /sys/block and the udev database.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class DiskDriveSnapshotProvider(ILinuxSystem? system = null) : LinuxSnapshotProvider<DiskDriveSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => BlockDevices.Path;

    /// <inheritdoc />
    private protected override DiskDriveSnapshot[] Read(LinuxReader reader) =>
        [.. BlockDevices.Disks(reader).Select((name, index) => Map(reader, name, (uint)index))];

    /// <summary>Reads one disk.</summary>
    /// <param name="reader">Reads the files.</param>
    /// <param name="name">The name of the disk, such as <c>sda</c>.</param>
    /// <param name="index">The number of the disk.</param>
    /// <returns>The snapshot.</returns>
    private static DiskDriveSnapshot Map(LinuxReader reader, string name, uint index)
    {
        var path = $"{BlockDevices.Path}/{name}";
        var udev = reader.Udev(name);
        var model = reader.Text($"{path}/device/model") ?? udev.Get("ID_MODEL");
        var sectors = reader.Number($"{path}/size");
        // The device of a SCSI or SATA disk is named host:channel:target:unit.
        var address = reader.LinkName($"{path}/device")?.Split(':') is { Length: 4 } parts ? parts : null;
        return new DiskDriveSnapshot
        {
            BytesPerSector = Parse.UInt(reader.Number($"{path}/queue/logical_block_size")),
            Caption = model ?? name,
            DeviceId = $"/dev/{name}",
            FirmwareRevision = reader.Text($"{path}/device/firmware_rev") ?? reader.Text($"{path}/device/rev"),
            Index = index,
            InterfaceType = name.StartsWith("nvme", StringComparison.Ordinal) ? "NVMe"
                : name.StartsWith("vd", StringComparison.Ordinal) ? "VirtIO"
                : udev.Get("ID_BUS")?.ToUpperInvariant() ?? (address is null ? null : "SCSI"),
            Manufacturer = reader.Text($"{path}/device/vendor"),
            MediaLoaded = sectors is null ? null : sectors > 0,
            MediaType = reader.Text($"{path}/removable") switch
            {
                "0" => "Fixed hard disk media",
                "1" => "Removable media",
                _ => null,
            },
            Model = model,
            Name = $"/dev/{name}",
            Partitions = (uint)BlockDevices.Partitions(reader, name).Count,
            ScsiBus = Parse.UInt(Parse.Number(address?[1])),
            ScsiLogicalUnit = Parse.UShort(Parse.Number(address?[3])),
            ScsiPort = Parse.UShort(Parse.Number(address?[0])),
            ScsiTargetId = Parse.UShort(Parse.Number(address?[2])),
            SerialNumber = reader.Text($"{path}/device/serial") ?? udev.Get("ID_SERIAL_SHORT"),
            Size = sectors * BlockDevices.SectorSize,
            SystemName = reader.HostName,
            TotalSectors = sectors,
        };
    }
}

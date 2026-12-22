namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="DiskPartitionSnapshot"/> from /sys/block and the udev database.</summary>
/// <param name="system">The system to read.</param>
public sealed class DiskPartitionSnapshotProvider(ILinuxSystem system)
    : LinuxSnapshotProvider<DiskPartitionSnapshot[]>(system)
{
    private const string EfiSystemPartition = "c12a7328-f81f-11d2-ba4b-00a0c93ec93b";

    /// <inheritdoc />
    protected override string SourceName => BlockDevices.Path;

    private protected override DiskPartitionSnapshot[] Read(LinuxReader reader) =>
        [.. BlockDevices.Disks(reader).SelectMany((disk, index) =>
            BlockDevices.Partitions(reader, disk).Select(name => Map(reader, disk, (uint)index, name)))];

    private static DiskPartitionSnapshot Map(LinuxReader reader, string disk, uint diskIndex, string name)
    {
        var path = $"{BlockDevices.Path}/{disk}/{name}";
        var udev = reader.Udev(name);
        var type = udev.Get("ID_PART_ENTRY_TYPE");
        var sectors = reader.Number($"{path}/size");
        return new DiskPartitionSnapshot
        {
            BlockSize = BlockDevices.SectorSize,
            BootPartition = type is null ? null : type == EfiSystemPartition,
            Caption = udev.Get("ID_PART_ENTRY_NAME") ?? name,
            DeviceID = $"/dev/{name}",
            DiskIndex = diskIndex,
            // Linux numbers partitions from 1, Windows from 0.
            Index = Parse.UInt(reader.Number($"{path}/partition") - 1),
            Name = $"/dev/{name}",
            NumberOfBlocks = sectors,
            Size = sectors * BlockDevices.SectorSize,
            StartingOffset = reader.Number($"{path}/start") * BlockDevices.SectorSize,
            SystemName = reader.HostName,
            Type = type,
        };
    }
}

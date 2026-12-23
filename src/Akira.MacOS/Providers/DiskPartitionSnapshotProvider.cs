namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="DiskPartitionSnapshot"/> from the storage drivers.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class DiskPartitionSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<DiskPartitionSnapshot[]>(system)
{
    /// <summary>The type of the partition that the firmware starts from.</summary>
    private const string EfiSystemPartition = "C12A7328-F81F-11D2-BA4B-00A0C93EC93B";

    /// <inheritdoc />
    protected override string SourceName => Disks.Source;

    /// <inheritdoc />
    private protected override DiskPartitionSnapshot[] Read(MacOSReader reader)
    {
        var media = Disks.Media(reader);
        return [.. from disk in Disks.Drives(media)
                   from partition in Disks.Partitions(media, disk)
                   select Map(partition, disk, reader.HostName)];
    }

    /// <summary>Reads one partition.</summary>
    /// <param name="partition">The partition.</param>
    /// <param name="disk">The disk that contains it.</param>
    /// <param name="host">The name of the computer.</param>
    /// <returns>The snapshot.</returns>
    private static DiskPartitionSnapshot Map(RegistryEntry partition, RegistryEntry disk, string? host)
    {
        var path = Disks.Path(partition);
        var type = partition.Properties.Text("Content");
        var size = partition.Properties.Number("Size");
        var block = partition.Properties.Number("Preferred Block Size");
        return new DiskPartitionSnapshot
        {
            BlockSize = block,
            BootPartition = type is null ? null : type.Equals(EfiSystemPartition, StringComparison.OrdinalIgnoreCase),
            Caption = partition.Name.Length > 0 ? partition.Name : path,
            DeviceId = path,
            DiskIndex = Disks.Number(disk),
            // macOS numbers partitions from 1, Windows from 0.
            Index = Parse.UInt(partition.Properties.Number("Partition ID") - 1),
            Name = path,
            NumberOfBlocks = block is > 0 ? size / block : null,
            Size = size,
            StartingOffset = partition.Properties.Number("Base"),
            SystemName = host,
            Type = type,
        };
    }
}

namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="LogicalDiskSnapshot"/>, one for each mounted disk or network share.</summary>
/// <param name="system">The system to read.</param>
public sealed class LogicalDiskSnapshotProvider(ILinuxSystem system)
    : LinuxSnapshotProvider<LogicalDiskSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Mounts.Source;

    private protected override LogicalDiskSnapshot[] Read(LinuxReader reader)
    {
        var labels = BlockDevices.Links(reader, "by-label");
        var ids = BlockDevices.Links(reader, "by-uuid");
        return [.. Mounts.Read(reader).Select(mount =>
        {
            var name = Mounts.KernelName(reader, mount.Device);
            var space = Mounts.Space(reader, mount);
            return new LogicalDiskSnapshot
            {
                Access = mount.ReadOnly ? (ushort)1 : (ushort)3,
                Caption = mount.Path,
                DeviceID = mount.Path,
                DriveType = Mounts.DriveType(reader, mount.Remote, name),
                FileSystem = mount.FileSystem,
                FreeSpace = space?.Free,
                Name = mount.Path,
                ProviderName = mount.Remote ? mount.Device : null,
                Size = space?.Total,
                SystemName = reader.HostName,
                VolumeName = labels.Get(name),
                VolumeSerialNumber = ids.Get(name),
            };
        })];
    }
}

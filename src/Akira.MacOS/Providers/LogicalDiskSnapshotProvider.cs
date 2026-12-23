namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Reads <see cref="LogicalDiskSnapshot"/>, one for each mounted disk or network share. Leaves out
/// the volumes that macOS hides, such as those for updates and swap files.
/// </summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class LogicalDiskSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<LogicalDiskSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Mounts.Source;

    /// <inheritdoc />
    private protected override LogicalDiskSnapshot[] Read(MacOSReader reader)
    {
        var media = Disks.Media(reader);
        return [.. Mounts.Read(reader).Where(m => !m.Hidden).Select(mount => new LogicalDiskSnapshot
        {
            Access = Mounts.Access(mount),
            BlockSize = mount.BlockSize,
            Caption = mount.Path,
            DeviceId = mount.Path,
            DriveType = Mounts.GetDriveType(mount, media),
            FileSystem = mount.FileSystem,
            FreeSpace = mount.Free,
            Name = mount.Path,
            ProviderName = mount.Local ? null : Mounts.WithoutUser(mount.Device),
            Size = mount.Total,
            SystemName = reader.HostName,
            VolumeName = mount.VolumeName,
            VolumeSerialNumber = mount.VolumeId,
        })];
    }
}

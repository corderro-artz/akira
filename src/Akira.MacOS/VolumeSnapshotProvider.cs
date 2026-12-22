namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Reads <see cref="VolumeSnapshot"/>, one for each local volume, including those that are not
/// mounted. The volumes in one APFS container share its capacity and free space.
/// </summary>
/// <param name="system">The system to read.</param>
public sealed class VolumeSnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<VolumeSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Mounts.Source;

    private protected override VolumeSnapshot[] Read(MacOSReader reader)
    {
        var media = Disks.Media(reader);
        var host = reader.HostName;
        var mounted = Mounts.Read(reader).Where(m => m.Local).ToArray();
        var swap = reader.KernelText("vm.swapfileprefix") ?? "/System/Volumes/VM/swapfile";
        return [.. mounted
            .Select(mount => new VolumeSnapshot
            {
                Access = Mounts.Access(mount),
                BlockSize = mount.BlockSize,
                BootVolume = mount.Path == "/",
                Capacity = mount.Total,
                Caption = mount.Path,
                DeviceID = mount.Device,
                DriveType = Mounts.DriveType(mount, media),
                FileSystem = mount.FileSystem,
                FreeSpace = mount.Free,
                Label = mount.VolumeName,
                Name = mount.Path,
                PageFilePresent = swap[..swap.LastIndexOf('/')] == mount.Path,
                SystemName = host,
            })
            .Concat(media
                .Where(m => m.ClassName == "AppleAPFSVolume" && !IsMounted(Disks.Path(m), mounted))
                .Select(volume => new VolumeSnapshot
                {
                    BootVolume = false,
                    Capacity = volume.Properties.Number("Size"),
                    Caption = Disks.Path(volume),
                    DeviceID = Disks.Path(volume),
                    FileSystem = "apfs",
                    Label = volume.Properties.Text("FullName"),
                    Name = Disks.Path(volume),
                    PageFilePresent = false,
                    SystemName = host,
                }))
            .OrderBy(v => v.DeviceID, StringComparer.Ordinal)];
    }

    // The system runs from a snapshot of its volume, such as disk1s5s1 of disk1s5.
    private static bool IsMounted(string device, MountedFileSystem[] mounted) =>
        mounted.Any(m => m.Device == device || m.Device.StartsWith(device + "s", StringComparison.Ordinal));
}

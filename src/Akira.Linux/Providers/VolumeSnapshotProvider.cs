namespace Vaporsoft.Akira.Linux;

/// <summary>
/// Reads <see cref="VolumeSnapshot"/>, one for each local file system, including those that
/// are not mounted.
/// </summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class VolumeSnapshotProvider(ILinuxSystem? system = null) : LinuxSnapshotProvider<VolumeSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "/dev/disk/by-uuid";

    /// <inheritdoc />
    private protected override VolumeSnapshot[] Read(LinuxReader reader)
    {
        var mounts = Mounts.Read(reader)
            .Where(m => !m.Remote)
            .GroupBy(m => Mounts.KernelName(reader, m.Device))
            .ToDictionary(group => group.Key, group => group.First());
        var labels = BlockDevices.Links(reader, "by-label");
        var swaps = reader.Lines("/proc/swaps").Skip(1).Select(line => line.Split(' ', '\t')[0]).ToArray();
        return [.. mounts.Keys.Union(BlockDevices.Links(reader, "by-uuid").Keys)
            .Order(StringComparer.Ordinal)
            .Select(name =>
            {
                var mount = mounts.GetValueOrDefault(name);
                var space = mount is null ? null : Mounts.Space(reader, mount);
                var device = mount?.Device ?? $"/dev/{name}";
                return new VolumeSnapshot
                {
                    Access = mount is null ? null : mount.ReadOnly ? StorageAccess.Readable : StorageAccess.ReadWrite,
                    BootVolume = mount?.Path == "/",
                    Capacity = space?.Total
                        ?? reader.Number($"/sys/class/block/{name}/size") * BlockDevices.SectorSize,
                    Caption = mount?.Path ?? device,
                    DeviceId = device,
                    DriveType = Mounts.GetDriveType(reader, remote: false, name),
                    FileSystem = mount?.FileSystem ?? reader.Udev(name).Get("ID_FS_TYPE"),
                    FreeSpace = space?.Free,
                    Label = labels.Get(name),
                    Name = mount?.Path ?? device,
                    PageFilePresent = swaps.Any(swap =>
                        swap == device || (mount is not null && mount.Path != "/" &&
                            swap.StartsWith(mount.Path + "/", StringComparison.Ordinal))),
                    SystemName = reader.HostName,
                    SystemVolume = mount?.Path is "/boot" or "/boot/efi" or "/efi",
                };
            })];
    }
}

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
        var mounts = Mounts.All(reader)
            .Where(m => !m.Remote)
            .GroupBy(m => Mounts.KernelName(reader, m.Device))
            .ToDictionary(group => group.Key, group => group.OrderBy(m => m.Path == "/" ? 0 : m.Path is "/boot" or "/boot/efi" or "/efi" ? 1 : 2).ThenBy(m => m.Path.Length).ThenBy(m => m.Path, StringComparer.Ordinal).ToArray());
        var labels = BlockDevices.Links(reader, "by-label");
        var swaps = reader.Lines("/proc/swaps").Skip(1).Select(line => line.Split(' ', '\t')[0]).ToArray();
        return [.. mounts.Keys.Union(BlockDevices.Links(reader, "by-uuid").Keys)
            .Order(StringComparer.Ordinal)
            .Select(name =>
            {
                var aliases = mounts.GetValueOrDefault(name);
                var mount = aliases?.FirstOrDefault();
                var space = mount is null ? null : Mounts.Space(reader, mount);
                var device = mount?.Device ?? $"/dev/{name}";
                return new VolumeSnapshot
                {
                    Access = mount is null ? null : mount.ReadOnly ? StorageAccess.Readable : StorageAccess.ReadWrite,
                    BootVolume = aliases?.Any(m => m.Path == "/") ?? false,
                    MountPoints = aliases == null ? [] : [.. aliases.Select(m => m.Path).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)],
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
                        swap == device || aliases?.Any(m => m.Path != "/" && swap.StartsWith(m.Path + "/", StringComparison.Ordinal)) == true),
                    SystemName = reader.HostName,
                    SystemVolume = aliases?.Any(m => m.Path is "/boot" or "/boot/efi" or "/efi") ?? false,
                };
            })];
    }
}

namespace Vaporsoft.Akira.MacOS;

/// <summary>Mounted file systems that hold files on a disk or a server.</summary>
internal static class Mounts
{
    /// <summary>The function that lists the mounts.</summary>
    public const string Source = "getfsstat";

    /// <summary>Lists them by mount point, without those of the kernel, such as /dev.</summary>
    /// <param name="reader">Reads the mounts.</param>
    /// <returns>The mounts.</returns>
    public static IEnumerable<MountedFileSystem> Read(MacOSReader reader) =>
        reader.System.GetMounts()
            .Where(m => m.Local ? m.Device.StartsWith("/dev/", StringComparison.Ordinal) : m.FileSystem != "autofs")
            .OrderBy(m => m.Path, StringComparer.Ordinal);

    /// <summary>Returns whether a file system can be written.</summary>
    /// <param name="mount">The mount.</param>
    /// <returns>The access.</returns>
    public static StorageAccess Access(MountedFileSystem mount) =>
        mount.ReadOnly ? StorageAccess.Readable : StorageAccess.ReadWrite;

    /// <summary>Finds the type of a drive.</summary>
    /// <param name="mount">The mount.</param>
    /// <param name="media">The media that <see cref="Disks.Media"/> returned.</param>
    /// <returns>The type.</returns>
    public static DriveType GetDriveType(MountedFileSystem mount, IReadOnlyList<RegistryEntry> media)
    {
        if (!mount.Local)
            return DriveType.Network;
        if (mount.FileSystem is "cd9660" or "udf")
            return DriveType.CDRom;
        return media.Any(m => Disks.Path(m) == mount.Device && m.Properties.Flag("Removable") == true)
            ? DriveType.Removable
            : DriveType.Fixed;
    }

    /// <summary>Removes the user name, and password if there is one, from the address of a share.</summary>
    /// <param name="address">The address.</param>
    /// <returns>The address without them.</returns>
    public static string WithoutUser(string address)
    {
        var start = address.IndexOf("//", StringComparison.Ordinal) + 2;
        var end = start < 2 ? -1 : address.IndexOf('/', start);
        var at = start < 2 ? -1 : address.LastIndexOf('@', end < 0 ? address.Length - 1 : end);
        return at < start ? address : address[..start] + address[(at + 1)..];
    }
}

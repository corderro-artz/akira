namespace Vaporsoft.Akira.MacOS;

/// <summary>Mounted file systems that hold files on a disk or a server.</summary>
internal static class Mounts
{
    public const string Source = "getfsstat";

    /// <summary>Lists them by mount point, without those of the kernel, such as /dev.</summary>
    public static IEnumerable<MountedFileSystem> Read(MacOSReader reader) =>
        reader.System.GetMounts()
            .Where(m => m.Local ? m.Device.StartsWith("/dev/", StringComparison.Ordinal) : m.FileSystem != "autofs")
            .OrderBy(m => m.Path, StringComparer.Ordinal);

    /// <summary>Returns the Win32 value: 1 = read, 3 = read and write.</summary>
    public static ushort Access(MountedFileSystem mount) => mount.ReadOnly ? (ushort)1 : (ushort)3;

    /// <summary>Returns the Win32 drive type: 2 = removable, 3 = local, 4 = network, 5 = optical.</summary>
    public static uint DriveType(MountedFileSystem mount, IReadOnlyList<RegistryEntry> media)
    {
        if (!mount.Local)
            return 4;
        if (mount.FileSystem is "cd9660" or "udf")
            return 5;
        return media.Any(m => Disks.Path(m) == mount.Device && m.Properties.Flag("Removable") == true) ? 2u : 3u;
    }

    /// <summary>Removes the user name, and password if there is one, from the address of a share.</summary>
    public static string WithoutUser(string address)
    {
        var start = address.IndexOf("//", StringComparison.Ordinal) + 2;
        var end = start < 2 ? -1 : address.IndexOf('/', start);
        var at = start < 2 ? -1 : address.LastIndexOf('@', end < 0 ? address.Length - 1 : end);
        return at < start ? address : address[..start] + address[(at + 1)..];
    }
}

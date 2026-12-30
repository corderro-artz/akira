using System.Text.RegularExpressions;

namespace Vaporsoft.Akira.Linux;

/// <summary>Mounted file systems that hold files on a disk or a server.</summary>
internal static partial class Mounts
{
    /// <summary>The file with the mounts that this process sees.</summary>
    public const string Source = "/proc/self/mounts";

    /// <summary>The file systems that are on a server.</summary>
    private static readonly HashSet<string> RemoteTypes = new(StringComparer.Ordinal)
    {
        "nfs", "nfs4", "cifs", "smb3", "ceph", "glusterfs", "fuse.sshfs", "9p", "afs",
    };

    /// <summary>
    /// Lists each device once, at its shortest mount point, because containers and bind mounts
    /// repeat devices. Leaves out kernel file systems and the disk images of snap packages.
    /// </summary>
    /// <param name="reader">Reads the file.</param>
    /// <returns>The mounts, sorted by path.</returns>
    public static IReadOnlyList<Mount> Read(LinuxReader reader) =>
        [.. All(reader).GroupBy(m => m.Device).Select(group => group.MinBy(m => m.Path.Length)!)
            .OrderBy(m => m.Path, StringComparer.Ordinal)];

    /// <summary>Lists all observed local and remote filesystem mounts including aliases.</summary>
    /// <param name="reader">Reads the file.</param>
    /// <returns>Mounts before collapsing repeated devices.</returns>
    public static IReadOnlyList<Mount> All(LinuxReader reader) =>
        [.. reader.Lines(Source)
            .Select(line => line.Split(' '))
            .Where(parts => parts.Length >= 4)
            .Select(parts => new Mount(
                Unescape(parts[0]), Unescape(parts[1]), parts[2],
                parts[3].Split(',').Contains("ro"), RemoteTypes.Contains(parts[2])))
            .Where(m => m.Remote || m.FileSystem == "zfs" ||
                (m.Device.StartsWith("/dev/", StringComparison.Ordinal) && m.FileSystem != "squashfs"))
            .OrderBy(m => m.Path, StringComparer.Ordinal)];

    /// <summary>Returns the size of a local mount. An unreachable server would block the call forever.</summary>
    /// <param name="reader">Reads the size.</param>
    /// <param name="mount">The mount.</param>
    /// <returns>The size, or <c>null</c> if it is not known.</returns>
    public static FileSystemSpace? Space(LinuxReader reader, Mount mount) =>
        mount.Remote ? null : reader.System.GetSpace(mount.Path);

    /// <summary>Returns the kernel name of a device, following links such as /dev/mapper/root to dm-0.</summary>
    /// <param name="reader">Reads the link.</param>
    /// <param name="device">The path of the device.</param>
    /// <returns>The name, such as <c>sda1</c>.</returns>
    public static string KernelName(LinuxReader reader, string device) =>
        reader.LinkName(device) ?? device[(device.LastIndexOf('/') + 1)..];

    /// <summary>Finds the type of a drive.</summary>
    /// <param name="reader">Reads the files of the device.</param>
    /// <param name="remote">Whether the drive is on a server.</param>
    /// <param name="kernelName">The name that <see cref="KernelName"/> returned.</param>
    /// <returns>The type.</returns>
    public static DriveType GetDriveType(LinuxReader reader, bool remote, string kernelName)
    {
        if (remote)
            return DriveType.Network;
        if (kernelName.StartsWith("sr", StringComparison.Ordinal))
            return DriveType.CDRom;

        // Only disks have a "removable" file. A partition is inside the directory of its disk.
        var removable = reader.Text($"/sys/class/block/{kernelName}/removable")
            ?? (BlockDevices.Disks(reader)
                .FirstOrDefault(d => kernelName.StartsWith(d, StringComparison.Ordinal)) is { } disk
                    ? reader.Text($"{BlockDevices.Path}/{disk}/removable")
                    : null);
        return removable == "1" ? DriveType.Removable : DriveType.Fixed;
    }

    /// <summary>
    /// Restores spaces and similar characters, which are written as three octal digits, such as
    /// <c>\040</c>.
    /// </summary>
    /// <param name="text">The text from the file.</param>
    /// <returns>The original text.</returns>
    private static string Unescape(string text) =>
        Octal().Replace(text, match => ((char)Convert.ToInt32(match.Groups[1].Value, 8)).ToString());

    /// <summary>Matches a character that is written as octal digits.</summary>
    /// <returns>The expression, with the digits as its group.</returns>
    [GeneratedRegex(@"\\([0-7]{3})")]
    private static partial Regex Octal();
}

using System.Text.RegularExpressions;

namespace Vaporsoft.Akira.Linux;

internal sealed record Mount(string Device, string Path, string FileSystem, bool ReadOnly, bool Remote);

/// <summary>Mounted file systems that hold files on a disk or a server.</summary>
internal static partial class Mounts
{
    public const string Source = "/proc/self/mounts";

    private static readonly HashSet<string> RemoteTypes = new(StringComparer.Ordinal)
    {
        "nfs", "nfs4", "cifs", "smb3", "ceph", "glusterfs", "fuse.sshfs", "9p", "afs",
    };

    /// <summary>
    /// Lists each device once, at its shortest mount point, because containers and bind mounts
    /// repeat devices. Leaves out kernel file systems and the disk images of snap packages.
    /// </summary>
    public static IReadOnlyList<Mount> Read(LinuxReader reader) =>
        [.. reader.Lines(Source)
            .Select(line => line.Split(' '))
            .Where(parts => parts.Length >= 4)
            .Select(parts => new Mount(
                Unescape(parts[0]), Unescape(parts[1]), parts[2],
                parts[3].Split(',').Contains("ro"), RemoteTypes.Contains(parts[2])))
            .Where(m => m.Remote || m.FileSystem == "zfs" ||
                (m.Device.StartsWith("/dev/", StringComparison.Ordinal) && m.FileSystem != "squashfs"))
            .GroupBy(m => m.Device)
            .Select(group => group.MinBy(m => m.Path.Length)!)
            .OrderBy(m => m.Path, StringComparer.Ordinal)];

    /// <summary>Returns the size of a local mount. An unreachable server would block the call forever.</summary>
    public static FileSystemSpace? Space(LinuxReader reader, Mount mount) =>
        mount.Remote ? null : reader.System.GetSpace(mount.Path);

    /// <summary>Returns the kernel name of a device, following links such as /dev/mapper/root to dm-0.</summary>
    public static string KernelName(LinuxReader reader, string device) =>
        reader.LinkName(device) ?? device[(device.LastIndexOf('/') + 1)..];

    /// <summary>Returns the Win32 drive type: 2 = removable, 3 = local, 4 = network, 5 = optical.</summary>
    public static uint DriveType(LinuxReader reader, bool remote, string kernelName)
    {
        if (remote)
            return 4;
        if (kernelName.StartsWith("sr", StringComparison.Ordinal))
            return 5;

        // Only disks have a "removable" file. A partition is inside the directory of its disk.
        var removable = reader.Text($"/sys/class/block/{kernelName}/removable")
            ?? (BlockDevices.Disks(reader)
                .FirstOrDefault(d => kernelName.StartsWith(d, StringComparison.Ordinal)) is { } disk
                    ? reader.Text($"{BlockDevices.Path}/{disk}/removable")
                    : null);
        return removable == "1" ? 2u : 3u;
    }

    // Spaces and similar characters are written as three octal digits, such as \040.
    private static string Unescape(string text) =>
        Octal().Replace(text, match => ((char)Convert.ToInt32(match.Groups[1].Value, 8)).ToString());

    [GeneratedRegex(@"\\([0-7]{3})")]
    private static partial Regex Octal();
}

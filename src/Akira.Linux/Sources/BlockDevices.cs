namespace Vaporsoft.Akira.Linux;

/// <summary>Disks and partitions, from /sys/block.</summary>
internal static class BlockDevices
{
    /// <summary>The directory with one entry for each block device.</summary>
    public const string Path = "/sys/block";

    /// <summary>The kernel counts sizes in 512-byte sectors, whatever the disk uses.</summary>
    public const ulong SectorSize = 512;

    /// <summary>Lists physical and virtual machine disks, without loop devices, RAM disks and optical drives.</summary>
    /// <param name="reader">Reads the directory.</param>
    /// <returns>The names, such as <c>sda</c>.</returns>
    public static IReadOnlyList<string> Disks(LinuxReader reader)
    {
        reader.RequireDirectory(Path);
        return [.. reader.List(Path).Where(name =>
            !name.StartsWith("sr", StringComparison.Ordinal) &&
            !name.StartsWith("fd", StringComparison.Ordinal) &&
            reader.List($"{Path}/{name}/device").Count > 0)];
    }

    /// <summary>Lists the partitions of a disk in their order on it.</summary>
    /// <param name="reader">Reads the directory.</param>
    /// <param name="disk">The name of the disk.</param>
    /// <returns>The names, such as <c>sda1</c>.</returns>
    public static IReadOnlyList<string> Partitions(LinuxReader reader, string disk) =>
        [.. reader.List($"{Path}/{disk}")
            .Where(name => name.StartsWith(disk, StringComparison.Ordinal))
            .Where(name => reader.Number($"{Path}/{disk}/{name}/partition") is not null)
            .OrderBy(name => reader.Number($"{Path}/{disk}/{name}/partition"))];

    /// <summary>Maps device names such as <c>sda1</c> to the names of links to them, such as their UUIDs.</summary>
    /// <param name="reader">Reads the links.</param>
    /// <param name="kind">What the links are named after, such as <c>by-uuid</c>.</param>
    /// <returns>The names of the links, by device.</returns>
    public static Dictionary<string, string> Links(LinuxReader reader, string kind)
    {
        var directory = $"/dev/disk/{kind}";
        var links = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var name in reader.List(directory))
        {
            if (reader.LinkName($"{directory}/{name}") is { } device)
                links.TryAdd(device, name.Replace(@"\x20", " ", StringComparison.Ordinal));
        }

        return links;
    }
}

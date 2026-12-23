namespace Vaporsoft.Akira.MacOS;

/// <summary>Disks, partitions and volumes, which macOS all presents as media.</summary>
internal static class Disks
{
    /// <summary>The registry class of all media.</summary>
    public const string Source = "IOMedia";

    /// <summary>Lists all media by device name.</summary>
    /// <param name="reader">Reads the registry.</param>
    /// <returns>The media, such as disk0, disk0s1 and disk1.</returns>
    public static IReadOnlyList<RegistryEntry> Media(MacOSReader reader) =>
        [.. reader.System.GetRegistryEntries(Source)
            .Where(m => m.Properties.Text("BSD Name") is not null)
            .OrderBy(Number).ThenBy(m => m.Properties.Text("BSD Name"), StringComparer.Ordinal)];

    /// <summary>
    /// Returns the whole disks. An APFS container is presented as a disk too, but it is inside a
    /// partition of another one.
    /// </summary>
    /// <param name="media">The media that <see cref="Media"/> returned.</param>
    /// <returns>The disks.</returns>
    public static IEnumerable<RegistryEntry> Drives(IReadOnlyList<RegistryEntry> media) =>
        media.Where(m => m.Properties.Flag("Whole") == true && Container(m) is null);

    /// <summary>Returns the partitions of a disk.</summary>
    /// <param name="media">The media that <see cref="Media"/> returned.</param>
    /// <param name="disk">The disk.</param>
    /// <returns>The partitions.</returns>
    public static IEnumerable<RegistryEntry> Partitions(IReadOnlyList<RegistryEntry> media, RegistryEntry disk) =>
        media.Where(m => m.Properties.Number("Partition ID") is not null &&
            Container(m)?.Properties.Text("BSD Name") == disk.Properties.Text("BSD Name"));

    /// <summary>Returns the path of the device.</summary>
    /// <param name="media">The disk or partition.</param>
    /// <returns>The path, such as <c>/dev/disk0</c>.</returns>
    public static string Path(RegistryEntry media) => $"/dev/{media.Properties.Text("BSD Name")}";

    /// <summary>Returns the number of the disk in a name such as <c>disk1s2</c>.</summary>
    /// <param name="media">The disk or partition.</param>
    /// <returns>The number.</returns>
    public static uint? Number(RegistryEntry media) =>
        Parse.UInt(Parse.LeadingNumber(media.Properties.Text("BSD Name")?["disk".Length..]));

    /// <summary>Returns the nearest media above this one.</summary>
    /// <param name="media">The disk or partition.</param>
    /// <returns>The media that contains it, or <c>null</c> for a whole disk.</returns>
    private static RegistryEntry? Container(RegistryEntry media) =>
        media.WithParents().Skip(1).FirstOrDefault(p => p.Properties.Text("BSD Name") is not null);
}

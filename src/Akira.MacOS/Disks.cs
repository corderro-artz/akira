namespace Vaporsoft.Akira.MacOS;

/// <summary>Disks, partitions and volumes, which macOS all presents as media.</summary>
internal static class Disks
{
    public const string Source = "IOMedia";

    /// <summary>Lists all media by device name.</summary>
    public static IReadOnlyList<RegistryEntry> Media(MacOSReader reader) =>
        [.. reader.System.GetRegistryEntries(Source)
            .Where(m => m.Properties.Text("BSD Name") is not null)
            .OrderBy(Number).ThenBy(m => m.Properties.Text("BSD Name"), StringComparer.Ordinal)];

    /// <summary>
    /// Returns the whole disks. An APFS container is presented as a disk too, but it is inside a
    /// partition of another one.
    /// </summary>
    public static IEnumerable<RegistryEntry> Drives(IReadOnlyList<RegistryEntry> media) =>
        media.Where(m => m.Properties.Flag("Whole") == true && Container(m) is null);

    public static IEnumerable<RegistryEntry> Partitions(IReadOnlyList<RegistryEntry> media, RegistryEntry disk) =>
        media.Where(m => m.Properties.Number("Partition ID") is not null &&
            Container(m)?.Properties.Text("BSD Name") == disk.Properties.Text("BSD Name"));

    public static string Path(RegistryEntry media) => $"/dev/{media.Properties.Text("BSD Name")}";

    /// <summary>Returns the number of the disk in a name such as <c>disk1s2</c>.</summary>
    public static uint? Number(RegistryEntry media) =>
        Parse.UInt(Parse.LeadingNumber(media.Properties.Text("BSD Name")?["disk".Length..]));

    // The nearest media above this one.
    private static RegistryEntry? Container(RegistryEntry media) =>
        media.WithParents().Skip(1).FirstOrDefault(p => p.Properties.Text("BSD Name") is not null);
}

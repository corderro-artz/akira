namespace Vaporsoft.Akira.Linux;

/// <summary>Network interfaces, from /sys/class/net.</summary>
internal static class Network
{
    /// <summary>The directory with one entry for each interface.</summary>
    public const string Path = "/sys/class/net";

    /// <summary>Lists the network interfaces except loopback, which Windows does not report either.</summary>
    /// <param name="reader">Reads the directory.</param>
    /// <returns>The names, such as <c>eth0</c>.</returns>
    public static IEnumerable<string> Interfaces(LinuxReader reader)
    {
        reader.RequireDirectory(Path);
        // The directory can also hold plain files, such as bonding_masters.
        return reader.List(Path).Where(name => name != "lo" && reader.Text($"{Path}/{name}/ifindex") is not null);
    }

    /// <summary>Reads the hardware address of an interface.</summary>
    /// <param name="reader">Reads the file.</param>
    /// <param name="name">The name of the interface.</param>
    /// <returns>The address, or <c>null</c> if the interface has none.</returns>
    public static string? MacAddress(LinuxReader reader, string name) =>
        reader.Text($"{Path}/{name}/address") is { } address && address != "00:00:00:00:00:00"
            ? address.ToUpperInvariant()
            : null;

    /// <summary>Reads the number that the kernel gave an interface.</summary>
    /// <param name="reader">Reads the file.</param>
    /// <param name="name">The name of the interface.</param>
    /// <returns>The number.</returns>
    public static uint? Index(LinuxReader reader, string name) =>
        Parse.UInt(reader.Number($"{Path}/{name}/ifindex"));
}

namespace Vaporsoft.Akira.Linux;

internal static class Network
{
    public const string Path = "/sys/class/net";

    /// <summary>Lists the network interfaces except loopback, which Windows does not report either.</summary>
    public static IEnumerable<string> Interfaces(LinuxReader reader)
    {
        reader.RequireDirectory(Path);
        // The directory can also hold plain files, such as bonding_masters.
        return reader.List(Path).Where(name => name != "lo" && reader.Text($"{Path}/{name}/ifindex") is not null);
    }

    public static string? MacAddress(LinuxReader reader, string name) =>
        reader.Text($"{Path}/{name}/address") is { } address && address != "00:00:00:00:00:00"
            ? address.ToUpperInvariant()
            : null;

    public static uint? Index(LinuxReader reader, string name) =>
        Parse.UInt(reader.Number($"{Path}/{name}/ifindex"));
}

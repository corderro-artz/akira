using System.Text;

namespace Vaporsoft.Akira.Linux;

/// <summary>Graphics cards and their connectors, from /sys/class/drm.</summary>
internal static class Drm
{
    public const string Path = "/sys/class/drm";

    public static IEnumerable<string> Cards(LinuxReader reader) =>
        reader.List(Path).Where(n =>
            n.StartsWith("card", StringComparison.Ordinal) && n.Length > 4 && n.Skip(4).All(char.IsAsciiDigit));

    public static IEnumerable<string> ConnectedMonitors(LinuxReader reader) =>
        reader.List(Path).Where(n => n.Contains('-') && reader.Text($"{Path}/{n}/status") == "connected");

    /// <summary>Returns the preferred resolution of an enabled connector, which is its first mode.</summary>
    public static (uint Width, uint Height)? Resolution(LinuxReader reader, string connector)
    {
        if (reader.Text($"{Path}/{connector}/enabled") != "enabled" ||
            reader.Lines($"{Path}/{connector}/modes").FirstOrDefault()?.Split('x') is not [var width, var height])
            return null;

        return Parse.LeadingNumber(width) is { } w && Parse.LeadingNumber(height) is { } h ? ((uint)w, (uint)h) : null;
    }
}

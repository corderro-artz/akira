using System.Text;

namespace Vaporsoft.Akira.Linux;

/// <summary>Graphics cards and their connectors, from /sys/class/drm.</summary>
internal static class Drm
{
    /// <summary>The directory with one entry for each card and connector.</summary>
    public const string Path = "/sys/class/drm";

    /// <summary>Lists the graphics cards.</summary>
    /// <param name="reader">Reads the directory.</param>
    /// <returns>The names, such as <c>card0</c>.</returns>
    public static IEnumerable<string> Cards(LinuxReader reader) =>
        reader.List(Path).Where(n =>
            n.StartsWith("card", StringComparison.Ordinal) && n.Length > 4 && n.Skip(4).All(char.IsAsciiDigit));

    /// <summary>Lists the connectors with a monitor.</summary>
    /// <param name="reader">Reads the directory.</param>
    /// <returns>The names, such as <c>card0-HDMI-A-1</c>.</returns>
    public static IEnumerable<string> ConnectedMonitors(LinuxReader reader) =>
        reader.List(Path).Where(n => n.Contains('-') && reader.Text($"{Path}/{n}/status") == "connected");

    /// <summary>Returns the preferred resolution of an enabled connector, which is its first mode.</summary>
    /// <param name="reader">Reads the files of the connector.</param>
    /// <param name="connector">The name of the connector.</param>
    /// <returns>The resolution in pixels, or <c>null</c> if the connector is not in use.</returns>
    public static (uint Width, uint Height)? Resolution(LinuxReader reader, string connector)
    {
        if (reader.Text($"{Path}/{connector}/enabled") != "enabled" ||
            reader.Lines($"{Path}/{connector}/modes").FirstOrDefault()?.Split('x') is not [var width, var height])
            return null;

        return Parse.LeadingNumber(width) is { } w && Parse.LeadingNumber(height) is { } h ? ((uint)w, (uint)h) : null;
    }
}

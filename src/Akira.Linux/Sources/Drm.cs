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

    /// <summary>Returns the first advertised resolution of a connector, conventionally its preferred mode. This is never evidence of the current mode.</summary>
    /// <param name="reader">Reads the files of the connector.</param>
    /// <param name="connector">The name of the connector.</param>
    /// <returns>The advertised resolution in pixels, or null.</returns>
    public static (uint Width, uint Height)? Resolution(LinuxReader reader, string connector)
    {
        if (reader.Lines($"{Path}/{connector}/modes").FirstOrDefault()?.Split('x') is not [var width, var height])
            return null;

        return Parse.LeadingNumber(width) is { } w && Parse.LeadingNumber(height) is { } h ? ((uint)w, (uint)h) : null;
    }

    /// <summary>Identifies the DRM adapter associated with a connector name.</summary>
    /// <param name="connector">The DRM connector.</param>
    /// <returns>The card name.</returns>
    public static string Card(string connector) => connector.Split('-', 2)[0];

    /// <summary>Queries the current scanout mode rather than the list of supported modes.</summary>
    /// <param name="reader">Reads the running system.</param>
    /// <param name="connector">The DRM connector.</param>
    /// <returns>The active mode if accessible.</returns>
    public static LinuxDisplayMode? Current(LinuxReader reader, string connector) =>
        reader.Number($"{Path}/{connector}/connector_id") is > 0 and <= uint.MaxValue and var id
            ? reader.System.GetDisplayMode(Card(connector), (uint)id) : null;
}

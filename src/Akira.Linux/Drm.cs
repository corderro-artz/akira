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

    /// <summary>Reads the manufacturer code and model name from a monitor's EDID data.</summary>
    public static (string? Manufacturer, string? Model) Identify(byte[]? edid)
    {
        if (edid is not { Length: >= 128 })
            return default;

        // Three letters of five bits each, where 1 is A.
        var code = (edid[8] << 8) | edid[9];
        var manufacturer = string.Concat(
            new[] { 10, 5, 0 }.Select(shift => (char)('A' - 1 + ((code >> shift) & 0x1F))));

        for (var offset = 54; offset <= 108; offset += 18)
        {
            if (edid[offset] == 0 && edid[offset + 1] == 0 && edid[offset + 3] == 0xFC)
                return (manufacturer, Encoding.ASCII.GetString(edid, offset + 5, 13).Split('\n')[0].Trim());
        }

        return (manufacturer, null);
    }
}

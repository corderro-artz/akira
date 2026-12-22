using System.Text;

namespace Vaporsoft.Akira.Shared;

/// <summary>The data a monitor describes itself with.</summary>
internal static class Edid
{
    /// <summary>Reads the manufacturer code and model name from a monitor's EDID data.</summary>
    public static (string? Manufacturer, string? Model) Identify(byte[]? edid)
    {
        if (edid is not { Length: >= 128 })
            return default;

        var manufacturer = Manufacturer((edid[8] << 8) | edid[9]);

        for (var offset = 54; offset <= 108; offset += 18)
        {
            if (edid[offset] == 0 && edid[offset + 1] == 0 && edid[offset + 3] == 0xFC)
                return (manufacturer, Encoding.ASCII.GetString(edid, offset + 5, 13).Split('\n')[0].Trim());
        }

        return (manufacturer, null);
    }

    /// <summary>
    /// Decodes a manufacturer: three letters of five bits each, where 1 is A. Returns <c>null</c>
    /// for other codes, which virtual displays have.
    /// </summary>
    public static string? Manufacturer(int code)
    {
        var letters = string.Concat(new[] { 10, 5, 0 }.Select(shift => (char)('A' - 1 + ((code >> shift) & 0x1F))));
        return letters.All(char.IsAsciiLetterUpper) ? letters : null;
    }
}

using System.Text;

namespace Vaporsoft.Akira.Shared;

/// <summary>The data a monitor describes itself with.</summary>
internal static class Edid
{
    /// <summary>Reads the manufacturer code and model name from a monitor's EDID data.</summary>
    /// <param name="edid">The data, or <c>null</c> if the monitor has none.</param>
    /// <returns>The manufacturer code, such as <c>DEL</c>, and the model name.</returns>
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
    /// <param name="code">The code as a number.</param>
    /// <returns>The three letters.</returns>
    public static string? Manufacturer(int code)
    {
        string letters = new([Letter(10), Letter(5), Letter(0)]);
        return letters.All(char.IsAsciiLetterUpper) ? letters : null;

        char Letter(int shift) => (char)('A' - 1 + ((code >> shift) & 0x1F));
    }
}

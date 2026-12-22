using System.Globalization;

namespace Vaporsoft.Akira.Shared;

/// <summary>Converts text to values. Text without a valid value gives <c>null</c>.</summary>
internal static class Parse
{
    public static ulong? Number(string? text) =>
        ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : null;

    public static long? Signed(string? text) =>
        long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value) ? value : null;

    /// <summary>Parses the number at the start of a value with a unit, such as <c>512 KB</c> or <c>512K</c>.</summary>
    public static ulong? LeadingNumber(string? text)
    {
        if (text is null) return null;
        var length = text.TakeWhile(char.IsAsciiDigit).Count();
        return Number(text[..length]);
    }

    /// <summary>Converts to <see cref="uint"/>, using its largest value when the number does not fit.</summary>
    public static uint? UInt(ulong? value) => value is { } v ? (uint)Math.Min(v, uint.MaxValue) : null;

    public static ushort? UShort(ulong? value) => value is { } v ? (ushort)Math.Min(v, ushort.MaxValue) : null;

    public static Dictionary<string, string> KeyValues(IEnumerable<string> lines, char separator)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var line in lines)
        {
            var index = line.IndexOf(separator);
            if (index > 0 && !line.StartsWith('#'))
                values.TryAdd(line[..index].Trim(), line[(index + 1)..].Trim());
        }

        return values;
    }

    public static string? Get(this Dictionary<string, string> values, string key) =>
        values.TryGetValue(key, out var value) && value.Length > 0 ? value : null;

    /// <summary>Removes the shell quotes used by files such as /etc/os-release.</summary>
    public static string? Unquote(string? text) =>
        text is ['"' or '\'', .., var last] && last == text[0] ? text[1..^1] : text;
}

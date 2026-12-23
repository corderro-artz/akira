using System.Globalization;

namespace Vaporsoft.Akira.Shared;

/// <summary>Converts text to values. Text without a valid value gives <c>null</c>.</summary>
internal static class Parse
{
    /// <summary>Converts a whole number.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number, or <c>null</c> if the text is not one.</returns>
    public static ulong? Number(string? text) =>
        ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : null;

    /// <summary>Converts a whole number that can be negative.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number, or <c>null</c> if the text is not one.</returns>
    public static long? Signed(string? text) =>
        long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value) ? value : null;

    /// <summary>Parses the number at the start of a value with a unit, such as <c>512 KB</c> or <c>512K</c>.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number, or <c>null</c> if the text does not start with one.</returns>
    public static ulong? LeadingNumber(string? text)
    {
        if (text is null) return null;
        var length = text.TakeWhile(char.IsAsciiDigit).Count();
        return Number(text[..length]);
    }

    /// <summary>Converts to <see cref="uint"/>, using its largest value when the number does not fit.</summary>
    /// <param name="value">The number.</param>
    /// <returns>The converted number, or <c>null</c> if there is none.</returns>
    public static uint? UInt(ulong? value) => value is { } v ? (uint)Math.Min(v, uint.MaxValue) : null;

    /// <summary>
    /// Converts to <see cref="ushort"/>, using its largest value when the number does not fit.
    /// </summary>
    /// <param name="value">The number.</param>
    /// <returns>The converted number, or <c>null</c> if there is none.</returns>
    public static ushort? UShort(ulong? value) => value is { } v ? (ushort)Math.Min(v, ushort.MaxValue) : null;

    /// <summary>
    /// Reads lines with a key and a value. The first of a repeated key wins, and <c>#</c> starts a
    /// comment.
    /// </summary>
    /// <param name="lines">The lines.</param>
    /// <param name="separator">The character between key and value.</param>
    /// <returns>The values, by key.</returns>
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

    /// <summary>Returns a value, or <c>null</c> if it is missing or empty.</summary>
    /// <param name="values">The values, by key.</param>
    /// <param name="key">The key.</param>
    /// <returns>The value.</returns>
    public static string? Get(this Dictionary<string, string> values, string key) =>
        values.TryGetValue(key, out var value) && value.Length > 0 ? value : null;

    /// <summary>Removes the shell quotes used by files such as /etc/os-release.</summary>
    /// <param name="text">The text, or <c>null</c>.</param>
    /// <returns>The text without quotes.</returns>
    public static string? Unquote(string? text) =>
        text is ['"' or '\'', .., var last] && last == text[0] ? text[1..^1] : text;
}

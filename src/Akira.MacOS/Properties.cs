using System.Text;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads values from property lists and the registry. A missing value is <c>null</c>.</summary>
internal static class Properties
{
    /// <summary>Returns text, which the registry stores as a string or as bytes that end with zero.</summary>
    /// <param name="properties">The values.</param>
    /// <param name="key">The name of the value.</param>
    /// <returns>The text, or <c>null</c> if there is none.</returns>
    public static string? Text(this IReadOnlyDictionary<string, object?> properties, string key) => properties.GetValueOrDefault(key) switch
    {
        string text => text.Trim() is { Length: > 0 } trimmed ? trimmed : null,
        byte[] bytes => Text(bytes),
        _ => null,
    };

    /// <summary>Converts bytes that end with zero, or with the end of the array.</summary>
    /// <param name="bytes">The bytes.</param>
    /// <returns>The text, or <c>null</c> if it is empty.</returns>
    public static string? Text(byte[] bytes)
    {
        var end = Array.IndexOf(bytes, (byte)0);
        var text = Encoding.UTF8.GetString(bytes, 0, end < 0 ? bytes.Length : end).Trim();
        return text.Length > 0 ? text : null;
    }

    /// <summary>Returns a number.</summary>
    /// <param name="properties">The values.</param>
    /// <param name="key">The name of the value.</param>
    /// <returns>The number, or <c>null</c> if there is none or it is negative.</returns>
    public static ulong? Number(this IReadOnlyDictionary<string, object?> properties, string key) =>
        properties.GetValueOrDefault(key) is long number and >= 0 ? (ulong)number : null;

    /// <summary>Returns a value that is true or false.</summary>
    /// <param name="properties">The values.</param>
    /// <param name="key">The name of the value.</param>
    /// <returns>The value, or <c>null</c> if there is none.</returns>
    public static bool? Flag(this IReadOnlyDictionary<string, object?> properties, string key) =>
        properties.GetValueOrDefault(key) as bool?;

    /// <summary>Returns values that are grouped under one name.</summary>
    /// <param name="properties">The values.</param>
    /// <param name="key">The name of the group.</param>
    /// <returns>The values in the group, or none if there is no such group.</returns>
    public static IReadOnlyDictionary<string, object?> Group(this IReadOnlyDictionary<string, object?> properties, string key) =>
        properties.GetValueOrDefault(key) as IReadOnlyDictionary<string, object?> ?? new Dictionary<string, object?>();

    /// <summary>Returns the entry and the devices and drivers above it, nearest first.</summary>
    /// <param name="entry">The entry.</param>
    /// <returns>The entry and its parents.</returns>
    public static IEnumerable<RegistryEntry> WithParents(this RegistryEntry entry)
    {
        for (var current = entry; current is not null; current = current.Parent)
            yield return current;
    }
}

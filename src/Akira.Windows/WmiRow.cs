using System.Globalization;
using System.Management;

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// The properties of one WMI object, read by name as .NET values. A missing value is <c>null</c>.
/// So is one that cannot be converted, and it adds a warning that marks the result as partial.
/// </summary>
public sealed class WmiRow
{
    /// <summary>The values, by property.</summary>
    private readonly IReadOnlyDictionary<string, object?> _properties;

    /// <summary>The number of the row, for the warnings.</summary>
    private readonly int _index;

    /// <summary>Receives the values that could not be converted.</summary>
    private readonly List<string> _warnings;

    /// <summary>Initializes a row.</summary>
    /// <param name="properties">The values, by property name.</param>
    /// <param name="index">The position of the object in the result of the query, for warnings.</param>
    /// <param name="warnings">Receives the warnings.</param>
    internal WmiRow(IReadOnlyDictionary<string, object?> properties, int index, List<string> warnings)
    {
        _properties = properties;
        _index = index;
        _warnings = warnings;
    }

    /// <summary>Reads a text.</summary>
    /// <param name="name">The name of the property.</param>
    /// <returns>The value, or <c>null</c> if there is none.</returns>
    public string? GetString(string name) =>
        GetObject(name, value => Convert.ToString(value, CultureInfo.InvariantCulture));

    /// <summary>Reads a value that is true or false.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public bool? GetBoolean(string name) => GetValue(name, value => Convert.ToBoolean(value, CultureInfo.InvariantCulture));

    /// <summary>Reads an 8-bit number.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public byte? GetByte(string name) => GetValue(name, value => Convert.ToByte(value, CultureInfo.InvariantCulture));

    /// <summary>Reads a signed 16-bit number.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public short? GetInt16(string name) => GetValue(name, value => Convert.ToInt16(value, CultureInfo.InvariantCulture));

    /// <summary>Reads a 16-bit number.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public ushort? GetUInt16(string name) => GetValue(name, value => Convert.ToUInt16(value, CultureInfo.InvariantCulture));

    /// <summary>Reads a signed 32-bit number.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public int? GetInt32(string name) => GetValue(name, value => Convert.ToInt32(value, CultureInfo.InvariantCulture));

    /// <summary>Reads a 32-bit number.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public uint? GetUInt32(string name) => GetValue(name, value => Convert.ToUInt32(value, CultureInfo.InvariantCulture));

    /// <summary>Reads a signed 64-bit number.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public long? GetInt64(string name) => GetValue(name, value => Convert.ToInt64(value, CultureInfo.InvariantCulture));

    /// <summary>Reads a 64-bit number.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public ulong? GetUInt64(string name) => GetValue(name, value => Convert.ToUInt64(value, CultureInfo.InvariantCulture));

    /// <summary>Reads a number with a decimal point.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public float? GetSingle(string name) => GetValue(name, value => Convert.ToSingle(value, CultureInfo.InvariantCulture));

    /// <summary>Reads a size that WMI gives in kilobytes, and returns it in bytes.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public ulong? GetKilobytes(string name) => GetUInt64(name) * 1024;

    /// <summary>Reads a code. One that the enum does not have keeps its number.</summary>
    /// <typeparam name="T">The enum with the meaning of each code.</typeparam>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public T? GetEnum<T>(string name) where T : struct, Enum => GetValue(name, ToEnum<T>);

    /// <summary>Reads a date and time, and converts it to local time.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public DateTime? GetDateTime(string name) =>
        string.IsNullOrWhiteSpace(GetString(name))
            ? null
            : GetValue(name, value => ManagementDateTimeConverter.ToDateTime((string)value));

    /// <summary>
    /// Reads a calendar date, such as a release date. Unlike <see cref="GetDateTime"/>, it does not
    /// convert to local time, which could change the day.
    /// </summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public DateOnly? GetDateOnly(string name) =>
        string.IsNullOrWhiteSpace(GetString(name))
            ? null
            : GetValue(name, value => DateOnly.ParseExact(
                string.Concat(((string)value).Take(8)), "yyyyMMdd", CultureInfo.InvariantCulture));

    /// <summary>Reads a list of texts.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public string[]? GetStringArray(string name) => GetObject(name, value => (string[])value);

    /// <summary>Reads a list of 8-bit numbers.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public byte[]? GetByteArray(string name) => GetObject(name, value => (byte[])value);

    /// <summary>Reads a list of 16-bit numbers.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public ushort[]? GetUInt16Array(string name) => GetObject(name, value => (ushort[])value);

    /// <summary>Reads a list of 32-bit numbers.</summary>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public uint[]? GetUInt32Array(string name) => GetObject(name, value => (uint[])value);

    /// <summary>Reads a list of codes. Those that the enum does not have keep their number.</summary>
    /// <typeparam name="T">The enum with the meaning of each code.</typeparam>
    /// <inheritdoc cref="GetString" path="/param|/returns" />
    public T[]? GetEnumArray<T>(string name) where T : struct, Enum =>
        GetObject(name, value => ((Array)value).Cast<object>().Select(ToEnum<T>).ToArray());

    /// <summary>Converts a code.</summary>
    /// <typeparam name="T">The enum with the meaning of each code.</typeparam>
    /// <param name="value">The code.</param>
    /// <returns>The value of the enum, even if it has no name.</returns>
    private static T ToEnum<T>(object value) where T : struct, Enum =>
        (T)Enum.ToObject(typeof(T), Convert.ToInt32(value, CultureInfo.InvariantCulture));

    /// <summary>Reads a number or another structure.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="name">The name of the property.</param>
    /// <param name="convert">Converts the value.</param>
    /// <returns>The value, or <c>null</c> if there is none.</returns>
    private T? GetValue<T>(string name, Func<object, T> convert) where T : struct =>
        TryConvert(name, convert, out var value) ? value : null;

    /// <summary>Reads a text or a list.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="name">The name of the property.</param>
    /// <param name="convert">Converts the value.</param>
    /// <returns>The value, or <c>null</c> if there is none.</returns>
    private T? GetObject<T>(string name, Func<object, T?> convert) where T : class =>
        TryConvert(name, convert, out var value) ? value : null;

    /// <summary>Converts a value, and adds a warning if that fails.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="name">The name of the property.</param>
    /// <param name="convert">Converts the value.</param>
    /// <param name="result">The value.</param>
    /// <returns>Whether there is a value.</returns>
    private bool TryConvert<T>(string name, Func<object, T> convert, out T? result)
    {
        result = default;
        if (_properties.GetValueOrDefault(name) is not { } value)
            return false;

        try
        {
            result = convert(value);
            return true;
        }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException or ArgumentException)
        {
            _warnings.Add($"Row {_index}: skipped {name}: {ex.Message}");
            return false;
        }
    }
}

using System.Globalization;
using System.Management;

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// Converts raw WMI property values to strongly-typed CLR values.
/// </summary>
public static class WmiValueConverter
{
    /// <summary>Returns the value as a <see cref="string"/>, or <c>null</c>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static string? AsString(object? value) =>
        value is null ? null : Convert.ToString(value, CultureInfo.InvariantCulture);

    /// <summary>Returns the value as a nullable <see cref="bool"/>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static bool? AsBool(object? value) =>
        value is null ? null : Convert.ToBoolean(value, CultureInfo.InvariantCulture);

    /// <summary>Returns the value as a nullable <see cref="byte"/>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static byte? AsByte(object? value) =>
        value is null ? null : Convert.ToByte(value, CultureInfo.InvariantCulture);

    /// <summary>Returns the value as a nullable <see cref="short"/>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static short? AsInt16(object? value) =>
        value is null ? null : Convert.ToInt16(value, CultureInfo.InvariantCulture);

    /// <summary>Returns the value as a nullable <see cref="ushort"/>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static ushort? AsUInt16(object? value) =>
        value is null ? null : Convert.ToUInt16(value, CultureInfo.InvariantCulture);

    /// <summary>Returns the value as a nullable <see cref="int"/>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static int? AsInt32(object? value) =>
        value is null ? null : Convert.ToInt32(value, CultureInfo.InvariantCulture);

    /// <summary>Returns the value as a nullable <see cref="uint"/>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static uint? AsUInt32(object? value) =>
        value is null ? null : Convert.ToUInt32(value, CultureInfo.InvariantCulture);

    /// <summary>Returns the value as a nullable <see cref="long"/>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static long? AsInt64(object? value) =>
        value is null ? null : Convert.ToInt64(value, CultureInfo.InvariantCulture);

    /// <summary>Returns the value as a nullable <see cref="ulong"/>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static ulong? AsUInt64(object? value) =>
        value is null ? null : Convert.ToUInt64(value, CultureInfo.InvariantCulture);

    /// <summary>Returns the value as a nullable <see cref="float"/>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static float? AsFloat(object? value) =>
        value is null ? null : Convert.ToSingle(value, CultureInfo.InvariantCulture);

    /// <summary>Returns the value as a nullable <see cref="double"/>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static double? AsDouble(object? value) =>
        value is null ? null : Convert.ToDouble(value, CultureInfo.InvariantCulture);

    /// <summary>Returns the value as a nullable <see cref="DateTime"/> parsed from a WMI DMTF datetime string.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static DateTime? AsDateTime(object? value)
    {
        if (value is null) return null;
        var s = value.ToString();
        if (string.IsNullOrWhiteSpace(s)) return null;
        return ManagementDateTimeConverter.ToDateTime(s);
    }

    /// <summary>
    /// Returns the date part of a WMI DMTF datetime string, for values that are calendar dates.
    /// Unlike <see cref="AsDateTime"/>, it does not convert to local time, which could change the day.
    /// </summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static DateOnly? AsDateOnly(object? value)
    {
        var s = value?.ToString();
        if (string.IsNullOrWhiteSpace(s)) return null;
        return DateOnly.ParseExact(s.AsSpan(0, Math.Min(8, s.Length)), "yyyyMMdd", CultureInfo.InvariantCulture);
    }

    /// <summary>Returns the value as a <see cref="string"/> array, or <c>null</c>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static string[]? AsStringArray(object? value) =>
        value as string[];

    /// <summary>Returns the value as a <see cref="ushort"/> array, or <c>null</c>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static ushort[]? AsUInt16Array(object? value) =>
        value as ushort[];

    /// <summary>Returns the value as a <see cref="byte"/> array, or <c>null</c>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static byte[]? AsByteArray(object? value) =>
        value as byte[];

    /// <summary>Returns the value as a <see cref="uint"/> array, or <c>null</c>.</summary>
    /// <param name="value">The WMI value.</param>
    /// <returns>The converted value, or <c>null</c> if there is none.</returns>
    public static uint[]? AsUInt32Array(object? value) =>
        value as uint[];
}

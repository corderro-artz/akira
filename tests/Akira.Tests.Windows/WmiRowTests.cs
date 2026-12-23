using Vaporsoft.Akira.Windows;

namespace Vaporsoft.Akira.Tests.Windows;

public class WmiRowTests
{
    private readonly List<string> _warnings = [];

    /// <summary>One property of a row, how it is read, and the value that gives.</summary>
    public static TheoryData<object, Func<WmiRow, object?>, object> Values() => new()
    {
        { "hello", row => row.GetString("Value"), "hello" },
        { 42, row => row.GetString("Value"), "42" },
        { true, row => row.GetBoolean("Value"), true },
        { (byte)255, row => row.GetByte("Value"), (byte)255 },
        { (short)-100, row => row.GetInt16("Value"), (short)-100 },
        { ushort.MaxValue, row => row.GetUInt16("Value"), ushort.MaxValue },
        { -42, row => row.GetInt32("Value"), -42 },
        { 42U, row => row.GetUInt32("Value"), 42U },
        { -999L, row => row.GetInt64("Value"), -999L },
        { 999UL, row => row.GetUInt64("Value"), 999UL },
        { 3.14F, row => row.GetSingle("Value"), 3.14F },
        { "20260104000000.000000+000", row => row.GetDateOnly("Value"), new DateOnly(2026, 1, 4) },
        { 2U, row => row.GetKilobytes("Value"), 2048UL },
        { uint.MaxValue, row => row.GetKilobytes("Value"), 4_398_046_510_080UL },
        { (ushort)5, row => row.GetEnum<DayOfWeek>("Value"), DayOfWeek.Friday },
    };

    [Theory]
    [MemberData(nameof(Values))]
    public void Value_is_converted(object value, Func<WmiRow, object?> read, object expected)
    {
        Assert.Equal(expected, read(Row(value)));
        Assert.Empty(_warnings);
    }

    [Theory]
    [MemberData(nameof(Values))]
    public void Missing_value_is_null(object value, Func<WmiRow, object?> read, object expected)
    {
        _ = (value, expected);

        Assert.Null(read(Row(null)));
        Assert.Null(read(new WmiRow(new Dictionary<string, object?>(), 0, _warnings)));
        Assert.Empty(_warnings);
    }

    [Fact]
    public void Date_and_time_is_in_local_time() =>
        Assert.Equal(
            new DateTime(2026, 1, 15, 12, 0, 0, DateTimeKind.Utc),
            Row("20260115120000.000000+000").GetDateTime("Value")!.Value.ToUniversalTime());

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Empty_dates_are_null(string value)
    {
        Assert.Null(Row(value).GetDateTime("Value"));
        Assert.Null(Row(value).GetDateOnly("Value"));
        Assert.Empty(_warnings);
    }

    [Fact]
    public void Arrays_are_returned_as_they_are()
    {
        string[] text = ["a", "b"];
        ushort[] small = [1, 2];
        uint[] large = [10, 20];
        byte[] bytes = [0xFF, 0x00];

        Assert.Same(text, Row(text).GetStringArray("Value"));
        Assert.Same(small, Row(small).GetUInt16Array("Value"));
        Assert.Same(large, Row(large).GetUInt32Array("Value"));
        Assert.Same(bytes, Row(bytes).GetByteArray("Value"));
        Assert.Equal([DayOfWeek.Monday, DayOfWeek.Tuesday], Row(small).GetEnumArray<DayOfWeek>("Value")!);
        Assert.Null(Row(null).GetEnumArray<DayOfWeek>("Value"));
    }

    /// <summary>Drivers can report codes that are newer than the enum.</summary>
    [Fact]
    public void Unknown_code_keeps_its_number() =>
        Assert.Equal((DayOfWeek)99, Row((ushort)99).GetEnum<DayOfWeek>("Value"));

    public static TheoryData<object, Func<WmiRow, object?>> Unreadable() => new()
    {
        { "garbage", row => row.GetDateTime("Value") },
        { "garbage", row => row.GetDateOnly("Value") },
        { "2026", row => row.GetDateOnly("Value") },
        { "garbage", row => row.GetUInt32("Value") },
        { -1, row => row.GetUInt32("Value") },
        { 42, row => row.GetStringArray("Value") },
    };

    [Theory]
    [MemberData(nameof(Unreadable))]
    public void Unreadable_value_is_null_and_reported(object value, Func<WmiRow, object?> read)
    {
        Assert.Null(read(Row(value)));
        Assert.StartsWith("Row 3: skipped Value: ", Assert.Single(_warnings));
    }

    private WmiRow Row(object? value) => new(new Dictionary<string, object?> { ["Value"] = value }, 3, _warnings);
}

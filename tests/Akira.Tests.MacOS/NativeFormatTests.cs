using System.Buffers.Binary;
using System.Text;
using Vaporsoft.Akira.MacOS;

namespace Vaporsoft.Akira.Tests.MacOS;

/// <summary>Conversion of the data that macOS returns as bytes. The live test covers the calls themselves.</summary>
public class NativeFormatTests
{
    [Theory]
    [InlineData("flt ", new byte[] { 0x00, 0x00, 0x36, 0x42 }, 45.5)]
    [InlineData("sp78", new byte[] { 0x2D, 0x80 }, 45.5)]
    [InlineData("sp78", new byte[] { 0xFF, 0x00 }, -1.0)]
    [InlineData("fpe2", new byte[] { 0x1C, 0x20 }, 1800.0)]
    [InlineData("ui8 ", new byte[] { 2 }, 2.0)]
    [InlineData("ui16", new byte[] { 1, 0 }, 256.0)]
    [InlineData("ch8*", new byte[] { 65 }, null)]
    public void Sensor_values_are_converted(string type, byte[] bytes, double? expected) =>
        Assert.Equal(expected, Sensors.Convert(type, bytes));

    [Fact]
    public void Processes_are_read_from_the_kernel_table()
    {
        var table = new byte[Processes.EntrySize * 2];
        var entry = table.AsSpan(Processes.EntrySize);
        BinaryPrimitives.WriteInt64LittleEndian(entry, 1_797_963_604);
        BinaryPrimitives.WriteInt32LittleEndian(entry[8..], 500_000);
        BinaryPrimitives.WriteInt32LittleEndian(entry[40..], 83);
        "logd"u8.CopyTo(entry[243..]);
        BinaryPrimitives.WriteInt32LittleEndian(entry[420..], 501);
        BinaryPrimitives.WriteInt32LittleEndian(entry[560..], 1);

        var process = Processes.ParseTable(table)[1];

        Assert.Equal((83, 1, "logd", 501u), (process.Id, process.ParentId, process.Name, process.UserId));
        Assert.Equal(DateTimeOffset.FromUnixTimeMilliseconds(1_797_963_604_500), process.Started);
    }

    [Theory]
    [InlineData(0x0610, "APP")]
    [InlineData(0x1006, null)]
    public void Manufacturer_code_must_be_three_letters(int code, string? expected) =>
        Assert.Equal(expected, Vaporsoft.Akira.Shared.Edid.Manufacturer(code));

    [Fact]
    public void Arguments_stop_before_the_environment()
    {
        byte[] data = [2, 0, 0, 0, .. Encoding.UTF8.GetBytes("/bin/zsh\0\0\0\0-zsh\0-l\0TOKEN=secret\0")];

        Assert.Equal(["-zsh", "-l"], Processes.ParseArguments(data)!);
    }
}

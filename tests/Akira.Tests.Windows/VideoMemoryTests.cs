using Vaporsoft.Akira.Windows;

namespace Vaporsoft.Akira.Tests.Windows;

/// <summary>WMI cannot report 4 GB or more, but the driver can.</summary>
public class VideoMemoryTests
{
    private const uint LargestOfWmi = 0xFFF00000;
    private const string Device = @"PCI\VEN_10DE&DEV_2C05\4&1";

    [Theory]
    [InlineData(LargestOfWmi, 17_094_934_528UL, 17_094_934_528UL)]
    [InlineData(LargestOfWmi, null, null)]
    [InlineData(uint.MaxValue, null, null)]
    [InlineData(1_073_741_824U, null, 1_073_741_824UL)]
    [InlineData(null, null, null)]
    public async Task Memory_is_that_of_the_driver_and_never_the_limit_of_wmi(uint? wmi, ulong? driver, ulong? expected)
    {
        var executor = FakeWmiQueryExecutor.WithSingleRow(new() { ["PNPDeviceID"] = Device, ["AdapterRAM"] = wmi });
        var provider = new VideoControllerSnapshotProvider(executor, device => device == Device ? driver : null);

        var card = Assert.Single((await provider.GetSnapshotAsync()).Data!);

        Assert.Equal(expected, card.AdapterRAM);
    }

    [Fact]
    public void Unknown_device_has_no_driver_memory() =>
        Assert.Null(VideoMemory.Read(@"ROOT\Akira\NoSuchDevice"));

    /// <summary>Checks something only if the machine has a card with 4 GB or more.</summary>
    [Fact]
    public async Task Real_cards_never_report_the_limit_of_wmi()
    {
        var result = await new VideoControllerSnapshotProvider(new WmiQueryExecutor()).GetSnapshotAsync();

        Assert.True(result.Success, result.Error);
        Assert.All(result.Data!, card => Assert.NotEqual(LargestOfWmi, card.AdapterRAM));
    }
}

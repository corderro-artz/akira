using Vaporsoft.Akira.Windows;

namespace Vaporsoft.Akira.Tests.Windows;

public class ProcessorLoadTests
{
    [Theory]
    [InlineData(1_000, 0)]
    [InlineData(750, 25)]
    [InlineData(0, 100)]
    [InlineData(1_001, 0)] // The times are not updated at exactly the same moment.
    public void Load_is_the_share_of_the_time_that_was_not_idle(long idle, int expected) =>
        Assert.Equal((ushort)expected, ProcessorLoad.Between((500, 2_000), (500 + idle, 3_000)));

    [Fact]
    public void Load_is_null_if_no_time_has_passed() =>
        Assert.Null(ProcessorLoad.Between((500, 2_000), (500, 2_000)));

    [Fact]
    public void Load_of_this_machine_is_a_percentage() =>
        Assert.InRange((int)ProcessorLoad.Measure()!, 0, 100);
}

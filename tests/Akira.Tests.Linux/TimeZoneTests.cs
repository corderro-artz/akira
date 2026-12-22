using Vaporsoft.Akira.Linux;
using Vaporsoft.Akira.Shared;

namespace Vaporsoft.Akira.Tests.Linux;

/// <summary>The time zone can change while an application runs. The code is shared with macOS.</summary>
public class TimeZoneTests
{
    [Theory]
    [InlineData("/usr/share/zoneinfo/Asia/Tokyo")]
    [InlineData("../usr/share/zoneinfo/Asia/Tokyo")]
    [InlineData("/private/var/db/timezone/tz/2025b.1.0/zoneinfo/Asia/Tokyo")]
    public void Zone_is_the_one_linked_now(string link) =>
        Assert.Equal(TimeSpan.FromHours(9), TimeZones.Current(link, variable: null).BaseUtcOffset);

    [Theory]
    [InlineData(null, null)]
    [InlineData("/etc/localtime", null)]
    [InlineData("/usr/share/zoneinfo/Akira/Nowhere", null)]
    [InlineData("/usr/share/zoneinfo/", null)]
    [InlineData("/usr/share/zoneinfo/Asia/Tokyo", "UTC")]
    [InlineData("/usr/share/zoneinfo/Asia/Tokyo", "")]
    public void Zone_is_that_of_the_application_without_a_known_link_or_with_its_own_setting(string? link, string? variable) =>
        Assert.Same(TimeZoneInfo.Local, TimeZones.Current(link, variable));

    [Fact]
    public async Task Snapshots_follow_a_change()
    {
        if (Environment.GetEnvironmentVariable("TZ") is not null)
            return;

        var system = new FakeLinuxSystem();
        foreach (var (zone, minutes) in new[] { ("Asia/Tokyo", 540), ("Asia/Kolkata", 330) })
        {
            system.Link("/etc/localtime", $"/usr/share/zoneinfo/{zone}");

            Assert.Equal(minutes, (await new TimeZoneSnapshotProvider(system).GetSnapshotAsync()).Data!.Bias);
            Assert.Equal((short)minutes, (await new OperatingSystemSnapshotProvider(system).GetSnapshotAsync()).Data!.CurrentTimeZone);
            Assert.Equal((short)minutes, (await new ComputerSystemSnapshotProvider(system).GetSnapshotAsync()).Data!.CurrentTimeZone);
        }
    }
}

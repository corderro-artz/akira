using Vaporsoft.Akira.Linux;

namespace Vaporsoft.Akira.Tests.Linux;

public class ProcessorLoadTests
{
    private static FakeLinuxSystem Machine() => new()
    {
        { "/proc/cpuinfo", "processor: 0\nphysical id: 0\n\nprocessor: 1\nphysical id: 1" },
    };

    [Fact]
    public async Task Each_read_samples_the_aggregate_once_for_all_packages()
    {
        var system = Machine();
        var samples = new Queue<string>(
        [
            "cpu  10 20 30 40 50 60 70 80 90 100\ncpu0 1 2 3 4",
            "cpu  11 21 31 42 52 61 71 81 91 101\ncpu0 1 2 3 5",
            "cpu 10 10 10 10",
            "cpu 10 10 10 11",
        ]);
        system.ReadStat = samples.Dequeue;
        var provider = new ProcessorSnapshotProvider(system);

        foreach (ushort expected in new ushort[] { 60, 0 })
        {
            var result = await provider.GetSnapshotAsync();
            Assert.True(result.Success);
            Assert.Equal(2, result.Data!.Length);
            Assert.All(result.Data, cpu => Assert.Equal(expected, cpu.LoadPercentage));
        }
        Assert.Empty(samples);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("cpu0 1 2 3 4")]
    [InlineData("cpu 1 2 3")]
    [InlineData("cpu 1 bad 3 4")]
    [InlineData("cpu 1 2 3 4 5 bad")]
    public async Task Missing_or_bad_aggregate_leaves_load_unknown(string? text)
    {
        var system = Machine();
        system.ReadStat = () => text;
        var result = await new ProcessorSnapshotProvider(system).GetSnapshotAsync();

        Assert.True(result.Success);
        Assert.All(result.Data!, cpu => Assert.Null(cpu.LoadPercentage));
    }

    [Fact]
    public void Ignores_negative_wait_but_rejects_reset_or_stalled_counters()
    {
        Assert.Equal((ushort)50, ProcessorSnapshotProvider.Between((2, 1, 3), (3, 2, 2)));
        Assert.Null(ProcessorSnapshotProvider.Between((2, 1, 3), (1, 2, 3)));
        Assert.Null(ProcessorSnapshotProvider.Between((2, 1, 3), (2, 1, 3)));
    }

    [Fact]
    public async Task Denial_keeps_the_packages_and_reports_the_path()
    {
        var result = await new ProcessorSnapshotProvider(Machine().Deny("/proc/stat")).GetSnapshotAsync();

        Assert.True(result.IsPartial);
        Assert.Contains("/proc/stat", Assert.Single(result.Warnings!));
        Assert.All(result.Data!, cpu => Assert.Null(cpu.LoadPercentage));
    }

    [Fact]
    public async Task Cancellation_after_the_first_read_stops_sampling()
    {
        using var cancellation = new CancellationTokenSource();
        var system = Machine();
        var reads = 0;
        system.ReadStat = () =>
        {
            reads++;
            cancellation.Cancel();
            return "cpu 1 2 3 4";
        };

        var provider = new ProcessorSnapshotProvider(system);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => provider.GetSnapshotAsync(cancellation.Token));
        Assert.Equal(1, reads);
    }

    [Fact]
    public async Task Real_processor_load_is_a_percentage()
    {
        if (!OperatingSystem.IsLinux())
            return;

        var result = await new ProcessorSnapshotProvider().GetSnapshotAsync();

        Assert.True(result.Success, result.Error);
        Assert.NotEmpty(result.Data!);
        Assert.All(result.Data!, cpu => Assert.InRange(Assert.IsType<ushort>(cpu.LoadPercentage), (ushort)0, (ushort)100));
    }
}

using Vaporsoft.Akira.MacOS;

namespace Vaporsoft.Akira.Tests.MacOS;

public class ProcessorLoadTests
{
    private static FakeMacOSSystem Machine() => new()
    {
        Kernel = { ["machdep.cpu.brand_string"] = "Apple", ["hw.packages"] = 2 },
    };

    [Fact]
    public async Task Multiple_packages_do_not_get_invented_equal_share_totals()
    {
        var system = Machine();
        system.Kernel["hw.physicalcpu"] = 11;
        system.Kernel["hw.logicalcpu"] = 21;
        var result = await new ProcessorSnapshotProvider(system).GetSnapshotAsync();
        Assert.True(result.Success);
        Assert.True(result.IsPartial);
        Assert.Equal(2, result.Data!.Length);
        Assert.All(result.Data, cpu =>
        {
            Assert.Null(cpu.NumberOfCores);
            Assert.Null(cpu.NumberOfLogicalProcessors);
            Assert.Null(cpu.L2CacheSize);
        });
    }

    [Fact]
    public async Task Each_read_samples_the_host_once_for_all_packages()
    {
        var system = Machine();
        var samples = new Queue<(uint, uint, uint, uint)>([(1, 2, 3, 4), (2, 4, 7, 7), (5, 6, 7, 8), (6, 6, 7, 8)]);
        system.ProcessorTicks = () => samples.Dequeue();
        var provider = new ProcessorSnapshotProvider(system);

        foreach (ushort expected in new ushort[] { 60, 100 })
        {
            var result = await provider.GetSnapshotAsync();
            Assert.True(result.Success);
            Assert.Equal(2, result.Data!.Length);
            Assert.All(result.Data, cpu => Assert.Equal(expected, cpu.LoadPercentage));
        }
        Assert.Empty(samples);
    }

    [Fact]
    public void Handles_individual_counter_wrap_and_stalled_counters()
    {
        Assert.Equal((ushort)50, ProcessorSnapshotProvider.Between((uint.MaxValue, 0, 0, 0), (0, 0, 1, 0)));
        Assert.Null(ProcessorSnapshotProvider.Between((1, 2, 3, 4), (1, 2, 3, 4)));
    }

    [Fact]
    public async Task Failed_second_sample_keeps_the_packages_and_warns()
    {
        var system = Machine();
        var reads = 0;
        system.ProcessorTicks = () => ++reads == 1 ? (1u, 2u, 3u, 4u) : throw new IOException("failed");
        var result = await new ProcessorSnapshotProvider(system).GetSnapshotAsync();

        Assert.True(result.IsPartial);
        Assert.Contains("host_statistics", Assert.Single(result.Warnings!));
        Assert.All(result.Data!, cpu => Assert.Null(cpu.LoadPercentage));
    }

    [Fact]
    public async Task Missing_ticks_leave_load_unknown()
    {
        var result = await new ProcessorSnapshotProvider(Machine()).GetSnapshotAsync();

        Assert.True(result.Success);
        Assert.All(result.Data!, cpu => Assert.Null(cpu.LoadPercentage));
    }

    [Fact]
    public async Task Cancellation_after_the_first_read_stops_sampling()
    {
        using var cancellation = new CancellationTokenSource();
        var system = Machine();
        var reads = 0;
        system.ProcessorTicks = () =>
        {
            reads++;
            cancellation.Cancel();
            return (1, 2, 3, 4);
        };

        var provider = new ProcessorSnapshotProvider(system);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => provider.GetSnapshotAsync(cancellation.Token));
        Assert.Equal(1, reads);
    }

    [Fact]
    public async Task Real_processor_load_is_a_percentage()
    {
        if (!OperatingSystem.IsMacOS())
            return;

        var provider = new ProcessorSnapshotProvider();
        var result = await provider.GetSnapshotAsync();
        // XNU can serve cached counters when another test queried the host in the same second.
        if (result.Data is [{ LoadPercentage: null }, ..])
        {
            await Task.Delay(TimeSpan.FromMilliseconds(1100));
            result = await provider.GetSnapshotAsync();
        }

        Assert.True(result.Success, result.Error);
        Assert.NotEmpty(result.Data!);
        Assert.All(result.Data!, cpu => Assert.InRange(Assert.IsType<ushort>(cpu.LoadPercentage), (ushort)0, (ushort)100));
    }
}

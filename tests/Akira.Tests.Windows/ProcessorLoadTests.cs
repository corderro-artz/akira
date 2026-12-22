using System.Management;
using Vaporsoft.Akira.Windows;

namespace Vaporsoft.Akira.Tests.Windows;

/// <summary>
/// The load comes from the counters read before and after the processors, not from the
/// LoadPercentage of WMI, which is often far too high.
/// </summary>
public class ProcessorLoadTests
{
    private const ulong Second = 10_000_000;

    [Theory]
    [InlineData(Second, 0)]
    [InlineData(Second * 3 / 4, 25)]
    [InlineData(0, 100)]
    [InlineData(Second + 5_000, 0)] // The counters are not read at exactly the same time.
    public async Task Load_is_the_share_of_the_time_that_was_not_idle(ulong idle, int expected)
    {
        var processors = await Read(Counters(500, 1_000), Counters(500 + idle, 1_000 + Second));

        Assert.Equal((ushort)expected, Assert.Single(processors).LoadPercentage);
    }

    [Fact]
    public async Task Load_is_null_without_time_between_the_counters()
    {
        var processors = await Read(Counters(500, 1_000), Counters(500, 1_000));

        Assert.Null(Assert.Single(processors).LoadPercentage);
    }

    [Fact]
    public async Task Load_is_null_without_counters()
    {
        var processors = await Read(null, null);

        var processor = Assert.Single(processors);
        Assert.Equal("cpu", processor.Name);
        Assert.Null(processor.LoadPercentage);
    }

    private static async Task<ProcessorSnapshot[]> Read(params Dictionary<string, object?>?[] counters)
    {
        var result = await new ProcessorSnapshotProvider(new Executor(new(counters))).GetSnapshotAsync();

        Assert.True(result.Success, result.Error);
        return result.Data!;
    }

    private static Dictionary<string, object?> Counters(ulong idle, ulong time) => new()
    {
        ["PercentProcessorTime"] = idle,
        ["Timestamp_Sys100NS"] = time,
    };

    private sealed class Executor(Queue<Dictionary<string, object?>?> counters) : IWmiQueryExecutor
    {
        public IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(string wmiNamespace, string wqlQuery, CancellationToken cancellationToken = default) =>
            wqlQuery == "SELECT * FROM Win32_Processor"
                ? [new Dictionary<string, object?> { ["Name"] = "cpu", ["LoadPercentage"] = (ushort)84 }]
                : [counters.Dequeue() ?? throw new ManagementException("Invalid class")];
    }
}

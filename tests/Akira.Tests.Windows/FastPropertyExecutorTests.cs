using Vaporsoft.Akira.Windows;

namespace Vaporsoft.Akira.Tests.Windows;

/// <summary>WMI should not compute the property at all, because that is what takes the time.</summary>
public class FastPropertyExecutorTests
{
    private static readonly Dictionary<string, object?> Definition = new()
    {
        ["Name"] = null,
        ["Slow"] = null,
        ["Size"] = null,
    };

    [Fact]
    public void Property_is_left_out_of_the_query_and_read_from_the_fast_source()
    {
        var wmi = new Executor(Definition, new() { ["Name"] = "a" }, new() { ["Name"] = "b" });

        var rows = new FastPropertyExecutor(wmi, "Slow", () => 7).Query("ns", "SELECT * FROM Test");

        Assert.Equal("SELECT Name, Size FROM Test", wmi.Queries[^1]);
        Assert.Equal([("a", 7), ("b", 7)], rows.Select(row => ((string)row["Name"]!, (int)row["Slow"]!)));
    }

    [Fact]
    public void Definition_of_the_class_is_read_once()
    {
        var wmi = new Executor(Definition, new Dictionary<string, object?>());
        var executor = new FastPropertyExecutor(wmi, "Slow", () => 7);

        executor.Query("ns", "SELECT * FROM Test");
        executor.Query("ns", "SELECT * FROM Test");

        Assert.Equal(3, wmi.Queries.Count);
    }

    /// <summary>The query then gives the error of WMI, which marks the snapshot as unsupported.</summary>
    [Fact]
    public void Missing_class_is_queried_as_it_is()
    {
        var wmi = new Executor(definition: null);

        Assert.Empty(new FastPropertyExecutor(wmi, "Slow", () => throw new InvalidOperationException("not needed"))
            .Query("ns", "SELECT * FROM Test"));

        Assert.Equal("SELECT * FROM Test", wmi.Queries[^1]);
    }

    /// <summary>WMI has every other property of the class, and the sources give what WMI would.</summary>
    [Fact]
    public async Task Real_snapshots_are_complete()
    {
        var system = (await new OperatingSystemSnapshotProvider().GetSnapshotAsync()).Data!;
        var processor = (await new ProcessorSnapshotProvider().GetSnapshotAsync()).Data![0];

        Assert.NotNull(system.Caption);
        Assert.InRange((int)system.NumberOfProcesses!, 10, 100_000);
        Assert.NotNull(processor.Name);
        Assert.InRange((int)processor.LoadPercentage!, 0, 100);
    }

    private sealed class Executor(Dictionary<string, object?>? definition, params Dictionary<string, object?>[] rows)
        : IWmiQueryExecutor
    {
        public List<string> Queries { get; } = [];

        public IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(
            string wmiNamespace, string wqlQuery, CancellationToken cancellationToken = default)
        {
            Queries.Add(wqlQuery);
            return !wqlQuery.Contains("meta_class", StringComparison.Ordinal) ? rows
                : definition is null ? [] : [definition];
        }
    }
}

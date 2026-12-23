using System.Collections.Concurrent;
using Vaporsoft.Akira;
using Vaporsoft.Akira.Windows;

namespace Vaporsoft.Akira.Tests.Windows;

public class MachineSnapshotCollectorTests
{
    // A fake executor that returns an empty result set for every query.
    // Providers that are collections succeed with an empty array;
    // singleton providers fail with "No instances returned".
    private static FakeWmiQueryExecutor EmptyExecutor() => FakeWmiQueryExecutor.Empty();

    // A fake executor that throws on every query — simulates total WMI failure.
    private static FakeWmiQueryExecutor ThrowingExecutor() =>
        new(new InvalidOperationException("WMI unavailable"));

    [Fact]
    public async Task Collector_needs_no_arguments()
    {
        var snapshot = await new MachineSnapshotCollector().CollectAsync();

        Assert.NotNull(snapshot.OperatingSystem?.Data?.Caption);
    }

    [Fact]
    public async Task CollectAsync_metadata_fields_are_always_populated()
    {
        var before = DateTimeOffset.UtcNow;
        var snapshot = await new MachineSnapshotCollector(executor: EmptyExecutor()).CollectAsync();
        var after = DateTimeOffset.UtcNow;

        Assert.NotNull(snapshot.MachineName);
        Assert.NotNull(snapshot.DnsHostName);
        Assert.NotNull(snapshot.OSDescription);
        Assert.NotNull(snapshot.OSVersion);
        Assert.NotNull(snapshot.RuntimeDescription);
        Assert.InRange(snapshot.CollectedAtUtc, before, after);
    }

    [Fact]
    public async Task CollectAsync_all_26_provider_results_are_non_null()
    {
        // Even when providers return empty rows they still produce a SnapshotResult<T>.
        // Every property on MachineSnapshot should be populated (not null).
        var snapshot = await new MachineSnapshotCollector(executor: EmptyExecutor()).CollectAsync();

        Assert.NotNull(snapshot.BaseBoard);
        Assert.NotNull(snapshot.Batteries);
        Assert.NotNull(snapshot.Bios);
        Assert.NotNull(snapshot.ComputerSystem);
        Assert.NotNull(snapshot.ComputerSystemProduct);
        Assert.NotNull(snapshot.DesktopMonitors);
        Assert.NotNull(snapshot.DiskDrives);
        Assert.NotNull(snapshot.DiskPartitions);
        Assert.NotNull(snapshot.EnvironmentVariables);
        Assert.NotNull(snapshot.Fans);
        Assert.NotNull(snapshot.LogicalDisks);
        Assert.NotNull(snapshot.NetworkAdapters);
        Assert.NotNull(snapshot.NetworkAdapterConfigurations);
        Assert.NotNull(snapshot.OperatingSystem);
        Assert.NotNull(snapshot.PhysicalMemory);
        Assert.NotNull(snapshot.Printers);
        Assert.NotNull(snapshot.Processors);
        Assert.NotNull(snapshot.Processes);
        Assert.NotNull(snapshot.Services);
        Assert.NotNull(snapshot.SoundDevices);
        Assert.NotNull(snapshot.StartupCommands);
        Assert.NotNull(snapshot.ThermalZones);
        Assert.NotNull(snapshot.TimeZone);
        Assert.NotNull(snapshot.UserAccounts);
        Assert.NotNull(snapshot.VideoControllers);
        Assert.NotNull(snapshot.Volumes);
    }

    [Fact]
    public async Task CollectAsync_wmi_failure_does_not_throw_and_marks_results_failed()
    {
        // CollectAsync must complete without throwing even when every WMI call fails.
        var snapshot = await new MachineSnapshotCollector(executor: ThrowingExecutor()).CollectAsync();

        // All results should be present but marked as failures.
        Assert.NotNull(snapshot.Bios);
        Assert.False(snapshot.Bios!.Success);
        Assert.NotNull(snapshot.Bios.Error);

        Assert.NotNull(snapshot.Processors);
        Assert.False(snapshot.Processors!.Success);

        Assert.NotNull(snapshot.DiskDrives);
        Assert.False(snapshot.DiskDrives!.Success);
    }

    [Fact]
    public async Task CollectAsync_partial_failure_does_not_affect_other_providers()
    {
        // A fake executor that succeeds for most queries but throws only for Win32_BIOS.
        var executor = new SelectiveThrowingExecutor(failQuery: "SELECT * FROM Win32_BIOS");
        var snapshot = await new MachineSnapshotCollector(executor: executor).CollectAsync();

        // BIOS should have failed.
        Assert.NotNull(snapshot.Bios);
        Assert.False(snapshot.Bios!.Success);

        // Other providers should have succeeded (empty arrays or empty singletons).
        Assert.NotNull(snapshot.Processors);
        Assert.True(snapshot.Processors!.Success);

        Assert.NotNull(snapshot.DiskDrives);
        Assert.True(snapshot.DiskDrives!.Success);
    }

    [Fact]
    public async Task CollectAsync_respects_cancellation()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new MachineSnapshotCollector(executor: EmptyExecutor()).CollectAsync(cts.Token));
    }

    [Fact]
    public async Task CollectAsync_domain_is_the_machines_domain()
    {
        var executor = FakeWmiQueryExecutor.WithSingleRow(
            new Dictionary<string, object?> { ["Domain"] = "corp.example.test" });
        IMachineSnapshotCollector collector = new MachineSnapshotCollector(executor: executor);

        var snapshot = await collector.CollectAsync();

        Assert.Equal("corp.example.test", snapshot.Domain);
    }

    [Fact]
    public async Task CollectAsync_domain_is_null_when_computer_system_is_unavailable()
    {
        var snapshot = await new MachineSnapshotCollector(executor: ThrowingExecutor()).CollectAsync();

        Assert.Null(snapshot.Domain);
    }

    [Fact]
    public async Task PollAsync_queries_only_the_selected_types()
    {
        var executor = new RecordingExecutor();
        var collector = new MachineSnapshotCollector(new() { Types = SnapshotTypes.Network }, executor);

        await foreach (var snapshot in collector.PollAsync(TimeSpan.FromHours(1)))
        {
            Assert.True(snapshot.NetworkAdapters!.Success);
            Assert.Null(snapshot.Processes);
            break;
        }

        Assert.Equal(
            ["SELECT * FROM Win32_NetworkAdapter", "SELECT * FROM Win32_NetworkAdapterConfiguration"],
            executor.Queries.Order());
    }

    [Fact]
    public async Task CollectAsync_queries_every_class_once()
    {
        var executor = new RecordingExecutor();

        await new MachineSnapshotCollector(executor: executor).CollectAsync();

        // The definitions of classes with a slow property are read too.
        var classes = executor.Queries.Where(query => !query.Contains("meta_class", StringComparison.Ordinal)).ToArray();
        Assert.Equal(26, classes.Length);
        Assert.Distinct(classes);
        Assert.Equal(28, executor.Queries.Count);
    }

    // ---------------------------------------------------------------------------
    // Helper: fake executor that records every query.
    // ---------------------------------------------------------------------------
    private sealed class RecordingExecutor : IWmiQueryExecutor
    {
        public ConcurrentQueue<string> Queries { get; } = [];

        public IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(string wmiNamespace, string wqlQuery, CancellationToken cancellationToken = default)
        {
            Queries.Enqueue(wqlQuery);
            return [];
        }
    }

    // ---------------------------------------------------------------------------
    // Helper: fake executor that throws only for a specific WQL query string.
    // ---------------------------------------------------------------------------
    private sealed class SelectiveThrowingExecutor : IWmiQueryExecutor
    {
        private readonly string _failQuery;

        public SelectiveThrowingExecutor(string failQuery) => _failQuery = failQuery;

        public IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(
            string wmiNamespace, string wqlQuery, CancellationToken cancellationToken = default)
        {
            if (wqlQuery == _failQuery)
                throw new InvalidOperationException($"Simulated failure for: {wqlQuery}");

            return Array.Empty<IReadOnlyDictionary<string, object?>>();
        }
    }
}

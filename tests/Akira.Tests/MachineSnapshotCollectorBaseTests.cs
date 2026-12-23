namespace Vaporsoft.Akira.Tests;

public class MachineSnapshotCollectorBaseTests
{
    private sealed class Provider<T>(T data) : ISnapshotProvider<T>
    {
        public Task<SnapshotResult<T>> GetSnapshotAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(SnapshotResult<T>.Ok(data, "test", 0));
    }

    private sealed class Collector(MachineSnapshotOptions? options = null) : MachineSnapshotCollectorBase(options)
    {
        protected override MachineSnapshotProviders CreateProviders(MachineSnapshotOptions options) => new()
        {
            Bios = new Provider<BiosSnapshot>(new() { Name = "bios" }),
            ComputerSystem = new Provider<ComputerSystemSnapshot>(new() { Domain = "example.test" }),
            Processes = new Provider<ProcessSnapshot[]>(
                [new() { Name = options.IncludeProcessCommandLines ? "with command line" : "limited" }]),
        };

        protected override SnapshotTypes ProtectedTypes => SnapshotTypes.Processes;
    }

    [Fact]
    public async Task Results_and_metadata_are_collected()
    {
        var snapshot = await new Collector().CollectAsync();

        Assert.Equal("bios", snapshot.Bios!.Data!.Name);
        Assert.Equal("limited", snapshot.Processes!.Data![0].Name);
        Assert.Equal("example.test", snapshot.Domain);
        Assert.Equal(Environment.MachineName, snapshot.MachineName);
        Assert.NotNull(snapshot.AkiraVersion);
        Assert.Null(snapshot.Volumes);
    }

    [Fact]
    public async Task Providers_are_created_once_and_used_for_every_snapshot()
    {
        var collector = new FakeCollector(new() { Types = SnapshotTypes.Fans });

        await collector.CollectAsync();
        await collector.CollectAsync();

        Assert.Equal(1, collector.Creations);
        Assert.Equal(["Fans", "Fans"], collector.Reads);
    }

    [Fact]
    public async Task Domain_is_not_read_unless_the_computer_system_is_selected()
    {
        var snapshot = await new Collector(new() { Types = SnapshotTypes.Bios }).CollectAsync();

        Assert.NotNull(snapshot.Bios);
        Assert.Null(snapshot.Domain);
    }

    [Fact]
    public async Task Elevated_results_replace_the_limited_ones()
    {
        var elevated = new MachineSnapshot
        {
            MachineName = "ignored",
            Processes = SnapshotResult<ProcessSnapshot[]>.Ok([new() { Name = "full" }], "test", 0),
        };

        var snapshot = await new Collector().CollectAsync(elevated, CancellationToken.None);

        Assert.Equal("full", snapshot.Processes!.Data![0].Name);
        Assert.Equal("bios", snapshot.Bios!.Data!.Name);
        Assert.Equal(Environment.MachineName, snapshot.MachineName);
    }

    [Fact]
    public async Task Failed_elevated_result_does_not_replace_the_limited_one()
    {
        var elevated = new MachineSnapshot
        {
            Processes = SnapshotResult<ProcessSnapshot[]>.Fail("test", "failed", 0),
        };

        var snapshot = await new Collector().CollectAsync(elevated, CancellationToken.None);

        Assert.Equal("limited", snapshot.Processes!.Data![0].Name);
    }

    /// <summary>A file on an unreachable server, for example, can block a read forever.</summary>
    [Fact]
    public async Task Cancelling_does_not_wait_for_a_blocked_read()
    {
        using var finish = new ManualResetEventSlim();
        using var reading = new ManualResetEventSlim();
        using var stop = new CancellationTokenSource();
        var collector = new FakeCollector(new() { Types = SnapshotTypes.Processes }, () =>
        {
            reading.Set();
            finish.Wait(TimeSpan.FromSeconds(30));
        });
        var snapshot = collector.CollectAsync(stop.Token);
        Assert.True(reading.Wait(TimeSpan.FromSeconds(10)));

        await stop.CancelAsync();

        try
        {
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => snapshot.WaitAsync(TimeSpan.FromSeconds(5)));
        }
        finally
        {
            finish.Set();
        }
    }

    [Theory]
    [InlineData(false, "limited")]
    [InlineData(true, "with command line")]
    public async Task Helper_sends_only_the_protected_snapshots(bool commandLines, string expected)
    {
        var pipe = ElevatedHelper.NewPipeName();
        var receive = ElevatedHelper.ReceiveAsync(
            new("dotnet", ["--version"]) { RedirectStandardOutput = true }, pipe, CancellationToken.None);
        var options = new MachineSnapshotOptions { IncludeProcessCommandLines = commandLines };

        // The helper gets the options from its arguments, not from its own collector.
        var ran = await new Collector().TryRunHelperAsync(
            ["tool.dll", .. ElevatedHelper.Arguments(pipe, options)], CancellationToken.None);

        var snapshot = await receive;
        Assert.True(ran);
        Assert.Equal(expected, snapshot!.Processes!.Data![0].Name);
        Assert.Null(snapshot.Bios);
    }

    [Fact]
    public async Task Normal_start_does_not_run_the_helper() =>
        Assert.False(await new Collector().TryRunHelperAsync(["tool.dll", "--verbose"], CancellationToken.None));

    [Fact]
    public async Task Elevation_without_the_helper_call_is_reported_as_a_mistake()
    {
        if (Environment.IsPrivilegedProcess)
            return; // Nothing to ask for.

        var collector = new FakeCollector(new MachineSnapshotOptions { RequestElevation = true });

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => collector.CollectAsync());

        Assert.Contains(nameof(IMachineSnapshotCollector.TryRunHelperAsync), error.Message);
        Assert.Equal(0, collector.Prompts);
    }

    [Fact]
    public async Task Cancelled_token_cancels_the_collection() =>
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new Collector().CollectAsync(new CancellationToken(canceled: true)));
}

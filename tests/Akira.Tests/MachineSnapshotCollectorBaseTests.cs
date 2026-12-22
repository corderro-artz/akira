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
            BIOS = new Provider<BIOSSnapshot>(new() { Name = "bios" }),
            ComputerSystem = new Provider<ComputerSystemSnapshot>(new() { Domain = "example.test" }),
            Processes = new Provider<ProcessSnapshot[]>([new() { Name = "limited" }]),
        };

        protected override MachineSnapshotProviders CreateProtectedProviders(MachineSnapshotOptions options) => new()
        {
            Processes = new Provider<ProcessSnapshot[]>(
                [new() { Name = options.IncludeProcessCommandLines ? "with command line" : "full" }]),
        };
    }

    [Fact]
    public async Task Results_and_metadata_are_collected()
    {
        var snapshot = await new Collector().CollectAsync();

        Assert.Equal("bios", snapshot.BIOS!.Data!.Name);
        Assert.Equal("limited", snapshot.Processes!.Data![0].Name);
        Assert.Equal("example.test", snapshot.Domain);
        Assert.Equal(Environment.MachineName, snapshot.MachineName);
        Assert.NotNull(snapshot.AkiraVersion);
        Assert.Null(snapshot.Volumes);
    }

    [Fact]
    public async Task Domain_is_not_read_unless_the_computer_system_is_selected()
    {
        var snapshot = await new Collector(new() { Types = SnapshotTypes.BIOS }).CollectAsync();

        Assert.NotNull(snapshot.BIOS);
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
        Assert.Equal("bios", snapshot.BIOS!.Data!.Name);
        Assert.Equal(Environment.MachineName, snapshot.MachineName);
    }

    [Theory]
    [InlineData(false, "full")]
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
        Assert.Null(snapshot.BIOS);
    }

    [Fact]
    public async Task Normal_start_does_not_run_the_helper() =>
        Assert.False(await new Collector().TryRunHelperAsync(["tool.dll", "--verbose"], CancellationToken.None));

    [Fact]
    public async Task Elevation_without_the_helper_call_is_reported_as_a_mistake()
    {
        if (Environment.IsPrivilegedProcess)
            return; // Nothing to ask for.

        var collector = new Collector(new MachineSnapshotOptions { RequestElevation = true });

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => collector.CollectAsync());

        Assert.Contains(nameof(IMachineSnapshotCollector.TryRunHelperAsync), error.Message);
    }

    [Fact]
    public async Task Cancelled_token_cancels_the_collection() =>
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new Collector().CollectAsync(new CancellationToken(canceled: true)));
}

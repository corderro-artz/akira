namespace Vaporsoft.Akira.Tests;

public class SnapshotSelectionTests
{
    public static TheoryData<SnapshotTypes, string[]> Selections()
    {
        var data = new TheoryData<SnapshotTypes, string[]>
        {
            { SnapshotTypes.None, [] },
            { SnapshotTypes.Network, ["NetworkAdapterConfigurations", "NetworkAdapters"] },
            { SnapshotTypes.Network | SnapshotTypes.Fans, ["Fans", "NetworkAdapterConfigurations", "NetworkAdapters"] },
            { SnapshotTypes.Network & ~SnapshotTypes.NetworkAdapters, ["NetworkAdapterConfigurations"] },
        };
        foreach (var name in SnapshotTypesTests.Snapshots().Select(property => property.Name))
            data.Add(Enum.Parse<SnapshotTypes>(name), [name]);
        return data;
    }

    [Theory]
    [MemberData(nameof(Selections))]
    public async Task Only_the_selected_types_are_read_and_reported(SnapshotTypes types, string[] expected)
    {
        var collector = new FakeCollector(new MachineSnapshotOptions { Types = types });

        var snapshot = await collector.CollectAsync();

        Assert.Equal(expected, collector.Reads);
        Assert.Equal(expected, SnapshotTypesTests.Snapshots()
            .Where(property => property.GetValue(snapshot) is not null).Select(property => property.Name).Order());
        Assert.NotNull(snapshot.MachineName);
    }

    [Fact]
    public async Task Everything_is_selected_by_default()
    {
        var collector = new FakeCollector();

        await collector.CollectAsync();

        Assert.Equal(SnapshotTypesTests.Snapshots().Select(property => property.Name).Order(), collector.Reads);
    }

    [Fact]
    public void Values_that_can_hold_secrets_are_left_out_by_default()
    {
        var options = new MachineSnapshotOptions();

        Assert.False(options.IncludeEnvironmentValues);
        Assert.False(options.IncludeProcessCommandLines);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Helper_collects_only_the_selected_types(bool commandLines)
    {
        var pipe = ElevatedHelper.NewPipeName();
        var receive = ElevatedHelper.ReceiveAsync(
            new("dotnet", ["--version"]) { RedirectStandardOutput = true }, pipe, CancellationToken.None);
        var options = new MachineSnapshotOptions
        {
            Types = SnapshotTypes.Sensors,
            IncludeProcessCommandLines = commandLines,
        };
        var helper = new FakeCollector();

        await helper.TryRunHelperAsync(["tool.dll", .. ElevatedHelper.Arguments(pipe, options)], CancellationToken.None);

        await receive;
        Assert.Equal(["ThermalZones"], helper.Reads);
    }

    [Theory]
    [InlineData(SnapshotTypes.All, 1)]
    [InlineData(SnapshotTypes.Sensors, 1)]
    [InlineData(SnapshotTypes.Storage, 0)]
    public async Task User_is_asked_only_if_a_protected_type_is_selected(SnapshotTypes types, int prompts)
    {
        if (Environment.IsPrivilegedProcess)
            return; // Nothing to ask for.

        var collector = new FakeCollector(new MachineSnapshotOptions { Types = types, RequestElevation = true });
        await collector.TryRunHelperAsync(["tool.dll"], CancellationToken.None);

        await collector.CollectAsync();

        Assert.Equal(prompts, collector.Prompts);
    }
}

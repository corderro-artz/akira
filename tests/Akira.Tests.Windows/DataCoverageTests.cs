using Vaporsoft.Akira.Windows;

namespace Vaporsoft.Akira.Tests.Windows;

/// <summary>Properties that need more than a direct copy, and values callers can leave out.</summary>
public class DataCoverageTests
{
    private static FakeWmiQueryExecutor Row(params (string Name, object? Value)[] properties) =>
        FakeWmiQueryExecutor.WithSingleRow(properties.ToDictionary(p => p.Name, p => p.Value));

    [Fact]
    public async Task Bios_release_date_does_not_shift_with_the_local_time_zone()
    {
        var result = await new BIOSSnapshotProvider(
            Row(("ReleaseDate", "20260104000000.000000+000"))).GetSnapshotAsync();

        Assert.Equal(new DateOnly(2026, 1, 4), result.Data!.ReleaseDate);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void AsDateOnly_empty_returns_null(string? value) =>
        Assert.Null(WmiValueConverter.AsDateOnly(value));

    [Theory]
    [InlineData("garbage")]
    [InlineData("2026")]
    public void AsDateOnly_invalid_throws(string value) =>
        Assert.Throws<FormatException>(() => WmiValueConverter.AsDateOnly(value));

    [Fact]
    public async Task Printer_last_reset_is_a_date()
    {
        var result = await new PrinterSnapshotProvider(
            Row(("TimeOfLastReset", "20260104120000.000000+000"))).GetSnapshotAsync();

        Assert.Equal(
            new DateTime(2026, 1, 4, 12, 0, 0, DateTimeKind.Utc),
            result.Data![0].TimeOfLastReset!.Value.ToUniversalTime());
    }

    [Fact]
    public async Task Process_maps_creation_date_and_computer_name()
    {
        var result = await new ProcessSnapshotProvider(
            Row(("CreationDate", "20260104120000.000000+000"), ("CSName", "PC"))).GetSnapshotAsync();

        var process = result.Data![0];
        Assert.Equal(
            new DateTime(2026, 1, 4, 12, 0, 0, DateTimeKind.Utc), process.CreationDate!.Value.ToUniversalTime());
        Assert.Equal("PC", process.CSName);
    }

    [Fact]
    public async Task Battery_maps_life_and_recharge_time()
    {
        var result = await new BatterySnapshotProvider(
            Row(("BatteryRechargeTime", 90U), ("ExpectedBatteryLife", 240U))).GetSnapshotAsync();

        Assert.Equal(90U, result.Data![0].BatteryRechargeTime);
        Assert.Equal(240U, result.Data[0].ExpectedBatteryLife);
    }

    [Fact]
    public async Task ComputerSystem_maps_startup_settings()
    {
        var result = await new ComputerSystemSnapshotProvider(Row(
            ("SystemStartupDelay", (ushort)30),
            ("SystemStartupOptions", new[] { "Windows" }),
            ("SystemStartupSetting", (byte)1))).GetSnapshotAsync();

        Assert.Equal((ushort)30, result.Data!.SystemStartupDelay);
        Assert.Equal(["Windows"], result.Data.SystemStartupOptions!);
        Assert.Equal((byte)1, result.Data.SystemStartupSetting);
    }

    [Fact]
    public async Task Disk_and_volume_flags_are_mapped()
    {
        var disk = await new LogicalDiskSnapshotProvider(Row(("VolumeDirty", true))).GetSnapshotAsync();
        var volume = await new VolumeSnapshotProvider(Row(
            ("BootVolume", true), ("PageFilePresent", false), ("SystemVolume", true))).GetSnapshotAsync();

        Assert.True(disk.Data![0].VolumeDirty);
        Assert.True(volume.Data![0].BootVolume);
        Assert.False(volume.Data[0].PageFilePresent);
        Assert.True(volume.Data[0].SystemVolume);
    }

    [Fact]
    public async Task Printer_and_ipsec_values_are_mapped()
    {
        var printer = await new PrinterSnapshotProvider(
            Row(("PrinterState", 4U), ("SpoolEnabled", true))).GetSnapshotAsync();
        var network = await new NetworkAdapterConfigurationSnapshotProvider(Row(
            ("IPSecPermitIPProtocols", new[] { "0" }),
            ("IPSecPermitTCPPorts", new[] { "80" }),
            ("IPSecPermitUDPPorts", new[] { "53" }))).GetSnapshotAsync();

        Assert.Equal(4U, printer.Data![0].PrinterState);
        Assert.True(printer.Data[0].SpoolEnabled);
        Assert.Equal(["0"], network.Data![0].IPSecPermitIPProtocols!);
        Assert.Equal(["80"], network.Data[0].IPSecPermitTCPPorts!);
        Assert.Equal(["53"], network.Data[0].IPSecPermitUDPPorts!);
    }

    private static readonly FakeWmiQueryExecutor SecretsRow = Row(
        ("Name", "API_KEY"), ("VariableValue", "secret"), ("CommandLine", "app --token secret"));

    [Fact]
    public async Task Collector_defaults_include_environment_values_but_not_command_lines()
    {
        var snapshot = await new MachineSnapshotCollector(SecretsRow).CollectAsync();

        Assert.Equal("secret", snapshot.EnvironmentVariables!.Data![0].VariableValue);
        Assert.Null(snapshot.Processes!.Data![0].CommandLine);
    }

    [Fact]
    public async Task Collector_can_leave_out_environment_values()
    {
        var options = new MachineSnapshotOptions { IncludeEnvironmentValues = false };

        var snapshot = await new MachineSnapshotCollector(SecretsRow, options).CollectAsync();

        var variable = snapshot.EnvironmentVariables!.Data![0];
        Assert.Equal("API_KEY", variable.Name);
        Assert.Null(variable.VariableValue);
    }

    [Fact]
    public async Task Collector_can_include_command_lines()
    {
        var options = new MachineSnapshotOptions { IncludeProcessCommandLines = true };

        var snapshot = await new MachineSnapshotCollector(SecretsRow, options).CollectAsync();

        Assert.Equal("app --token secret", snapshot.Processes!.Data![0].CommandLine);
    }
}

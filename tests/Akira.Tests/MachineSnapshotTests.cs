using System.Text.Json;
using Vaporsoft.Akira;

namespace Vaporsoft.Akira.Tests;

public class MachineSnapshotTests
{
    [Fact]
    public void Default_instance_has_null_properties()
    {
        var snapshot = new MachineSnapshot();

        Assert.Null(snapshot.MachineName);
        Assert.Null(snapshot.DnsHostName);
        Assert.Null(snapshot.Domain);
        Assert.Null(snapshot.OSDescription);
        Assert.Null(snapshot.OSVersion);
        Assert.Null(snapshot.RuntimeDescription);
        Assert.Null(snapshot.AkiraVersion);
        Assert.Null(snapshot.Bios);
        Assert.Null(snapshot.BaseBoard);
        Assert.Null(snapshot.Batteries);
        Assert.Null(snapshot.ComputerSystem);
        Assert.Null(snapshot.ComputerSystemProduct);
        Assert.Null(snapshot.DesktopMonitors);
        Assert.Null(snapshot.DiskDrives);
        Assert.Null(snapshot.DiskPartitions);
        Assert.Null(snapshot.EnvironmentVariables);
        Assert.Null(snapshot.Fans);
        Assert.Null(snapshot.LogicalDisks);
        Assert.Null(snapshot.NetworkAdapters);
        Assert.Null(snapshot.NetworkAdapterConfigurations);
        Assert.Null(snapshot.OperatingSystem);
        Assert.Null(snapshot.PhysicalMemory);
        Assert.Null(snapshot.Printers);
        Assert.Null(snapshot.Processors);
        Assert.Null(snapshot.Processes);
        Assert.Null(snapshot.Services);
        Assert.Null(snapshot.SoundDevices);
        Assert.Null(snapshot.StartupCommands);
        Assert.Null(snapshot.ThermalZones);
        Assert.Null(snapshot.TimeZone);
        Assert.Null(snapshot.UserAccounts);
        Assert.Null(snapshot.VideoControllers);
        Assert.Null(snapshot.Volumes);
    }

    [Fact]
    public void Json_holds_the_snapshot_and_can_be_read_again()
    {
        var snapshot = new MachineSnapshot
        {
            MachineName = "TestPC",
            Bios = SnapshotResult<BiosSnapshot>.Ok(new() { Manufacturer = "Test" }, "source", 1),
        };

        var json = snapshot.ToJson();

        Assert.Equal(JsonSerializer.Serialize(snapshot, AkiraJsonContext.Default.MachineSnapshot), json);
        Assert.Equal("Test", MachineSnapshot.FromJson(json).Bios!.Data!.Manufacturer);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("not json")]
    public void Other_text_is_not_a_snapshot(string json) =>
        Assert.ThrowsAny<JsonException>(() => MachineSnapshot.FromJson(json));

    [Fact]
    public void Init_properties_can_be_set()
    {
        var now = DateTimeOffset.UtcNow;
        var snapshot = new MachineSnapshot
        {
            MachineName = "TestPC",
            DnsHostName = "testpc.local",
            Domain = "WORKGROUP",
            OSDescription = "Windows 11",
            OSVersion = "10.0.26100",
            RuntimeDescription = ".NET 10.0.0",
            CollectedAtUtc = now,
            AkiraVersion = "0.1.0",
            Bios = SnapshotResult<BiosSnapshot>.Ok(new BiosSnapshot(), "WMI:Win32_BIOS", 1.0),
        };

        Assert.Equal("TestPC", snapshot.MachineName);
        Assert.Equal("testpc.local", snapshot.DnsHostName);
        Assert.Equal("WORKGROUP", snapshot.Domain);
        Assert.Equal("Windows 11", snapshot.OSDescription);
        Assert.Equal("10.0.26100", snapshot.OSVersion);
        Assert.Equal(".NET 10.0.0", snapshot.RuntimeDescription);
        Assert.Equal(now, snapshot.CollectedAtUtc);
        Assert.Equal("0.1.0", snapshot.AkiraVersion);
        Assert.NotNull(snapshot.Bios);
        Assert.True(snapshot.Bios!.Success);
    }
}

using System.Text.Json;
using Vaporsoft.Akira;

namespace Vaporsoft.Akira.Tests;

public class AkiraJsonContextTests
{
    [Fact]
    public void Can_serialize_MachineSnapshot()
    {
        var snapshot = new MachineSnapshot
        {
            MachineName = "TestPC",
            CollectedAtUtc = DateTimeOffset.UtcNow,
            Bios = SnapshotResult<BiosSnapshot>.Ok(
                new BiosSnapshot { Caption = "BIOS v1.0", Manufacturer = "TestCorp" },
                "WMI:Win32_BIOS", 5.0),
        };

        var json = JsonSerializer.Serialize(snapshot, AkiraJsonContext.Default.MachineSnapshot);

        Assert.NotNull(json);
        Assert.Contains("\"machineName\"", json);
        Assert.Contains("TestPC", json);
        Assert.Contains("BIOS v1.0", json);
    }

    [Fact]
    public void Can_roundtrip_MachineSnapshot()
    {
        var original = new MachineSnapshot
        {
            MachineName = "RoundTrip",
            OSDescription = "Test OS",
        };

        var json = JsonSerializer.Serialize(original, AkiraJsonContext.Default.MachineSnapshot);
        var deserialized = JsonSerializer.Deserialize(json, AkiraJsonContext.Default.MachineSnapshot);

        Assert.NotNull(deserialized);
        Assert.Equal("RoundTrip", deserialized!.MachineName);
        Assert.Equal("Test OS", deserialized.OSDescription);
    }

    [Fact]
    public void Can_serialize_individual_snapshot_dto()
    {
        var bios = new BiosSnapshot
        {
            Caption = "Test",
            Manufacturer = "Corp",
            SmbiosPresent = true,
            SmbiosMajorVersion = 3,
        };

        var json = JsonSerializer.Serialize(bios, AkiraJsonContext.Default.BiosSnapshot);

        Assert.Contains("\"caption\"", json);
        Assert.Contains("\"manufacturer\"", json);
        Assert.Contains("\"smbiosPresent\"", json);
    }

    [Fact]
    public void Can_serialize_SnapshotResult_with_data()
    {
        var result = SnapshotResult<ProcessorSnapshot[]>.Ok(
            new[] { new ProcessorSnapshot { Name = "CPU0", NumberOfCores = 8 } },
            "WMI:Win32_Processor", 10.0);

        var json = JsonSerializer.Serialize(result, AkiraJsonContext.Default.SnapshotResultProcessorSnapshotArray);

        Assert.Contains("CPU0", json);
        Assert.Contains("\"success\"", json);
    }

    /// <summary>Numbers keep a code that is newer than the enum, and are the same as in WMI.</summary>
    [Fact]
    public void Codes_are_written_as_numbers()
    {
        var battery = new BatterySnapshot
        {
            BatteryStatus = BatteryStatus.Charging,
            PowerManagementCapabilities = [PowerManagementCapability.Enabled, (PowerManagementCapability)99],
        };

        var json = JsonSerializer.SerializeToNode(battery, AkiraJsonContext.Default.BatterySnapshot)!;
        var back = json.Deserialize(AkiraJsonContext.Default.BatterySnapshot)!;

        Assert.Equal(6, (int)json["batteryStatus"]!);
        Assert.Equal([3, 99], json["powerManagementCapabilities"]!.AsArray().Select(code => (int)code!));
        Assert.Equal(battery.PowerManagementCapabilities, back.PowerManagementCapabilities);
    }

    [Fact]
    public void Null_properties_are_omitted()
    {
        var dto = new ComputerSystemProductSnapshot { Name = "Product" };

        var json = JsonSerializer.Serialize(dto, AkiraJsonContext.Default.ComputerSystemProductSnapshot);

        Assert.Contains("\"name\"", json);
        Assert.DoesNotContain("\"caption\"", json);
        Assert.DoesNotContain("\"description\"", json);
    }

    [Fact]
    public void Can_roundtrip_SnapshotResult_fail()
    {
        var result = SnapshotResult<BiosSnapshot>.Fail("src", "error msg", 1.0);

        var json = JsonSerializer.Serialize(result, AkiraJsonContext.Default.SnapshotResultBiosSnapshot);
        var back = JsonSerializer.Deserialize(json, AkiraJsonContext.Default.SnapshotResultBiosSnapshot);

        Assert.NotNull(back);
        Assert.False(back!.Success);
        Assert.Equal("error msg", back.Error);
    }
}

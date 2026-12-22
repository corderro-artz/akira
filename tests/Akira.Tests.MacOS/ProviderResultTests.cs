using System.Reflection;
using System.Text.Json;
using Vaporsoft.Akira.MacOS;

namespace Vaporsoft.Akira.Tests.MacOS;

/// <summary>How the collector reports results, with a fake system and on a real Mac.</summary>
public class ProviderResultTests
{
    private static readonly PropertyInfo[] ResultProperties = [.. typeof(MachineSnapshot).GetProperties()
        .Where(p => p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(SnapshotResult<>))];

    [Fact]
    public async Task Cancelled_token_cancels_provider_and_collector()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new BIOSSnapshotProvider(new FakeMacOSSystem()).GetSnapshotAsync(cts.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new MachineSnapshotCollector(new FakeMacOSSystem()).CollectAsync(cts.Token));
    }

    [Fact]
    public async Task Collector_fills_every_result_even_on_an_empty_system()
    {
        var snapshot = await new MachineSnapshotCollector(new FakeMacOSSystem()).CollectAsync();

        Assert.Equal(26, ResultProperties.Length);
        Assert.All(ResultProperties, p => Assert.NotNull(p.GetValue(snapshot)));
    }

    [Fact]
    public async Task Poll_reports_only_the_selected_types()
    {
        var collector = new MachineSnapshotCollector(
            new FakeMacOSSystem(), new MachineSnapshotOptions { Types = SnapshotTypes.Network });

        await foreach (var snapshot in collector.PollAsync(TimeSpan.FromHours(1)))
        {
            Assert.Equal(["NetworkAdapterConfigurations", "NetworkAdapters"], ResultProperties
                .Where(p => p.GetValue(snapshot) is not null).Select(p => p.Name).Order());
            break;
        }
    }

    /// <summary>Does nothing except on macOS, where it reads the real machine.</summary>
    [Fact]
    public async Task Collects_a_complete_snapshot_on_a_real_machine()
    {
        if (!OperatingSystem.IsMacOS())
            return;

        var options = new MachineSnapshotOptions { IncludeProcessCommandLines = true };
        var snapshot = await new MachineSnapshotCollector(new MacOSSystem(), options).CollectAsync();

        // Virtual machines have no fans or temperatures, Apple silicon has no memory modules, and
        // printers need root. Everything else has to work.
        string[] optional = ["Fans", "ThermalZones", "PhysicalMemory", "Printers"];
        Assert.All(ResultProperties.Where(p => !optional.Contains(p.Name)), p =>
        {
            var result = JsonSerializer.SerializeToElement(p.GetValue(snapshot), p.PropertyType, AkiraJsonContext.Default);
            Assert.True(result.GetProperty("success").GetBoolean(), $"{p.Name}: {result}");
        });

        Assert.StartsWith("macOS", snapshot.OperatingSystem!.Data!.Caption);
        Assert.Equal((int)TimeZoneInfo.Local.BaseUtcOffset.TotalMinutes, snapshot.TimeZone!.Data!.Bias);
        Assert.False(string.IsNullOrEmpty(snapshot.ComputerSystemProduct!.Data!.IdentifyingNumber));
        Assert.True(snapshot.ComputerSystem!.Data!.TotalPhysicalMemory > 1UL << 30);
        Assert.NotEmpty(snapshot.DiskDrives!.Data!);
        Assert.NotEmpty(snapshot.DiskPartitions!.Data!);
        Assert.Contains(snapshot.LogicalDisks!.Data!, d => d is { DeviceID: "/", FileSystem: "apfs", Size: > 0, FreeSpace: > 0 });
        Assert.Contains(snapshot.Volumes!.Data!, v => v is { BootVolume: true, Label.Length: > 0 });
        Assert.Contains(snapshot.NetworkAdapters!.Data!, a => a is { PhysicalAdapter: true, MACAddress.Length: 17 });
        Assert.Contains(snapshot.NetworkAdapterConfigurations!.Data!, a => a.DefaultIPGateway is { Length: > 0 });
        Assert.Contains(snapshot.Services!.Data!, s => s.State == "Running");
        Assert.Contains(snapshot.UserAccounts!.Data!, u => u is { Name: "root", SID: "0" });

        var self = Assert.Single(snapshot.Processes!.Data!, p => p.ProcessId == (uint)Environment.ProcessId);
        Assert.Equal(Environment.ProcessPath, self.ExecutablePath);
        Assert.Contains("Akira.Tests.MacOS", self.CommandLine);
        Assert.True(self.WorkingSetSize > 1 << 20);
        Assert.InRange(self.UserModeTime!.Value, 100_000UL, 6_000_000_000UL); // 10 ms to 10 min.
        Assert.InRange(self.CreationDate!.Value, DateTime.Now.AddMinutes(-10), DateTime.Now);
    }
}

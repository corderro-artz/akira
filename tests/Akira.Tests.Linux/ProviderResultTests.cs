using System.Reflection;
using System.Text.Json;
using Vaporsoft.Akira.Linux;

namespace Vaporsoft.Akira.Tests.Linux;

/// <summary>How the providers and the collector report missing sources, denied files and cancellation.</summary>
public class ProviderResultTests
{
    [Fact]
    public async Task Missing_source_is_unsupported()
    {
        var result = await new BIOSSnapshotProvider(new FakeLinuxSystem()).GetSnapshotAsync();

        Assert.False(result.Success);
        Assert.False(result.IsSupported);
        Assert.Contains("/sys/class/dmi/id", result.Error);
    }

    [Fact]
    public async Task Denied_value_makes_the_result_partial()
    {
        var system = new FakeLinuxSystem { { "/sys/class/dmi/id/bios_vendor", "ACME" } }
            .Deny("/sys/class/dmi/id/product_serial");

        var result = await new BIOSSnapshotProvider(system).GetSnapshotAsync();

        Assert.True(result.Success);
        Assert.True(result.IsPartial);
        Assert.Equal("ACME", result.Data!.Manufacturer);
        Assert.Equal("/sys/class/dmi/id/product_serial: permission denied", Assert.Single(result.Warnings!));
    }

    [Fact]
    public async Task Memory_without_root_fails_with_the_reason()
    {
        var system = new FakeLinuxSystem().Deny("/sys/firmware/dmi/tables/DMI");

        var result = await new PhysicalMemorySnapshotProvider(system).GetSnapshotAsync();

        Assert.False(result.Success);
        Assert.True(result.IsSupported);
        Assert.Contains("root", result.Error);
    }

    [Fact]
    public async Task Cancelled_token_cancels_provider_and_collector()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new BIOSSnapshotProvider(new FakeLinuxSystem()).GetSnapshotAsync(cts.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new MachineSnapshotCollector(new FakeLinuxSystem()).CollectAsync(cts.Token));
    }

    [Fact]
    public async Task Collector_fills_every_result_even_on_an_empty_system()
    {
        IMachineSnapshotCollector collector = new MachineSnapshotCollector(new FakeLinuxSystem());

        var snapshot = await collector.CollectAsync();

        Assert.Equal(26, Results(snapshot).Count());
        Assert.All(Results(snapshot), r => Assert.NotNull(r.Value));
    }

    [Fact]
    public async Task Poll_reports_only_the_selected_types()
    {
        var collector = new MachineSnapshotCollector(
            new FakeLinuxSystem(), new MachineSnapshotOptions { Types = SnapshotTypes.Network });

        await foreach (var snapshot in collector.PollAsync(TimeSpan.FromHours(1)))
        {
            Assert.Equal(["NetworkAdapterConfigurations", "NetworkAdapters"], Results(snapshot)
                .Where(r => r.Value is not null).Select(r => r.Name).Order());
            break;
        }
    }

    [Fact]
    public async Task Collector_applies_the_options()
    {
        var system = new FakeLinuxSystem
        {
            { "/proc/self/environ", "API_KEY=secret\0" },
            { "/proc/7/stat", "7 (app) S 1\n" },
            { "/proc/7/cmdline", "app\0secret\0" },
        };

        var defaults = await new MachineSnapshotCollector(system).CollectAsync();
        var changed = await new MachineSnapshotCollector(system, new MachineSnapshotOptions
        {
            IncludeEnvironmentValues = false,
            IncludeProcessCommandLines = true,
        }).CollectAsync();

        Assert.Equal("secret", defaults.EnvironmentVariables!.Data![0].VariableValue);
        Assert.Null(defaults.Processes!.Data![0].CommandLine);
        Assert.Null(changed.EnvironmentVariables!.Data![0].VariableValue);
        Assert.Equal("app secret", changed.Processes!.Data![0].CommandLine);
    }

    /// <summary>Reads the machine that runs the tests, so it only checks something on Linux.</summary>
    [Fact]
    public async Task Real_system_has_no_unexpected_failures()
    {
        if (!OperatingSystem.IsLinux())
            return;

        var snapshot = await new MachineSnapshotCollector(new LinuxSystem()).CollectAsync();

        foreach (var (name, value) in Results(snapshot))
        {
            var type = value!.GetType();
            var success = (bool)type.GetProperty("Success")!.GetValue(value)!;
            var supported = (bool)type.GetProperty("IsSupported")!.GetValue(value)!;
            var error = (string?)type.GetProperty("Error")!.GetValue(value);
            Assert.True(success || !supported || error!.Contains("root", StringComparison.Ordinal), $"{name}: {error}");
        }

        Assert.NotNull(snapshot.OperatingSystem!.Data!.Caption);
        Assert.Contains(snapshot.Processes!.Data!, p => p.ProcessId == Environment.ProcessId);
        Assert.NotEmpty(snapshot.Processors!.Data!);
        Assert.NotEmpty(JsonSerializer.Serialize(snapshot, AkiraJsonContext.Default.MachineSnapshot));
    }

    private static IEnumerable<(string Name, object? Value)> Results(MachineSnapshot snapshot) =>
        typeof(MachineSnapshot).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(SnapshotResult<>))
            .Select(p => (p.Name, p.GetValue(snapshot)));
}

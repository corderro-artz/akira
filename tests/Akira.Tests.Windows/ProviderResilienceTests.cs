using System.Management;
using Vaporsoft.Akira.Windows;

namespace Vaporsoft.Akira.Tests.Windows;

/// <summary>
/// Behavior the provider base classes share when WMI returns bad data,
/// lacks a class, or the caller cancels.
/// </summary>
public class ProviderResilienceTests
{
    private static readonly Dictionary<string, object?> GoodRow = new() { ["Name"] = "good" };

    private static readonly Dictionary<string, object?> BadDateRow = new()
    {
        ["Name"] = "bad date",
        ["InstallDate"] = "garbage",
    };

    [Fact]
    public async Task Collection_keeps_every_row_when_one_property_is_unreadable()
    {
        var provider = new ProcessSnapshotProvider(FakeWmiQueryExecutor.WithRows(GoodRow, BadDateRow));

        var result = await provider.GetSnapshotAsync();

        Assert.True(result.Success);
        Assert.Equal(["good", "bad date"], result.Data!.Select(p => p.Name));
        Assert.Null(result.Data![1].InstallDate);
    }

    [Fact]
    public async Task Collection_reports_the_unreadable_property()
    {
        var provider = new ProcessSnapshotProvider(FakeWmiQueryExecutor.WithRows(GoodRow, BadDateRow));

        var result = await provider.GetSnapshotAsync();

        Assert.True(result.IsPartial);
        Assert.Contains("InstallDate", Assert.Single(result.Warnings!));
    }

    [Fact]
    public async Task Singleton_keeps_other_properties_when_one_is_unreadable()
    {
        var provider = new BIOSSnapshotProvider(FakeWmiQueryExecutor.WithSingleRow(BadDateRow));

        var result = await provider.GetSnapshotAsync();

        Assert.True(result.Success);
        Assert.True(result.IsPartial);
        Assert.Equal("bad date", result.Data!.Name);
        Assert.Contains("InstallDate", Assert.Single(result.Warnings!));
    }

    [Fact]
    public async Task Clean_result_is_not_partial()
    {
        var result = await new ProcessSnapshotProvider(FakeWmiQueryExecutor.WithRows(GoodRow)).GetSnapshotAsync();

        Assert.False(result.IsPartial);
        Assert.Null(result.Warnings);
    }

    [Fact]
    public async Task Collection_drops_only_the_row_that_cannot_be_mapped()
    {
        var provider = new RequiresNameProvider(FakeWmiQueryExecutor.WithRows(
            GoodRow, new Dictionary<string, object?> { ["Other"] = 1 }));

        var result = await provider.GetSnapshotAsync();

        Assert.True(result.Success);
        Assert.True(result.IsPartial);
        Assert.Equal("good", Assert.Single(result.Data!).Name);
        Assert.Single(result.Warnings!);
    }

    [Fact]
    public async Task Collection_fails_when_no_row_can_be_mapped()
    {
        var provider = new RequiresNameProvider(FakeWmiQueryExecutor.WithSingleRow(
            new Dictionary<string, object?> { ["Other"] = 1 }));

        var result = await provider.GetSnapshotAsync();

        Assert.False(result.Success);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public async Task Missing_wmi_class_is_unsupported_for_collections()
    {
        var result = await new BatterySnapshotProvider(new FakeWmiQueryExecutor(MissingClassError())).GetSnapshotAsync();

        Assert.False(result.Success);
        Assert.False(result.IsSupported);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public async Task Missing_wmi_class_is_unsupported_for_singletons()
    {
        var result = await new BIOSSnapshotProvider(new FakeWmiQueryExecutor(MissingClassError())).GetSnapshotAsync();

        Assert.False(result.Success);
        Assert.False(result.IsSupported);
    }

    [Fact]
    public async Task Other_errors_stay_supported()
    {
        var result = await new BIOSSnapshotProvider(
            new FakeWmiQueryExecutor(new UnauthorizedAccessException("denied"))).GetSnapshotAsync();

        Assert.False(result.Success);
        Assert.True(result.IsSupported);
    }

    [Fact]
    public async Task Cancelled_token_stops_provider_before_querying()
    {
        var executor = FakeWmiQueryExecutor.WithRows(GoodRow);
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new ProcessSnapshotProvider(executor).GetSnapshotAsync(cts.Token));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new BIOSSnapshotProvider(executor).GetSnapshotAsync(cts.Token));
        Assert.Null(executor.LastQuery);
    }

    [Fact]
    public async Task Cancelling_during_the_query_cancels_the_provider()
    {
        using var cts = new CancellationTokenSource();
        var executor = new CancellingExecutor(cts);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => new ProcessSnapshotProvider(executor).GetSnapshotAsync(cts.Token));
    }

    [Fact]
    public void Wmi_executor_honors_the_token()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Assert.ThrowsAny<OperationCanceledException>(
            () => new WmiQueryExecutor().Query(@"root\CIMV2", "SELECT Name FROM Win32_BIOS", cts.Token));
    }

    /// <summary>
    /// Feeds each provider values of the CIM types this machine's WMI schema declares.
    /// The other fakes accept any CLR type, so they cannot notice a wrong converter.
    /// </summary>
    [Fact]
    public async Task Every_provider_reads_the_types_the_wmi_schema_declares()
    {
        var snapshot = await new MachineSnapshotCollector(new SchemaTypedExecutor()).CollectAsync();

        var problems = new List<string>();
        foreach (var property in typeof(MachineSnapshot).GetProperties())
        {
            if (!property.PropertyType.IsGenericType ||
                property.PropertyType.GetGenericTypeDefinition() != typeof(SnapshotResult<>))
                continue;

            var result = property.GetValue(snapshot)!;
            object? Read(string name) => property.PropertyType.GetProperty(name)!.GetValue(result);
            if (Read("Success") is false)
                problems.Add($"{property.Name}: {Read("Error")}");
            if (Read("Warnings") is string[] warnings)
                problems.Add($"{property.Name}: {string.Join("; ", warnings)}");
        }

        Assert.Empty(problems);
    }

    // The ErrorCode of a ManagementException cannot be set, so take a real one from WMI.
    private static ManagementException MissingClassError() =>
        Assert.Throws<ManagementException>(
            () => new WmiQueryExecutor().Query(@"root\CIMV2", "SELECT * FROM Akira_NoSuchClass"));

    private sealed class NamedSnapshot
    {
        public string? Name { get; init; }
    }

    private sealed class RequiresNameProvider(IWmiQueryExecutor executor)
        : WmiCollectionSnapshotProvider<NamedSnapshot>(executor)
    {
        protected override string WmiClassName => "Test";

        protected override NamedSnapshot Map(IReadOnlyDictionary<string, object?> properties) =>
            new() { Name = (string)properties["Name"]! };
    }

    private sealed class CancellingExecutor(CancellationTokenSource cts) : IWmiQueryExecutor
    {
        public IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(string wmiNamespace, string wqlQuery, CancellationToken cancellationToken = default)
        {
            cts.Cancel();
            return [GoodRow];
        }
    }

    private sealed class SchemaTypedExecutor : IWmiQueryExecutor
    {
        public IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(string wmiNamespace, string wqlQuery, CancellationToken cancellationToken = default)
        {
            using var wmiClass = new ManagementClass(wmiNamespace, wqlQuery.Split(" FROM ")[1].Split(' ')[0], null);
            var row = new Dictionary<string, object?>();
            try
            {
                foreach (var property in wmiClass.Properties)
                    row[property.Name] = Sample(property.Type, property.IsArray);
            }
            catch (ManagementException) when (wmiNamespace == @"root\WMI")
            {
                // Virtual machines often have no ACPI thermal zone class.
                return [];
            }

            return [row];
        }

        private static object? Sample(CimType type, bool isArray)
        {
            object? value = type switch
            {
                CimType.Boolean => true,
                CimType.UInt8 => (byte)1,
                CimType.SInt16 => (short)1,
                CimType.UInt16 => (ushort)1,
                CimType.SInt32 => 1,
                CimType.UInt32 => 1U,
                CimType.SInt64 => 1L,
                CimType.UInt64 => 1UL,
                CimType.Real32 => 1F,
                CimType.Real64 => 1D,
                CimType.String => "sample",
                CimType.DateTime => "20260102030405.000000+000",
                _ => null,
            };
            if (value is null || !isArray)
                return value;

            var array = Array.CreateInstance(value.GetType(), 1);
            array.SetValue(value, 0);
            return array;
        }
    }
}

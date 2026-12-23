using Vaporsoft.Akira;

namespace Vaporsoft.Akira.Tests;

public class SnapshotResultTests
{
    [Fact]
    public void Ok_sets_all_properties()
    {
        var data = new BiosSnapshot { Caption = "Test" };
        var result = SnapshotResult<BiosSnapshot>.Ok(data, "WMI:Win32_BIOS", 42.5);

        Assert.True(result.Success);
        Assert.True(result.IsSupported);
        Assert.False(result.IsPartial);
        Assert.Same(data, result.Data);
        Assert.Equal("WMI:Win32_BIOS", result.Source);
        Assert.Equal(42.5, result.DurationMs);
        Assert.Null(result.Error);
        Assert.Null(result.Warnings);
        Assert.True(result.CollectedAtUtc <= DateTimeOffset.UtcNow);
        Assert.True(result.CollectedAtUtc > DateTimeOffset.UtcNow.AddSeconds(-5));
    }

    [Fact]
    public void Fail_sets_all_properties()
    {
        var result = SnapshotResult<BiosSnapshot>.Fail("WMI:Win32_BIOS", "Something broke", 10.0);

        Assert.False(result.Success);
        Assert.True(result.IsSupported);
        Assert.False(result.IsPartial);
        Assert.Null(result.Data);
        Assert.Equal("WMI:Win32_BIOS", result.Source);
        Assert.Equal("Something broke", result.Error);
        Assert.Equal(10.0, result.DurationMs);
        Assert.True(result.CollectedAtUtc <= DateTimeOffset.UtcNow);
    }

    [Fact]
    public void Unsupported_sets_all_properties()
    {
        var result = SnapshotResult<BiosSnapshot>.Unsupported("WMI:Win32_BIOS");

        Assert.False(result.Success);
        Assert.False(result.IsSupported);
        Assert.False(result.IsPartial);
        Assert.Null(result.Data);
        Assert.Equal("WMI:Win32_BIOS", result.Source);
        Assert.Equal("Not supported on the current platform.", result.Error);
        Assert.Equal(0.0, result.DurationMs);
        Assert.True(result.CollectedAtUtc <= DateTimeOffset.UtcNow);
    }

    /// <summary>The compiler accepts this without "!", because Success says which of the two is set.</summary>
    [Fact]
    public void Success_tells_the_compiler_whether_there_is_data()
    {
        Assert.Equal("Test", Describe(SnapshotResult<BiosSnapshot>.Ok(new() { Caption = "Test" }, "source", 1)));
        Assert.Equal("broken", Describe(SnapshotResult<BiosSnapshot>.Fail("source", "broken", 1)));

        static string? Describe(SnapshotResult<BiosSnapshot> result) =>
            result.Success ? result.Data.Caption : result.Error.ToLowerInvariant();
    }

    [Fact]
    public void Ok_with_array_type()
    {
        var data = new[] { new BatterySnapshot { Caption = "Bat1" } };
        var result = SnapshotResult<BatterySnapshot[]>.Ok(data, "WMI:Win32_Battery", 5.0);

        Assert.True(result.Success);
        Assert.Single(result.Data!);
        Assert.Equal("Bat1", result.Data![0].Caption);
    }

    [Fact]
    public void Warnings_can_be_set_via_init()
    {
        var result = new SnapshotResult<BiosSnapshot>
        {
            Success = true,
            Warnings = new[] { "Warning 1", "Warning 2" },
            IsPartial = true,
        };

        Assert.True(result.IsPartial);
        Assert.Equal(2, result.Warnings!.Length);
    }

    [Fact]
    public void Ok_WithWarnings_IsPartial()
    {
        var result = SnapshotResult<BiosSnapshot>.Ok(new BiosSnapshot(), "source", 1, ["not readable"]);

        Assert.True(result.Success);
        Assert.True(result.IsPartial);
        Assert.Equal(["not readable"], result.Warnings!);
    }

    [Fact]
    public void Ok_WithEmptyWarnings_IsComplete()
    {
        var result = SnapshotResult<BiosSnapshot>.Ok(new BiosSnapshot(), "source", 1, []);

        Assert.False(result.IsPartial);
        Assert.Null(result.Warnings);
    }

    [Fact]
    public void Unsupported_KeepsTheReason()
    {
        var result = SnapshotResult<BiosSnapshot>.Unsupported("source", "no such class", 2);

        Assert.False(result.IsSupported);
        Assert.Equal("no such class", result.Error);
        Assert.Equal(2, result.DurationMs);
    }
}

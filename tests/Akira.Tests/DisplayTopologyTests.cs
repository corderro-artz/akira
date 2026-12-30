using System.Text.Json;
using Vaporsoft.Akira;

namespace Vaporsoft.Akira.Tests;

public class DisplayTopologyTests
{
    [Fact]
    public void New_and_legacy_monitor_snapshots_round_trip_without_invented_fields()
    {
        var original = new MachineSnapshot
        {
            DesktopMonitors = SnapshotResult<DesktopMonitorSnapshot[]>.Ok([
                new() { DisplayId = "win:adapter:target:1", AdapterId = "win:adapter", SourceId = "win:source",
                    IsActive = true, IsPrimary = true, IsConnected = true, IsMirrored = false,
                    ActivePixelWidth = 3840, ActivePixelHeight = 2160, LogicalWidth = 2560, LogicalHeight = 1440,
                    LogicalX = -2560, LogicalY = 0, RefreshRateHz = 60000d / 1001, RefreshRateNumerator = 60000, RefreshRateDenominator = 1001 },
                new() { ScreenWidth = 1920, ScreenHeight = 1080 },
            ], "fixture", 0),
        };
        var json = JsonSerializer.Serialize(original, AkiraJsonContext.Default.MachineSnapshot);
        var restored = JsonSerializer.Deserialize(json, AkiraJsonContext.Default.MachineSnapshot)!.DesktopMonitors!.Data!;
        Assert.Equal(2, restored.Length);
        Assert.Equal(-2560, restored[0].LogicalX);
        Assert.Equal(60000u, restored[0].RefreshRateNumerator);
        Assert.Equal(3840u, restored[0].ActivePixelWidth);
        Assert.Null(restored[1].DisplayId);
        Assert.Null(restored[1].RefreshRateHz);
        Assert.Null(restored[1].ActivePixelWidth);
        Assert.Equal(1920u, restored[1].ScreenWidth);

        var old = JsonSerializer.Deserialize("{\"screenWidth\":1280,\"screenHeight\":720}", AkiraJsonContext.Default.DesktopMonitorSnapshot)!;
        Assert.Equal(1280u, old.ScreenWidth);
        Assert.Null(old.IsActive);
        Assert.Null(old.ActivePixelWidth);
    }
}

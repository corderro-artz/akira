using System.Runtime.InteropServices;
using Vaporsoft.Akira.Windows;
using Xunit.Abstractions;

namespace Vaporsoft.Akira.Tests.Windows;

public class DisplayTopologyTests(ITestOutputHelper output)
{
    private static readonly DisplayConfig.Luid Adapter = new(123, 456);

    [Fact]
    public void Native_layout_agrees_with_the_win32_abi()
    {
        Assert.Equal(8, Marshal.SizeOf<DisplayConfig.Luid>());
        Assert.Equal(20, Marshal.SizeOf<DisplayConfig.Source>());
        Assert.Equal(48, Marshal.SizeOf<DisplayConfig.Target>());
        Assert.Equal(72, Marshal.SizeOf<DisplayConfig.Path>());
        Assert.Equal(64, Marshal.SizeOf<DisplayConfig.Mode>());
        Assert.Equal(48, Marshal.SizeOf<DisplayConfig.Signal>());
    }

    [Fact]
    public void Enumerates_targets_not_gpus_or_sources_and_preserves_precise_modes()
    {
        var modes = new[] { SourceMode(1, 2560, 1440, 0, 0), SignalMode(10, 3840, 2160, 60000, 1001), SourceMode(2, 1920, 1080, -1920, 0), SignalMode(20, 1920, 1080, 144, 1) };
        var paths = new[] { Path(1, 10, 0, 1), Path(2, 20, 2, 3), Path(1, 30, uint.MaxValue, uint.MaxValue, active: false), Path(2, 30, uint.MaxValue, uint.MaxValue, active: false) };
        var warnings = new List<string>();
        var displays = DisplayConfig.Project(paths, modes, false, (_, _) => "Twin", (_, _) => (3840u, 2160u), warnings);
        Assert.Empty(warnings);
        Assert.Equal(3, displays.Length);
        Assert.Equal(3, displays.Select(d => d.DisplayId).Distinct().Count());
        Assert.Single(displays.Select(d => d.AdapterId).Distinct());
        var first = displays[0];
        Assert.Equal((2560u, 1440u), (first.LogicalWidth, first.LogicalHeight));
        Assert.Equal((3840u, 2160u), (first.ActivePixelWidth, first.ActivePixelHeight));
        Assert.Equal(60000d / 1001, first.RefreshRateHz);
        Assert.True(first.IsPrimary);
        Assert.Equal(-1920, displays[1].LogicalX);
        Assert.Equal(144d, displays[1].RefreshRateHz);
        Assert.False(displays[2].IsActive);
        Assert.True(displays[2].IsConnected);
        Assert.Null(displays[2].SourceId);
        Assert.Null(displays[2].ActivePixelWidth);
        Assert.Null(displays[2].RefreshRateHz);

        var reordered = DisplayConfig.Project(paths.Reverse().ToArray(), modes, false, (_, _) => "Twin", (_, _) => (3840u, 2160u), []);
        Assert.Equal(displays.Select(d => d.DisplayId).Order(), reordered.Select(d => d.DisplayId).Order());
    }

    [Fact]
    public void Mirrors_share_a_source_but_keep_every_target_and_virtual_indices()
    {
        var modes = new[] { SourceMode(1, 1920, 1080, 0, 0), SignalMode(10, 1920, 1080, 60, 1), SignalMode(11, 2560, 1440, 120, 1) };
        var one = Path(1, 10, 0x00000003, 0x0001ffff);
        var two = Path(1, 11, 0x00000003, 0x0002ffff);
        one.Flags = two.Flags = 9;
        var displays = DisplayConfig.Project([one, two], modes, true, (_, _) => null, (_, _) => null, []);
        Assert.Equal(2, displays.Length);
        Assert.All(displays, d => Assert.True(d.IsMirrored));
        Assert.Equal(displays[0].SourceId, displays[1].SourceId);
        Assert.Equal(2560u, displays[1].ActivePixelWidth);
    }

    [Fact]
    public void Missing_modes_do_not_become_invented_resolution_or_virtual_refresh()
    {
        var path = Path(1, 10, uint.MaxValue, uint.MaxValue);
        path.Flags |= 0x10;
        path.Target.Refresh = new() { Numerator = 60, Denominator = 1 };
        var warnings = new List<string>();
        var result = Assert.Single(DisplayConfig.Project([path], [], false, (_, _) => null, (_, _) => null, warnings));
        Assert.NotEmpty(warnings);
        Assert.Null(result.LogicalWidth);
        Assert.Null(result.ActivePixelWidth);
        Assert.Null(result.RefreshRateHz);
    }

    [Fact]
    public async Task Default_collector_uses_real_display_topology_when_requested()
    {
        if (!OperatingSystem.IsWindows() || !int.TryParse(Environment.GetEnvironmentVariable("AKIRA_REQUIRE_NATIVE_DISPLAY"), out var expected))
            return;
        var snapshot = await new MachineSnapshotCollector(new() { Types = SnapshotTypes.DesktopMonitors | SnapshotTypes.VideoControllers }).CollectAsync();
        var result = Assert.IsType<SnapshotResult<DesktopMonitorSnapshot[]>>(snapshot.DesktopMonitors);
        Assert.True(result.Success, result.Error);
        Assert.Equal("QueryDisplayConfig", result.Source);
        var active = result.Data!.Where(d => d.IsActive == true).ToArray();
        output.WriteLine($"Native active displays={active.Length}, modes={active.Count(d => d.ActivePixelWidth > 0 && d.ActivePixelHeight > 0)}, primary={active.Count(d => d.IsPrimary == true)}, partial={result.IsPartial}");
        var linked = snapshot.VideoControllers?.Data?.Count(gpu => gpu.AdapterId != null && active.Any(d => d.AdapterId == gpu.AdapterId)) ?? 0;
        output.WriteLine($"Native GPU rows={snapshot.VideoControllers?.Data?.Length ?? 0}, verified adapter links={linked}");
        foreach (var monitor in active)
            output.WriteLine($"Active pixel mode={monitor.ActivePixelWidth}x{monitor.ActivePixelHeight}; desktop={monitor.LogicalWidth}x{monitor.LogicalHeight}; nominal Hz={monitor.RefreshRateHz}; primary={monitor.IsPrimary}");
        Assert.Equal(expected, active.Length);
        Assert.Equal(expected, active.Select(d => d.DisplayId).Distinct().Count());
        Assert.All(active, d =>
        {
            Assert.True(d.ActivePixelWidth > 0 && d.ActivePixelHeight > 0);
            Assert.True(d.RefreshRateHz > 0);
        });
    }

    private static DisplayConfig.Path Path(uint source, uint target, uint sourceIndex, uint targetIndex, bool active = true) => new()
    {
        Flags = active ? 1u : 0u,
        Source = new() { Adapter = Adapter, Id = source, ModeIndex = sourceIndex },
        Target = new() { Adapter = Adapter, Id = target, ModeIndex = targetIndex, Available = 1, Technology = 10, Rotation = 1 },
    };

    private static DisplayConfig.Mode SourceMode(uint id, uint width, uint height, int x, int y) => new()
    {
        Adapter = Adapter,
        Id = id,
        Type = 1,
        Source = new() { Width = width, Height = height, X = x, Y = y },
    };

    private static DisplayConfig.Mode SignalMode(uint id, uint width, uint height, uint n, uint d) => new()
    {
        Adapter = Adapter,
        Id = id,
        Type = 2,
        Target = new() { ActiveWidth = width, ActiveHeight = height, VerticalRate = new() { Numerator = n, Denominator = d } },
    };
}

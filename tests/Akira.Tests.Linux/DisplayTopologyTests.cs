using Vaporsoft.Akira.Linux;

namespace Vaporsoft.Akira.Tests.Linux;

public class DisplayTopologyTests
{
    [Fact]
    public async Task Current_modes_are_distinct_from_advertised_modes_and_adapters()
    {
        var system = new FakeLinuxSystem
        {
            { "/sys/class/drm/card0/device/vendor", "0x1002" },
            { "/sys/class/drm/card0-DP-1/status", "connected" },
            { "/sys/class/drm/card0-DP-1/enabled", "enabled" },
            { "/sys/class/drm/card0-DP-1/connector_id", "21" },
            { "/sys/class/drm/card0-DP-1/modes", "3840x2160\n1920x1080" },
            { "/sys/class/drm/card0-HDMI-A-1/status", "connected" },
            { "/sys/class/drm/card0-HDMI-A-1/enabled", "enabled" },
            { "/sys/class/drm/card0-HDMI-A-1/connector_id", "22" },
            { "/sys/class/drm/card0-HDMI-A-1/modes", "2560x1440" },
            { "/sys/class/drm/card0-HDMI-A-2/status", "connected" },
            { "/sys/class/drm/card0-HDMI-A-2/enabled", "disabled" },
            { "/sys/class/drm/card0-HDMI-A-2/modes", "1920x1080" },
            { "/sys/class/drm/card0-DP-4/status", "disconnected" },
        };
        system.DisplayModes[("card0", 21)] = new(1920, 1080, 60000, 1001, 4) { PreferredWidth = 3840, PreferredHeight = 2160 };
        system.DisplayModes[("card0", 22)] = new(2560, 1440, 144, 1, 5);
        var result = await new DesktopMonitorSnapshotProvider(system).GetSnapshotAsync();
        Assert.True(result.Success);
        Assert.False(result.IsPartial);
        Assert.Equal(3, result.Data!.Length);
        var first = result.Data.Single(x => x.Connector == "DP-1");
        Assert.Equal((1920u, 1080u), (first.ActivePixelWidth, first.ActivePixelHeight));
        Assert.Equal((3840u, 2160u), (first.PreferredPixelWidth, first.PreferredPixelHeight));
        Assert.Equal(60000d / 1001, first.RefreshRateHz);
        Assert.Null(first.IsPrimary);
        Assert.Null(first.LogicalX);
        var disabled = result.Data.Single(x => x.Connector == "HDMI-A-2");
        Assert.False(disabled.IsActive);
        Assert.Null(disabled.ActivePixelWidth);
        Assert.Null(disabled.PreferredPixelWidth);
        var card = Assert.Single((await new VideoControllerSnapshotProvider(system).GetSnapshotAsync()).Data!);
        Assert.Equal(first.AdapterId, card.AdapterId);
        Assert.Null(card.CurrentHorizontalResolution);

        // Access to the native primary card can be denied. Do not reuse the advertised mode.
        system.DisplayModes.Clear();
        var partial = await new DesktopMonitorSnapshotProvider(system).GetSnapshotAsync();
        Assert.True(partial.IsPartial);
        Assert.All(partial.Data!, monitor => Assert.Null(monitor.ActivePixelWidth));
        Assert.Equal(3, partial.Data!.Length);
    }

    [Fact]
    public async Task Missing_package_topology_is_not_fabricated()
    {
        var system = new FakeLinuxSystem { { "/proc/cpuinfo", "processor: 0\n\nprocessor: 1" } };
        var result = await new ProcessorSnapshotProvider(system).GetSnapshotAsync();
        Assert.True(result.Success);
        Assert.True(result.IsPartial);
        var group = Assert.Single(result.Data!);
        Assert.Null(group.PackageId);
        Assert.Null(group.NumberOfCores);
        Assert.Equal(2u, group.NumberOfLogicalProcessors);
        var computer = await new ComputerSystemSnapshotProvider(system).GetSnapshotAsync();
        Assert.Null(computer.Data!.NumberOfProcessors);
    }

    [Fact]
    public async Task Mounted_aliases_do_not_duplicate_capacity_or_hide_boot_evidence()
    {
        var system = new FakeLinuxSystem
        {
            { "/proc/self/mounts", "/dev/sda1 /a ext4 rw 0 0\n/dev/sda1 / ext4 rw 0 0\n/dev/sda1 /boot ext4 rw 0 0" },
            { "/sys/class/block/sda1/removable", "0" },
        };
        system.Spaces["/"] = new(100, 50);
        var result = await new VolumeSnapshotProvider(system).GetSnapshotAsync();
        Assert.True(result.Success, result.Error);
        var volume = Assert.Single(result.Data!);
        Assert.Equal(new[] { "/", "/a", "/boot" }, volume.MountPoints);
        Assert.Equal("/", volume.Name);
        Assert.True(volume.BootVolume);
        Assert.True(volume.SystemVolume);
        Assert.Equal(100uL, volume.Capacity);
    }

    [Fact]
    public void Refresh_uses_signal_totals_and_scan_flags()
    {
        var mode = new DrmMode.Mode { Clock = 148500, HTotal = 2200, VTotal = 1125 };
        Assert.Equal(((uint?)60, (uint?)1), DrmMode.Rate(mode));
        mode.Flags = 1 << 4;
        Assert.Equal(((uint?)120, (uint?)1), DrmMode.Rate(mode));
        mode.Clock = 0;
        Assert.Equal(((uint?)null, (uint?)null), DrmMode.Rate(mode));
    }
}

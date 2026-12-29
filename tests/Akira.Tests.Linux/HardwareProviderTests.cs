using System.Text;
using Vaporsoft.Akira.Linux;

namespace Vaporsoft.Akira.Tests.Linux;

public class HardwareProviderTests
{
    private static async Task<T> Read<T>(LinuxSnapshotProvider<T> provider)
    {
        var result = await provider.GetSnapshotAsync();
        Assert.True(result.Success, result.Error);
        Assert.Null(result.Warnings);
        return result.Data!;
    }

    [Fact]
    public async Task Firmware_values_are_mapped()
    {
        var system = new FakeLinuxSystem
        {
            { "/sys/class/dmi/id/bios_vendor", "LENOVO\n" },
            { "/sys/class/dmi/id/bios_version", "N2IET99W (1.77 )\n" },
            { "/sys/class/dmi/id/bios_date", "02/28/2024\n" },
            { "/sys/class/dmi/id/bios_release", "1.77\n" },
            { "/sys/class/dmi/id/product_serial", "PF123\n" },
            { "/sys/class/dmi/id/product_name", "20QF\n" },
            { "/sys/class/dmi/id/product_uuid", "0a1b\n" },
            { "/sys/class/dmi/id/sys_vendor", "LENOVO\n" },
            { "/sys/class/dmi/id/board_name", "20QFCTO\n" },
            { "/sys/class/dmi/id/board_vendor", "LENOVO\n" },
        };

        var bios = await Read(new BiosSnapshotProvider(system));
        var board = await Read(new BaseBoardSnapshotProvider(system));
        var product = await Read(new ComputerSystemProductSnapshotProvider(system));

        Assert.Equal("LENOVO", bios.Manufacturer);
        Assert.Equal("N2IET99W (1.77 )", bios.SmbiosBiosVersion);
        Assert.Equal(new DateOnly(2024, 2, 28), bios.ReleaseDate);
        Assert.Equal((byte)77, bios.SystemBiosMinorVersion);
        Assert.Equal("PF123", bios.SerialNumber);
        Assert.Equal("20QFCTO", board.Product);
        Assert.Equal("20QF", product.Name);
        Assert.Equal("0A1B", product.Uuid);
    }

    [Fact]
    public async Task Computer_system_combines_firmware_cpu_and_memory()
    {
        var system = new FakeLinuxSystem
        {
            { "/proc/sys/kernel/hostname", "web1\n" },
            { "/proc/sys/kernel/domainname", "(none)\n" },
            { "/proc/meminfo", "MemTotal:       16384 kB\nMemFree:  1 kB\n" },
            { "/proc/cpuinfo", "processor\t: 0\nphysical id\t: 0\nflags\t\t: fpu hypervisor\n\nprocessor\t: 1\nphysical id\t: 1\nflags\t\t: fpu\n" },
            { "/sys/class/dmi/id/chassis_type", "10\n" },
        };

        var computer = await Read(new ComputerSystemSnapshotProvider(system));

        Assert.Equal("web1", computer.Name);
        Assert.Null(computer.Domain);
        Assert.Equal(16384UL * 1024, computer.TotalPhysicalMemory);
        Assert.Equal(2U, computer.NumberOfProcessors);
        Assert.Equal(2U, computer.NumberOfLogicalProcessors);
        Assert.True(computer.HypervisorPresent);
        Assert.Equal(PCSystemType.Mobile, computer.PCSystemType);
    }

    /// <summary>ARM processors do not say whether they are virtual.</summary>
    [Fact]
    public async Task Hypervisor_is_unknown_on_arm()
    {
        var system = new FakeLinuxSystem { { "/proc/cpuinfo", "processor\t: 0\nFeatures\t: fp asimd\n" } };

        Assert.Null((await Read(new ComputerSystemSnapshotProvider(system))).HypervisorPresent);
    }

    [Fact]
    public async Task X86_processor_is_mapped()
    {
        const string Entry = """
            vendor_id	: AuthenticAMD
            cpu family	: 23
            model		: 113
            model name	: AMD Ryzen 9
            stepping	: 0
            cpu MHz		: 3500.019
            physical id	: 0
            cpu cores	: 1
            flags		: fpu svm npt
            """;
        var system = new FakeLinuxSystem
        {
            { "/proc/cpuinfo", $"processor\t: 0\n{Entry}\n\nprocessor\t: 1\n{Entry}\n".ReplaceLineEndings("\n") },
            { "/sys/devices/system/cpu/cpu0/cpufreq/cpuinfo_max_freq", "4761230" },
            { "/sys/devices/system/cpu/cpu0/cache/index2/level", "2" },
            { "/sys/devices/system/cpu/cpu0/cache/index2/size", "512K" },
            { "/sys/devices/system/cpu/cpu0/cache/index2/shared_cpu_list", "0-1" },
            { "/sys/devices/system/cpu/cpu1/cache/index2/level", "2" },
            { "/sys/devices/system/cpu/cpu1/cache/index2/size", "512K" },
            { "/sys/devices/system/cpu/cpu1/cache/index2/shared_cpu_list", "0-1" },
        };

        var cpu = Assert.Single(await Read(new ProcessorSnapshotProvider(system)));

        Assert.Equal("AMD Ryzen 9", cpu.Name);
        Assert.Equal(1U, cpu.NumberOfCores);
        Assert.Equal(2U, cpu.NumberOfLogicalProcessors);
        Assert.Equal(3500U, cpu.CurrentClockSpeed);
        Assert.Equal(4761U, cpu.MaxClockSpeed);
        Assert.Equal(512UL * 1024, cpu.L2CacheSize);
        Assert.Null(cpu.L3CacheSize);
        Assert.True(cpu.VMMonitorModeExtensions);
        Assert.True(cpu.SecondLevelAddressTranslationExtensions);
    }

    [Fact]
    public async Task Arm_processor_is_mapped()
    {
        var system = new FakeLinuxSystem
        {
            { "/proc/cpuinfo", "processor\t: 0\nFeatures\t: fp asimd\nCPU implementer\t: 0x41\nCPU part\t: 0xd08\n\n" +
                "processor\t: 1\nFeatures\t: fp asimd\nCPU implementer\t: 0x41\nCPU part\t: 0xd08\n\nModel\t\t: Raspberry Pi 4\n" },
            { "/sys/devices/system/cpu/cpu0/topology/core_id", "0" },
            { "/sys/devices/system/cpu/cpu1/topology/core_id", "1" },
            { "/sys/devices/system/cpu/cpu0/topology/physical_package_id", "0" },
            { "/sys/devices/system/cpu/cpu1/topology/physical_package_id", "0" },
        };

        var cpu = Assert.Single(await Read(new ProcessorSnapshotProvider(system)));

        Assert.Equal(2U, cpu.NumberOfCores);
        Assert.Equal("0x41", cpu.Manufacturer);
        Assert.Null(cpu.VMMonitorModeExtensions);
    }

    [Fact]
    public async Task Memory_modules_are_read_from_the_firmware_table()
    {
        var module = new byte[0x28];
        module[0] = 17;
        module[1] = 0x28;
        BitConverter.GetBytes((ushort)64).CopyTo(module, 0x08);
        BitConverter.GetBytes((ushort)0x7FFF).CopyTo(module, 0x0C); // Size is in the extended field.
        module[0x0E] = 9; // DIMM
        module[0x10] = 1;
        module[0x12] = 26; // DDR4
        BitConverter.GetBytes((ushort)3200).CopyTo(module, 0x15);
        module[0x17] = 2;
        BitConverter.GetBytes(32768U).CopyTo(module, 0x1C);
        var empty = new byte[0x28];
        empty[0] = 17;
        empty[1] = 0x28;
        byte[] table =
        [
            0, 4, 0, 0, .. "BIOS\0\0"u8,
            .. empty, 0, 0,
            .. module, .. "DIMM_A1\0Kingston\0\0"u8,
            127, 4, 0, 0, 0, 0,
        ];
        var system = new FakeLinuxSystem { { "/sys/firmware/dmi/tables/DMI", table } };

        var memory = Assert.Single(await Read(new PhysicalMemorySnapshotProvider(system)));

        Assert.Equal(32UL << 30, memory.Capacity);
        Assert.Equal("DIMM_A1", memory.DeviceLocator);
        Assert.Equal("Kingston", memory.Manufacturer);
        Assert.Equal(MemoryFormFactor.Dimm, memory.FormFactor);
        Assert.Equal(SmbiosMemoryType.Ddr4, memory.SmbiosMemoryType);
        Assert.Equal(3200U, memory.Speed);
        Assert.Equal((ushort)64, memory.TotalWidth);
        Assert.Null(memory.SerialNumber);
    }

    [Theory]
    [InlineData(new byte[] { 17 })]
    [InlineData(new byte[] { 17, 40, 0, 0, 1 })]
    [InlineData(new byte[] { 17, 0, 0, 0, 0, 0 })]
    [InlineData(new byte[] { 1, 4, 0, 0, 65 })]
    public async Task Truncated_firmware_table_does_not_fail(byte[] table)
    {
        var system = new FakeLinuxSystem { { "/sys/firmware/dmi/tables/DMI", table } };

        Assert.Empty(await Read(new PhysicalMemorySnapshotProvider(system)));
    }

    [Fact]
    public async Task Discharging_battery_is_mapped()
    {
        var system = new FakeLinuxSystem
        {
            { "/sys/class/power_supply/AC/type", "Mains" },
            { "/sys/class/power_supply/mouse/type", "Battery" },
            { "/sys/class/power_supply/mouse/scope", "Device" },
            { "/sys/class/power_supply/BAT0/type", "Battery" },
            { "/sys/class/power_supply/BAT0/status", "Discharging" },
            { "/sys/class/power_supply/BAT0/technology", "Li-ion" },
            { "/sys/class/power_supply/BAT0/capacity", "50" },
            { "/sys/class/power_supply/BAT0/voltage_min_design", "11520000" },
            { "/sys/class/power_supply/BAT0/energy_full_design", "57020000" },
            { "/sys/class/power_supply/BAT0/energy_full", "50000000" },
            { "/sys/class/power_supply/BAT0/energy_now", "25000000" },
            { "/sys/class/power_supply/BAT0/power_now", "10000000" },
        };

        var battery = Assert.Single(await Read(new BatterySnapshotProvider(system)));

        Assert.Equal("BAT0", battery.DeviceId);
        Assert.Equal(BatteryStatus.Discharging, battery.BatteryStatus);
        Assert.Equal(BatteryChemistry.LithiumIon, battery.Chemistry);
        Assert.Equal(57020U, battery.DesignCapacity);
        Assert.Equal(50000U, battery.FullChargeCapacity);
        Assert.Equal(11520UL, battery.DesignVoltage);
        Assert.Equal(150U, battery.EstimatedRunTime);
        Assert.Null(battery.TimeToFullCharge);
    }

    [Fact]
    public async Task Battery_reporting_charge_is_converted_to_energy()
    {
        var system = new FakeLinuxSystem
        {
            { "/sys/class/power_supply/BAT0/type", "Battery" },
            { "/sys/class/power_supply/BAT0/status", "Charging" },
            { "/sys/class/power_supply/BAT0/voltage_min_design", "10000000" },
            { "/sys/class/power_supply/BAT0/voltage_now", "10000000" },
            { "/sys/class/power_supply/BAT0/current_now", "1000000" },
            { "/sys/class/power_supply/BAT0/charge_full", "4000000" },
            { "/sys/class/power_supply/BAT0/charge_now", "3000000" },
        };

        var battery = Assert.Single(await Read(new BatterySnapshotProvider(system)));

        Assert.Equal(40000U, battery.FullChargeCapacity);
        Assert.Equal(60U, battery.TimeToFullCharge);
    }

    [Fact]
    public async Task Fans_are_mapped()
    {
        var system = new FakeLinuxSystem
        {
            { "/sys/class/hwmon/hwmon0/name", "nct6775" },
            { "/sys/class/hwmon/hwmon0/fan1_input", "900" },
            { "/sys/class/hwmon/hwmon0/pwm1", "128" },
            { "/sys/class/hwmon/hwmon0/fan2_input", "0" },
            { "/sys/class/hwmon/hwmon0/fan2_label", "Pump" },
        };

        var fans = await Read(new FanSnapshotProvider(system));

        Assert.Equal(["nct6775 fan1", "Pump"], fans.Select(f => f.Name));
        Assert.Equal([true, false], fans.Select(f => f.VariableSpeed));
    }

    [Fact]
    public async Task Thermal_zone_uses_tenths_of_kelvin()
    {
        var system = new FakeLinuxSystem
        {
            { "/sys/class/thermal/cooling_device0/type", "Fan" },
            { "/sys/class/thermal/thermal_zone0/type", "x86_pkg_temp" },
            { "/sys/class/thermal/thermal_zone0/temp", "45000" },
            { "/sys/class/thermal/thermal_zone0/mode", "enabled" },
            { "/sys/class/thermal/thermal_zone0/trip_point_0_type", "critical" },
            { "/sys/class/thermal/thermal_zone0/trip_point_0_temp", "100000" },
            { "/sys/class/thermal/thermal_zone0/trip_point_1_type", "active" },
            { "/sys/class/thermal/thermal_zone0/trip_point_1_temp", "70000" },
            { "/sys/class/thermal/thermal_zone0/trip_point_2_type", "passive" },
            { "/sys/class/thermal/thermal_zone0/trip_point_2_temp", "-274000" },
        };

        var zone = Assert.Single(await Read(new ThermalZoneSnapshotProvider(system)));

        Assert.Equal(3181U, zone.CurrentTemperature);
        Assert.Equal(3731U, zone.CriticalTripPoint);
        Assert.Equal([3431U], zone.ActiveTripPoint!);
        Assert.Null(zone.PassiveTripPoint);
        Assert.True(zone.Active);
    }

    [Fact]
    public async Task Graphics_card_and_monitor_are_mapped()
    {
        var edid = new byte[128];
        (edid[8], edid[9]) = (0x10, 0xAC); // DEL
        edid[75] = 0xFC;
        Encoding.ASCII.GetBytes("DELL U2720Q\n ").CopyTo(edid, 77);
        var system = new FakeLinuxSystem
        {
            { "/sys/class/drm/version", "drm 1.1.0" },
            { "/sys/class/drm/card0/device/vendor", "0x1002" },
            { "/sys/class/drm/card0/device/device", "0x73bf" },
            { "/sys/class/drm/card0/device/mem_info_vram_total", "17163091968" },
            { "/sys/class/drm/card0-DP-1/status", "connected" },
            { "/sys/class/drm/card0-DP-1/enabled", "enabled" },
            { "/sys/class/drm/card0-DP-1/connector_id", "81" },
            { "/sys/class/drm/card0-DP-1/modes", "3840x2160\n1920x1080\n" },
            { "/sys/class/drm/card0-DP-1/edid", edid },
            { "/sys/class/drm/card0-DP-2/status", "disconnected" },
            { "/usr/share/misc/pci.ids", "# comment\n1001  Other\n\t73bf  Wrong\n1002  AMD/ATI\n\t73bf  Navi 21\n\t\t1002 0e3a  Sub\n1003  Next\n" },
        }
        .Link("/sys/class/drm/card0/device/driver", "../../../bus/pci/drivers/amdgpu")
        .Link("/sys/class/drm/card0/device", "../../../0000:0b:00.0");

        system.DisplayModes[("card0", 81)] = new(3840, 2160, 60, 1, 6) { PreferredWidth = 3840, PreferredHeight = 2160 };
        var card = Assert.Single(await Read(new VideoControllerSnapshotProvider(system)));
        // The names are kept, because the file is large and does not change.
        system.Add("/usr/share/misc/pci.ids", "");
        Assert.Equal("Navi 21", Assert.Single(await Read(new VideoControllerSnapshotProvider(system))).Name);
        var monitor = Assert.Single(await Read(new DesktopMonitorSnapshotProvider(system)));

        Assert.Equal("Navi 21", card.Name);
        Assert.Equal("AMD/ATI", card.AdapterCompatibility);
        Assert.Equal("amdgpu", card.InstalledDisplayDrivers);
        Assert.Equal("0000:0b:00.0", card.PnpDeviceId);
        Assert.Equal(17163091968UL, card.AdapterRam);
        Assert.Equal(3840U, card.CurrentHorizontalResolution);
        Assert.Equal("DELL U2720Q", monitor.Name);
        Assert.Equal("DEL", monitor.MonitorManufacturer);
        Assert.Equal(2160U, monitor.ScreenHeight);
    }

    [Fact]
    public async Task Sound_cards_are_mapped()
    {
        var system = new FakeLinuxSystem
        {
            { "/proc/asound/cards", " 0 [PCH            ]: HDA-Intel - HDA Intel PCH\n                      HDA Intel PCH at 0xf7 irq 31\n" },
        };

        var card = Assert.Single(await Read(new SoundDeviceSnapshotProvider(system)));

        Assert.Equal("card0", card.DeviceId);
        Assert.Equal("HDA Intel PCH", card.Name);
    }
}

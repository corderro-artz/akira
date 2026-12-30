using Vaporsoft.Akira.MacOS;

namespace Vaporsoft.Akira.Tests.MacOS;

/// <summary>Providers that read hardware. Most values were recorded on real machines.</summary>
public class HardwareProviderTests
{
    private static readonly RegistryEntry IntelMac = new("Macmini6,2", "IOPlatformExpertDevice", new Dictionary<string, object?>
    {
        ["model"] = "Macmini6,2\0"u8.ToArray(),
        ["manufacturer"] = "Apple Inc.\0"u8.ToArray(),
        ["version"] = "1.0\0"u8.ToArray(),
        ["board-id"] = "Mac-F65AE981FFA204ED\0"u8.ToArray(),
        ["IOPlatformSerialNumber"] = "C02TEST00001",
        ["IOPlatformUUID"] = "4203018E-580F-C1B5-9525-B745CECA79EB",
    });

    private static readonly RegistryEntry AppleMac = new("J274AP", "IOPlatformExpertDevice", new Dictionary<string, object?>
    {
        ["model"] = "Macmini9,1\0"u8.ToArray(),
        ["manufacturer"] = "Apple Inc.\0"u8.ToArray(),
        ["IOPlatformSerialNumber"] = "C02TEST00002",
    });

    [Fact]
    public async Task Product_comes_from_the_platform_device()
    {
        var product = await Data(new ComputerSystemProductSnapshotProvider(WithPlatform(IntelMac)));

        Assert.Equal("Macmini6,2", product.Name);
        Assert.Equal("Apple Inc.", product.Vendor);
        Assert.Equal("1.0", product.Version);
        Assert.Equal("C02TEST00001", product.IdentifyingNumber);
        Assert.Equal("4203018E-580F-C1B5-9525-B745CECA79EB", product.Uuid);
    }

    [Fact]
    public async Task Apple_silicon_adds_the_name_the_product_is_sold_as()
    {
        var system = WithPlatform(AppleMac);
        system.RegistryPaths["IODeviceTree:/product"] = Entry("product", new() { ["product-name"] = "Mac mini (M1, 2020)\0"u8.ToArray() });

        Assert.Equal("Mac mini (M1, 2020)", (await Data(new ComputerSystemProductSnapshotProvider(system))).Description);
    }

    [Fact]
    public async Task Firmware_of_an_Intel_Mac_comes_from_its_rom()
    {
        var system = WithPlatform(IntelMac);
        system.RegistryPaths["IODeviceTree:/rom"] = Entry("rom", new()
        {
            ["vendor"] = "Apple Inc.\0"u8.ToArray(),
            ["version"] = "429.0.0.0.0\0"u8.ToArray(),
            ["release-date"] = "03/18/2022\0"u8.ToArray(),
        });

        var bios = await Data(new BiosSnapshotProvider(system));

        Assert.Equal("Apple Inc.", bios.Manufacturer);
        Assert.Equal("429.0.0.0.0", bios.SmbiosBiosVersion);
        Assert.Equal(new DateOnly(2022, 3, 18), bios.ReleaseDate);
        Assert.Equal("C02TEST00001", bios.SerialNumber);
        Assert.True(bios.SmbiosPresent);
    }

    [Fact]
    public async Task Firmware_of_an_Apple_silicon_Mac_comes_from_the_boot_loader()
    {
        var system = WithPlatform(AppleMac);
        system.RegistryPaths["IODeviceTree:/chosen"] = Entry("chosen", new()
        {
            ["system-firmware-version"] = "mBoot-20457.41.3\0"u8.ToArray(),
        });

        var bios = await Data(new BiosSnapshotProvider(system));

        Assert.Equal("mBoot-20457.41.3", bios.Version);
        Assert.Equal("Apple Inc.", bios.Manufacturer);
        Assert.False(bios.SmbiosPresent);
    }

    [Fact]
    public async Task Board_is_named_by_its_id_or_else_by_the_kernel()
    {
        var apple = WithPlatform(AppleMac);
        apple.Kernel["hw.target"] = "J274AP";

        Assert.Equal("Mac-F65AE981FFA204ED", (await Data(new BaseBoardSnapshotProvider(WithPlatform(IntelMac)))).Product);
        Assert.Equal("J274AP", (await Data(new BaseBoardSnapshotProvider(apple))).Product);
    }

    [Fact]
    public async Task Intel_processor_is_mapped()
    {
        var system = new FakeMacOSSystem
        {
            Kernel = new()
            {
                ["machdep.cpu.brand_string"] = "Intel(R) Core(TM) i7-8700B CPU @ 3.20GHz",
                ["machdep.cpu.vendor"] = "GenuineIntel",
                ["machdep.cpu.family"] = 6,
                ["machdep.cpu.model"] = 158,
                ["machdep.cpu.stepping"] = 10,
                ["machdep.cpu.features"] = "FPU VME VMX SSE",
                ["hw.packages"] = 1,
                ["hw.physicalcpu"] = 6,
                ["hw.logicalcpu"] = 12,
                ["hw.cpufrequency_max"] = 3_190_000_000L,
                ["hw.nperflevels"] = 1,
                ["hw.perflevel0.logicalcpu"] = 12,
                ["hw.perflevel0.l2cachesize"] = 262_144,
                ["hw.perflevel0.cpusperl2"] = 2,
                ["hw.perflevel0.l3cachesize"] = 12_582_912,
                ["hw.perflevel0.cpusperl3"] = 12,
            },
        };

        var processor = Assert.Single(await Data(new ProcessorSnapshotProvider(system)));

        Assert.Equal("Intel(R) Core(TM) i7-8700B CPU @ 3.20GHz", processor.Name);
        Assert.Equal("GenuineIntel", processor.Manufacturer);
        Assert.Equal("Family 6 Model 158 Stepping 10", processor.Description);
        Assert.Equal((6u, 12u), (processor.NumberOfCores, processor.NumberOfLogicalProcessors));
        Assert.Equal(3190u, processor.MaxClockSpeed);
        Assert.Equal((1536UL * 1024, 12288UL * 1024), (processor.L2CacheSize, processor.L3CacheSize));
        Assert.True(processor.VMMonitorModeExtensions);
    }

    [Fact]
    public async Task Apple_processor_adds_up_the_caches_of_both_kinds_of_core()
    {
        var system = new FakeMacOSSystem
        {
            Kernel = new()
            {
                ["machdep.cpu.brand_string"] = "Apple M1",
                ["hw.packages"] = 1,
                ["hw.physicalcpu"] = 8,
                ["hw.logicalcpu"] = 8,
                ["hw.nperflevels"] = 2,
                ["hw.perflevel0.logicalcpu"] = 4,
                ["hw.perflevel0.l2cachesize"] = 12_582_912,
                ["hw.perflevel0.cpusperl2"] = 4,
                ["hw.perflevel1.logicalcpu"] = 4,
                ["hw.perflevel1.l2cachesize"] = 4_194_304,
                ["hw.perflevel1.cpusperl2"] = 4,
            },
        };

        var processor = Assert.Single(await Data(new ProcessorSnapshotProvider(system)));

        Assert.Equal("Apple", processor.Manufacturer);
        Assert.Equal(16384UL * 1024, processor.L2CacheSize);
        Assert.Null(processor.L3CacheSize);
        Assert.Null(processor.MaxClockSpeed);
        Assert.Null(processor.VMMonitorModeExtensions);
    }

    [Fact]
    public async Task Memory_modules_come_from_the_firmware_table()
    {
        var module = new byte[0x15 + 2];
        (module[0], module[1]) = (17, (byte)module.Length);
        BitConverter.GetBytes((ushort)8192).CopyTo(module, 0x0C);
        BitConverter.GetBytes((ushort)2667).CopyTo(module, 0x15);
        var system = new FakeMacOSSystem
        {
            Registry = new() { ["AppleSMBIOS"] = [Entry("AppleSMBIOS", new() { ["SMBIOS"] = (byte[])[.. module, 0, 0] })] },
        };

        var memory = Assert.Single(await Data(new PhysicalMemorySnapshotProvider(system)));

        Assert.Equal(8UL << 30, memory.Capacity);
        Assert.Equal(2667u, memory.Speed);
    }

    [Fact]
    public async Task Memory_modules_are_unsupported_without_a_firmware_table()
    {
        var result = await new PhysicalMemorySnapshotProvider(new FakeMacOSSystem()).GetSnapshotAsync();

        Assert.False(result.Success);
        Assert.False(result.IsSupported);
    }

    [Fact]
    public async Task Disks_and_partitions_leave_out_the_volumes_inside_them()
    {
        var system = new FakeMacOSSystem { Registry = new() { ["IOMedia"] = Media() } };

        var disk = Assert.Single(await Data(new DiskDriveSnapshotProvider(system)));
        var partitions = await Data(new DiskPartitionSnapshotProvider(system));

        Assert.Equal("/dev/disk0", disk.DeviceId);
        Assert.Equal("APPLE SSD AP0512", disk.Model);
        Assert.Equal("619A-D918-2AA3", disk.SerialNumber);
        Assert.Equal("209", disk.FirmwareRevision);
        Assert.Equal("SATA", disk.InterfaceType);
        Assert.Equal("Fixed hard disk media", disk.MediaType);
        Assert.Equal(348_966_092_800UL, disk.Size);
        Assert.Equal(512u, disk.BytesPerSector);
        Assert.Equal(2u, disk.Partitions);
        Assert.Equal(["/dev/disk0s1", "/dev/disk0s2"], partitions.Select(p => p.DeviceId));
        Assert.Equal([true, false], partitions.Select(p => p.BootPartition));
        Assert.Equal([0u, 1u], partitions.Select(p => p.Index));
        Assert.All(partitions, p => Assert.Equal(0u, p.DiskIndex));
        Assert.Equal(20480UL, partitions[0].StartingOffset);
        Assert.Equal(209_715_200UL, partitions[0].Size);
    }

    [Fact]
    public async Task Volumes_are_the_mounted_ones_and_the_others_in_the_registry()
    {
        var system = new FakeMacOSSystem
        {
            Registry = new() { ["IOMedia"] = Media() },
            Mounts =
            [
                // The system runs from a snapshot (s1) of its volume (disk1s5).
                new("/dev/disk1s5s1", "/", "apfs")
                {
                    ReadOnly = true, BlockSize = 4096, Total = 1000, Free = 300, VolumeName = "Macintosh HD", VolumeId = "AAAA",
                },
                new("/dev/disk1s4", "/System/Volumes/VM", "apfs") { Hidden = true, Total = 1000, Free = 300, VolumeName = "VM" },
                new("devfs", "/dev", "devfs") { Hidden = true },
                new("//me@server/share", "/Volumes/share", "smbfs") { Local = false, Total = 50, Free = 5 },
            ],
        };

        var volumes = await Data(new VolumeSnapshotProvider(system));
        var disks = await Data(new LogicalDiskSnapshotProvider(system));

        Assert.Equal(["/dev/disk1s3", "/dev/disk1s4", "/dev/disk1s5s1"], volumes.Select(v => v.DeviceId));
        Assert.Equal(["Recovery", "VM", "Macintosh HD"], volumes.Select(v => v.Label));
        Assert.Equal([false, false, true], volumes.Select(v => v.BootVolume));
        Assert.Equal([false, true, false], volumes.Select(v => v.PageFilePresent));
        Assert.Equal(StorageAccess.Readable, volumes[2].Access);

        Assert.Equal(["/", "/Volumes/share"], disks.Select(d => d.DeviceId));
        Assert.Equal([DriveType.Fixed, DriveType.Network], disks.Select(d => d.DriveType));
        Assert.Equal((1000UL, 300UL), (disks[0].Size, disks[0].FreeSpace));
        Assert.Equal("Macintosh HD", disks[0].VolumeName);
        // The user name is not part of the address.
        Assert.Equal("//server/share", disks[1].ProviderName);
    }

    [Theory]
    // Intel reports the charge in milliampere-hours, Apple silicon in percent.
    [InlineData(2500, 5000, false, 1, 50)]
    [InlineData(80, 100, true, 6, 80)]
    public async Task Battery_is_mapped(int current, int full, bool charging, int status, int percent)
    {
        var system = new FakeMacOSSystem
        {
            Registry = new()
            {
                ["AppleSmartBattery"] =
                [
                    Entry("AppleSmartBattery", new()
                    {
                        ["BatteryInstalled"] = true,
                        ["CurrentCapacity"] = (long)current,
                        ["MaxCapacity"] = (long)full,
                        ["IsCharging"] = charging,
                        ["ExternalConnected"] = charging,
                        ["FullyCharged"] = false,
                        ["AvgTimeToEmpty"] = charging ? 65535L : 190L,
                        ["AvgTimeToFull"] = charging ? 45L : 65535L,
                        ["DeviceName"] = "bq20z451",
                    }),
                ],
            },
        };

        var battery = Assert.Single(await Data(new BatterySnapshotProvider(system)));

        Assert.Equal((BatteryStatus)status, battery.BatteryStatus);
        Assert.Equal((ushort)percent, battery.EstimatedChargeRemaining);
        Assert.Equal(charging ? null : 190u, battery.EstimatedRunTime);
        Assert.Equal(charging ? 45u : null, battery.TimeToFullCharge);
        Assert.Equal("bq20z451", battery.Name);
    }

    [Fact]
    public async Task Fans_and_temperatures_come_from_the_sensors()
    {
        var system = new FakeMacOSSystem
        {
            Sensors = new()
            {
                ["FNum"] = 1,
                ["F0Ac"] = 1800,
                ["F0Mn"] = 1700,
                ["F0Mx"] = 4400,
                ["F0Tg"] = 1750,
                ["TC0P"] = 45.5,
                ["TC0X"] = 0,
                ["TaLP"] = -5,
            },
        };

        var fan = Assert.Single(await Data(new FanSnapshotProvider(system)));
        var zone = Assert.Single(await Data(new ThermalZoneSnapshotProvider(system)));

        Assert.Equal((1750UL, true), (fan.DesiredSpeed, fan.VariableSpeed));
        Assert.Equal(("TC0P", 3186u), (zone.InstanceName, zone.CurrentTemperature));
    }

    [Fact]
    public async Task Fans_are_unsupported_without_sensors() =>
        Assert.False((await new FanSnapshotProvider(new FakeMacOSSystem()).GetSnapshotAsync()).IsSupported);

    [Fact]
    public async Task Graphics_card_takes_its_name_from_the_device_it_drives()
    {
        var display = Entry("display", new()
        {
            ["model"] = "Intel UHD Graphics 630\0"u8.ToArray(),
            ["vendor-id"] = (byte[])[0x86, 0x80, 0, 0],
        });
        var system = new FakeMacOSSystem
        {
            Registry = new()
            {
                ["IOAccelerator"] =
                [
                    new("IntelAccelerator", "IntelAccelerator", new Dictionary<string, object?>
                    {
                        ["VRAM,totalMB"] = 8192L,
                        ["CFBundleIdentifier"] = "com.apple.driver.AppleIntelCFLGraphics",
                    }, display),
                ],
            },
            Displays = [new(1, 0, 0, 3840, 2160, 60, false, true)],
        };

        var card = Assert.Single(await Data(new VideoControllerSnapshotProvider(system)));

        Assert.Equal("Intel UHD Graphics 630", card.Name);
        Assert.Equal("Intel", card.AdapterCompatibility);
        Assert.Equal(8192ul << 20, card.AdapterRam);
        Assert.Equal((3840u, 2160u, 60u), (card.CurrentHorizontalResolution, card.CurrentVerticalResolution, card.CurrentRefreshRate));
    }

    [Fact]
    public async Task Displays_find_their_name_in_the_registry()
    {
        // 0x10AC stands for the letters DEL.
        var product = new Dictionary<string, object?>
        {
            ["LegacyManufacturerID"] = 0x10ACL,
            ["ProductID"] = 41_144L,
            ["ProductName"] = "DELL U2720Q",
        };
        var system = new FakeMacOSSystem
        {
            Registry = new()
            {
                ["IOMobileFramebuffer"] =
                [
                    Entry("disp0", new() { ["DisplayAttributes"] = new Dictionary<string, object?> { ["ProductAttributes"] = product } }),
                ],
            },
            Displays = [new(2, 0x10AC, 41_144, 3840, 2160, 60, false, true) { Active = true, X = 0, Y = 0, LogicalWidth = 1920, LogicalHeight = 1080 }, new(1, 0x610, 7, 2560, 1600, 0, true, false) { Active = true, X = -1280, Y = 0, LogicalWidth = 1280, LogicalHeight = 800 }],
        };

        var monitors = await Data(new DesktopMonitorSnapshotProvider(system));

        Assert.Equal(["DELL U2720Q", "Built-in display"], monitors.Select(m => m.Name));
        Assert.Equal(["DEL", "APP"], monitors.Select(m => m.MonitorManufacturer));
        Assert.Equal((3840u, 2160u), (monitors[0].ScreenWidth, monitors[0].ScreenHeight));
        Assert.Equal((3840u, 2160u), (monitors[0].ActivePixelWidth, monitors[0].ActivePixelHeight));
        Assert.Equal((1920u, 1080u), (monitors[0].LogicalWidth, monitors[0].LogicalHeight));
        Assert.Equal(60d, monitors[0].RefreshRateHz);
        Assert.True(monitors[0].IsPrimary);
        Assert.Equal(-1280, monitors[1].LogicalX);
        Assert.Null(monitors[1].RefreshRateHz);
        Assert.All(monitors, d => Assert.Null(d.AdapterId));
    }

    [Fact]
    public async Task Sound_devices_are_mapped()
    {
        var system = new FakeMacOSSystem { AudioDevices = [new("BuiltInSpeaker", "MacBook Pro Speakers", "Apple Inc.")] };

        var device = Assert.Single(await Data(new SoundDeviceSnapshotProvider(system)));

        Assert.Equal(("BuiltInSpeaker", "MacBook Pro Speakers", "Apple Inc."), (device.DeviceId, device.Name, device.Manufacturer));
    }

    internal static FakeMacOSSystem WithPlatform(RegistryEntry platform) =>
        new() { Registry = new() { ["IOPlatformExpertDevice"] = [platform] } };

    internal static async Task<T> Data<T>(ISnapshotProvider<T> provider)
    {
        var result = await provider.GetSnapshotAsync();
        Assert.True(result.Success, result.Error);
        return result.Data!;
    }

    private static RegistryEntry Entry(string name, Dictionary<string, object?> properties, RegistryEntry? parent = null) =>
        new(name, name, properties, parent);

    // One disk with an EFI partition and an APFS container, which macOS presents as a second disk.
    private static RegistryEntry[] Media()
    {
        var device = Entry("IOBlockStorageDevice", new()
        {
            ["Protocol Characteristics"] = new Dictionary<string, object?>
            {
                ["Physical Interconnect"] = "SATA",
                ["Physical Interconnect Location"] = "Internal",
            },
            ["Device Characteristics"] = new Dictionary<string, object?>
            {
                ["Product Name"] = "APPLE SSD AP0512                        ",
                ["Serial Number"] = "619A-D918-2AA3      ",
                ["Product Revision Level"] = "209     ",
            },
        });
        var disk = Item("disk0", 348_966_092_800, true, device);
        var scheme = Entry("IOGUIDPartitionScheme", [], disk);
        var efi = Item("disk0s1", 209_715_200, false, scheme, ("Partition ID", 1L), ("Base", 20480L),
            ("Content", "C12A7328-F81F-11D2-BA4B-00A0C93EC93B"));
        var container = Item("disk0s2", 348_622_118_912, false, scheme, ("Partition ID", 2L), ("Base", 209_735_680L),
            ("Content", "7C3457EF-0000-11AA-AA11-00306543ECAC"));
        var synthesized = Item("disk1", 348_622_118_912, true, container);
        var system = Volume("disk1s5", "Macintosh HD");
        return
        [
            disk, container, efi, synthesized, Volume("disk1s3", "Recovery"), Volume("disk1s4", "VM"), system,
            new("com.apple.os.update-1", "AppleAPFSSnapshot", Item("disk1s5s1", 348_622_118_912, false, null).Properties, system),
        ];

        RegistryEntry Volume(string name, string label) => new(label, "AppleAPFSVolume",
            Item(name, 348_622_118_912, false, null, ("FullName", label), ("UUID", label + "-id")).Properties, synthesized);

        static RegistryEntry Item(
            string name, long size, bool whole, RegistryEntry? parent, params (string Key, object? Value)[] more)
        {
            var properties = new Dictionary<string, object?>
            {
                ["BSD Name"] = name,
                ["Size"] = size,
                ["Whole"] = whole,
                ["Removable"] = false,
                ["Preferred Block Size"] = 512L,
            };
            foreach (var (key, value) in more)
                properties[key] = value;
            return new(name, "IOMedia", properties, parent);
        }
    }

    /// <summary>Everything is below the machine in the registry, and that has a model too.</summary>
    [Fact]
    public async Task Video_controller_is_not_named_after_the_machine()
    {
        var machine = Entry("Mac", new() { ["model"] = "VirtualMac2,1" }) with { ClassName = "IOPlatformExpertDevice" };
        var system = new FakeMacOSSystem
        {
            Registry = new() { ["IOAccelerator"] = [Entry("AppleParavirtGPU", []) with { Parent = machine }] },
        };

        Assert.Equal("AppleParavirtGPU", Assert.Single(await Data(new VideoControllerSnapshotProvider(system))).Name);
    }
}

using System.Net;
using Vaporsoft.Akira.Linux;

namespace Vaporsoft.Akira.Tests.Linux;

public class SystemProviderTests
{
    private static async Task<T> Read<T>(LinuxSnapshotProvider<T> provider)
    {
        var result = await provider.GetSnapshotAsync();
        Assert.True(result.Success, result.Error);
        return result.Data!;
    }

    [Fact]
    public async Task Operating_system_is_mapped()
    {
        var system = new FakeLinuxSystem
        {
            { "/etc/os-release", "NAME=\"Ubuntu\"\nPRETTY_NAME=\"Ubuntu 24.04.4 LTS\"\nVERSION_ID=\"24.04\"\n" },
            { "/proc/sys/kernel/osrelease", "6.8.0-generic\n" },
            { "/proc/stat", "cpu  1 2 3\nbtime 1767528000\n" },
            { "/proc/meminfo", "MemTotal: 1000 kB\nMemAvailable: 400 kB\nSwapTotal: 200 kB\nSwapFree: 150 kB\n" },
            { "/proc/1/stat", "" },
            { "/proc/42/stat", "" },
            { "/etc/default/locale", "LANG=en_US.UTF-8\n" },
        };

        var os = await Read(new OperatingSystemSnapshotProvider(system));

        Assert.Equal("Ubuntu 24.04.4 LTS", os.Caption);
        Assert.Equal("24.04", os.Version);
        Assert.Equal("6.8.0-generic", os.BuildNumber);
        Assert.Equal(new DateTime(2026, 1, 4, 12, 0, 0, DateTimeKind.Utc), os.LastBootUpTime!.Value.ToUniversalTime());
        Assert.Equal(400UL * 1024, os.FreePhysicalMemory);
        Assert.Equal(1200UL * 1024, os.TotalVirtualMemorySize);
        Assert.Equal(550UL * 1024, os.FreeVirtualMemory);
        Assert.Equal(2U, os.NumberOfProcesses);
        Assert.Equal("en_US.UTF-8", os.Locale);
    }

    private static FakeLinuxSystem ProcessSystem() => new()
    {
        { "/proc/stat", "btime 1767528000\n" },
        { "/proc/42/stat", "42 (my (odd) app) S 1 42 42 0 -1 4194304 100 0 5 0 250 50 0 0 20 0 3 0 1500 8192000 500 0\n" },
        { "/proc/42/status", "Name:\tapp\nVmPeak:\t 9000 kB\nVmHWM:\t 3000 kB\nVmRSS:\t 2000 kB\nVmSwap:\t 10 kB\n" },
        { "/proc/42/cmdline", "app\0--token\0secret\0" },
        { "/proc/42/fd/0", "" },
        { "/proc/42/fd/1", "" },
        { "/proc/42/io", "rchar: 700\nwchar: 800\nsyscr: 7\nsyscw: 8\n" },
    };

    [Fact]
    public async Task Process_is_mapped()
    {
        var system = ProcessSystem().Link("/proc/42/exe", "/usr/bin/app");

        var process = Assert.Single(await Read(new ProcessSnapshotProvider(system)));

        Assert.Equal("my (odd) app", process.Name);
        Assert.Equal(42U, process.ProcessId);
        Assert.Equal(1U, process.ParentProcessId);
        Assert.Equal("/usr/bin/app", process.ExecutablePath);
        Assert.Equal(new DateTime(2026, 1, 4, 12, 0, 15, DateTimeKind.Utc), process.CreationDate!.Value.ToUniversalTime());
        Assert.Equal(25_000_000UL, process.UserModeTime);
        Assert.Equal(5_000_000UL, process.KernelModeTime);
        Assert.Equal(3U, process.ThreadCount);
        Assert.Equal(105U, process.PageFaults);
        Assert.Equal(8_192_000UL, process.VirtualSize);
        Assert.Equal(2000UL * 1024, process.WorkingSetSize);
        Assert.Equal(3000UL * 1024, process.PeakWorkingSetSize);
        Assert.Equal(2U, process.HandleCount);
        Assert.Equal(700UL, process.ReadTransferCount);
        Assert.Equal(8UL, process.WriteOperationCount);
    }

    [Fact]
    public async Task Command_line_is_included_only_when_requested()
    {
        var without = Assert.Single(await Read(new ProcessSnapshotProvider(ProcessSystem())));
        var with = Assert.Single(await Read(new ProcessSnapshotProvider(ProcessSystem(), includeCommandLine: true)));

        Assert.Null(without.CommandLine);
        Assert.Equal("app --token secret", with.CommandLine);
    }

    [Fact]
    public async Task Restricted_processes_give_one_warning()
    {
        var system = ProcessSystem().Deny("/proc/42/fd");
        system.Add("/proc/43/stat", "43 (other) S 1 1 1 0 0 0 0 0 0 0 0 0 0 0 20 0 1 0 1 1 1\n");
        system.Deny("/proc/43/fd");
        system.Add("/proc/44/status", "Name: exited while listing\n");

        var result = await new ProcessSnapshotProvider(system).GetSnapshotAsync();

        Assert.Equal(2, result.Data!.Length);
        Assert.True(result.IsPartial);
        Assert.StartsWith("2 processes", Assert.Single(result.Warnings!));
    }

    private static FakeLinuxSystem DiskSystem()
    {
        var system = new FakeLinuxSystem
        {
            { "/sys/block/loop0/size", "8" },
            { "/sys/block/sr0/device/model", "DVD" },
            { "/sys/block/sda/size", "2000" },
            { "/sys/block/sda/removable", "0" },
            { "/sys/block/sda/queue/logical_block_size", "512" },
            { "/sys/block/sda/device/model", "Samsung SSD" },
            { "/sys/block/sda/device/vendor", "ATA" },
            { "/sys/block/sda/sda1/partition", "1" },
            { "/sys/block/sda/sda1/start", "100" },
            { "/sys/block/sda/sda1/size", "300" },
            { "/sys/block/sda/sda10/partition", "10" },
            { "/sys/block/sda/sda2/partition", "2" },
            { "/sys/class/block/sda/dev", "8:0" },
            { "/sys/class/block/sda1/dev", "8:1" },
            { "/sys/class/block/sda2/size", "50" },
            { "/run/udev/data/b8:0", "S:disk/by-id/x\nE:ID_BUS=ata\nE:ID_SERIAL_SHORT=S123\n" },
            { "/run/udev/data/b8:1", "E:ID_PART_ENTRY_TYPE=c12a7328-f81f-11d2-ba4b-00a0c93ec93b\n" },
            { "/proc/self/mounts",
                "/dev/mapper/vg-root / ext4 rw,relatime 0 0\n" +
                "/dev/mapper/vg-root /var/lib/docker ext4 rw 0 0\n" +
                "/dev/sda1 /mnt/my\\040disk vfat ro 0 0\n" +
                "/dev/loop0 /snap/core squashfs ro 0 0\n" +
                "tmpfs /run tmpfs rw 0 0\n" +
                "server:/share /net nfs4 rw 0 0\n" },
            { "/proc/swaps", "Filename Type Size Used Priority\n/swap.img file 1 0 -2\n" },
        }
        .Link("/sys/block/sda/device", "../../0:0:1:0")
        .Link("/dev/mapper/vg-root", "../dm-0")
        .Link("/dev/disk/by-uuid/1111-2222", "../../sda1")
        .Link("/dev/disk/by-uuid/3333", "../../sda2")
        .Link(@"/dev/disk/by-label/MY\x20DISK", "../../sda1");
        system.Spaces["/"] = new FileSystemSpace(1000, 400);
        system.Spaces["/net"] = new FileSystemSpace(1, 1);
        return system;
    }

    [Fact]
    public async Task Disk_is_mapped()
    {
        var disk = Assert.Single(await Read(new DiskDriveSnapshotProvider(DiskSystem())));

        Assert.Equal("/dev/sda", disk.DeviceId);
        Assert.Equal("Samsung SSD", disk.Model);
        Assert.Equal("S123", disk.SerialNumber);
        Assert.Equal("ATA", disk.InterfaceType);
        Assert.Equal(2000UL * 512, disk.Size);
        Assert.Equal(3U, disk.Partitions);
        Assert.Equal((ushort)1, disk.ScsiTargetId);
    }

    [Fact]
    public async Task Partitions_are_in_number_order()
    {
        var partitions = await Read(new DiskPartitionSnapshotProvider(DiskSystem()));

        Assert.Equal(["/dev/sda1", "/dev/sda2", "/dev/sda10"], partitions.Select(p => p.DeviceId));
        Assert.Equal(100UL * 512, partitions[0].StartingOffset);
        Assert.Equal(300UL * 512, partitions[0].Size);
        Assert.Equal(0U, partitions[0].Index);
        Assert.True(partitions[0].BootPartition);
    }

    [Fact]
    public async Task Logical_disks_are_mounted_disks_and_shares()
    {
        var disks = await Read(new LogicalDiskSnapshotProvider(DiskSystem()));

        Assert.Equal(["/", "/mnt/my disk", "/net"], disks.Select(d => d.DeviceId));
        Assert.Equal(1000UL, disks[0].Size);
        Assert.Equal(400UL, disks[0].FreeSpace);
        Assert.Equal("MY DISK", disks[1].VolumeName);
        Assert.Equal("1111-2222", disks[1].VolumeSerialNumber);
        Assert.Equal(StorageAccess.Readable, disks[1].Access);
        Assert.Equal(DriveType.Network, disks[2].DriveType);
        Assert.Equal("server:/share", disks[2].ProviderName);
        Assert.Null(disks[2].Size); // Asking an unreachable server would block.
    }

    [Fact]
    public async Task Volumes_include_unmounted_file_systems()
    {
        var volumes = await Read(new VolumeSnapshotProvider(DiskSystem()));

        Assert.Equal(["/dev/mapper/vg-root", "/dev/sda1", "/dev/sda2"], volumes.Select(v => v.DeviceId));
        Assert.True(volumes[0].BootVolume);
        Assert.Equal("/mnt/my disk", volumes[1].Name);
        Assert.Equal(50UL * 512, volumes[2].Capacity);
        Assert.Null(volumes[2].FreeSpace);
    }

    private static FakeLinuxSystem NetworkSystem()
    {
        var system = new FakeLinuxSystem
        {
            { "/sys/class/net/bonding_masters", "" },
            { "/sys/class/net/lo/ifindex", "1" },
            { "/sys/class/net/eth0/ifindex", "2" },
            { "/sys/class/net/eth0/type", "1" },
            { "/sys/class/net/eth0/address", "aa:bb:cc:dd:ee:ff" },
            { "/sys/class/net/eth0/operstate", "up" },
            { "/sys/class/net/eth0/speed", "1000" },
            { "/sys/class/net/eth0/mtu", "1500" },
            { "/sys/class/net/wlan0/ifindex", "3" },
            { "/sys/class/net/wlan0/type", "1" },
            { "/sys/class/net/wlan0/operstate", "down" },
            { "/sys/class/net/wlan0/speed", "-1" },
            { "/sys/class/net/wlan0/wireless/status", "0" },
            { "/proc/net/route", "Iface\tDestination\tGateway\tFlags\tRefCnt\tUse\tMetric\tMask\tMTU\n" +
                "eth0\t00000000\t0102A8C0\t0003\t0\t0\t100\t00000000\t0\n" +
                "eth0\t0002A8C0\t00000000\t0001\t0\t0\t100\t00FFFFFF\t0\n" },
            { "/proc/net/ipv6_route", $"{new string('0', 32)} 00 {new string('0', 32)} 00 fe800000000000000000000000000001 00000400 00000001 00000000 00000003 eth0\n" },
            { "/etc/resolv.conf", "nameserver 127.0.0.53\n" },
            { "/run/systemd/resolve/resolv.conf", "# comment\nnameserver 192.168.2.1\nnameserver 1.1.1.1\nsearch lan example.test\n" },
            { "/run/systemd/netif/leases/2", "ADDRESS=192.168.2.10\nSERVER_ADDRESS=192.168.2.1\n" },
            { "/proc/sys/net/ipv4/ip_default_ttl", "64" },
        }
        .Link("/sys/class/net/eth0/device", "../../../0000:03:00.0")
        .Link("/sys/class/net/eth0/device/driver", "../../../../bus/pci/drivers/igb");
        system.Addresses.Add(new InterfaceAddress("eth0", IPAddress.Parse("192.168.2.10"), 24));
        system.Addresses.Add(new InterfaceAddress("eth0", IPAddress.Parse("fe80::1%2"), 64));
        return system;
    }

    [Fact]
    public async Task Network_adapters_are_mapped()
    {
        var adapters = await Read(new NetworkAdapterSnapshotProvider(NetworkSystem()));

        Assert.Equal(["eth0", "wlan0"], adapters.Select(a => a.NetConnectionId));
        Assert.Equal("AA:BB:CC:DD:EE:FF", adapters[0].MacAddress);
        Assert.Equal(1_000_000_000UL, adapters[0].Speed);
        Assert.Equal(NetConnectionStatus.Connected, adapters[0].NetConnectionStatus);
        Assert.Equal("igb", adapters[0].ServiceName);
        Assert.True(adapters[0].PhysicalAdapter);
        Assert.Equal(NetworkAdapterType.Wireless, adapters[1].AdapterTypeId);
        Assert.Null(adapters[1].Speed);
        Assert.False(adapters[1].NetEnabled);
    }

    [Fact]
    public async Task Network_configuration_is_mapped()
    {
        var configurations = await Read(new NetworkAdapterConfigurationSnapshotProvider(NetworkSystem()));

        var ethernet = configurations[0];
        Assert.Equal(["192.168.2.10", "fe80::1"], ethernet.IPAddress!);
        Assert.Equal(["255.255.255.0", "64"], ethernet.IPSubnet!);
        Assert.Equal(["192.168.2.1", "fe80::1"], ethernet.DefaultIPGateway!);
        Assert.Equal([(ushort)100, (ushort)1024], ethernet.GatewayCostMetric!);
        Assert.Equal(["192.168.2.1", "1.1.1.1"], ethernet.DnsServerSearchOrder!);
        Assert.Equal(["lan", "example.test"], ethernet.DnsDomainSuffixSearchOrder!);
        Assert.True(ethernet.DhcpEnabled);
        Assert.Equal("192.168.2.1", ethernet.DhcpServer);
        Assert.Equal((byte)64, ethernet.DefaultTtl);
        Assert.False(configurations[1].IPEnabled);
        Assert.Null(configurations[1].DhcpEnabled);
    }

    [Fact]
    public async Task Services_are_mapped()
    {
        var system = new FakeLinuxSystem
        {
            { "/run/systemd/system/x.mount", "" },
            { "/usr/lib/systemd/system/ssh.service", "[Unit]\nDescription=OpenSSH server\n[Service]\nType=notify\nExecStart=-/usr/sbin/sshd -D\n" },
            { "/usr/lib/systemd/system/cron.service", "[Service]\nUser=cron\nExecStart=/usr/sbin/cron\n" },
            { "/etc/systemd/system/cron.service", "[Service]\nUser=me\nExecStart=/opt/cron\n" },
            { "/usr/lib/systemd/system/getty@.service", "[Unit]\nDescription=Getty\n" },
            { "/sys/fs/cgroup/system.slice/ssh.service/cgroup.procs", "900\n812\n" },
            { "/usr/lib/systemd/system/udevd.service", "[Service]\nExecStart=udevd\n" },
            { "/sys/fs/cgroup/system.slice/udevd.service/cgroup.procs", "" },
            { "/sys/fs/cgroup/system.slice/udevd.service/udev/cgroup.procs", "81\n" },
            { "/sys/fs/cgroup/system.slice/system-getty.slice/getty@tty1.service/cgroup.procs", "77\n" },
        }
        .Link("/etc/systemd/system/multi-user.target.wants/ssh.service", "/usr/lib/systemd/system/ssh.service")
        .Link("/etc/systemd/system/sshd.service", "/usr/lib/systemd/system/ssh.service")
        .Link("/etc/systemd/system/bad.service", "/dev/null");

        var services = (await Read(new ServiceSnapshotProvider(system))).ToDictionary(s => s.Name!);

        Assert.Equal(["bad", "cron", "getty@tty1", "ssh", "udevd"], services.Keys.Order(StringComparer.Ordinal));
        Assert.Equal("Running", services["ssh"].State);
        Assert.Equal(812U, services["ssh"].ProcessId);
        Assert.Equal("Auto", services["ssh"].StartMode);
        Assert.Equal("/usr/sbin/sshd -D", services["ssh"].PathName);
        Assert.Equal("root", services["ssh"].StartName);
        Assert.Equal(81U, services["udevd"].ProcessId);
        Assert.Equal("me", services["cron"].StartName);
        Assert.Equal("Manual", services["cron"].StartMode);
        Assert.False(services["cron"].Started);
        Assert.Equal("Disabled", services["bad"].StartMode);
        Assert.Equal("Getty", services["getty@tty1"].Description);
    }

    [Fact]
    public async Task Startup_entries_of_all_users_are_listed()
    {
        var system = new FakeLinuxSystem
        {
            { "/etc/passwd", "ann:x:1000:1000::/home/ann:/bin/bash\nbob:x:1001:1001::/home/bob:/bin/bash\n" },
            { "/etc/xdg/autostart/a.desktop", "[Desktop Entry]\nName=A\nExec=a\n" },
            { "/home/ann/.config/autostart/b.desktop", "[Desktop Entry]\nName=B\nExec=b --min\n" },
            { "/home/bob/.config/autostart/c.desktop", "[Desktop Entry]\nName=C\nExec=c\n" },
            { "/home/bob/.config/autostart/a.desktop", "[Desktop Entry]\nName=A\nExec=a\nHidden=true\n" },
        };

        var commands = await Read(new StartupCommandSnapshotProvider(system));

        Assert.Equal(["a", "b --min", "c"], commands.Select(c => c.Command));
        Assert.Equal(["Public", "ann", "bob"], commands.Select(c => c.User));
    }

    [Fact]
    public async Task Startup_entries_of_other_users_need_root()
    {
        var system = new FakeLinuxSystem
        {
            { "/etc/passwd", "ann:x:1000:1000::/home/ann:/bin/bash\n" },
            { "/etc/xdg/autostart/a.desktop", "[Desktop Entry]\nName=A\nExec=a\n" },
        }.Deny("/home/ann/.config/autostart");

        var result = await new StartupCommandSnapshotProvider(system).GetSnapshotAsync();

        Assert.Single(result.Data!);
        Assert.True(result.IsPartial);
    }

    [Fact]
    public async Task Printer_address_is_reported_without_credentials()
    {
        var system = new FakeLinuxSystem
        {
            { "/etc/cups/printers.conf", "# CUPS\n<DefaultPrinter Office>\nInfo Second floor\nMakeModel HP\n" +
                "DeviceURI smb://user:secret@server/printer\nState Idle\nShared Yes\n</DefaultPrinter>\n" +
                "<Printer Usb>\nDeviceURI usb://HP/1\n</Printer>\n" },
        };

        var printers = await Read(new PrinterSnapshotProvider(system));

        Assert.Equal("smb://server/printer", printers[0].PortName);
        Assert.Equal("Second floor", printers[0].Comment);
        Assert.True(printers[0].Default);
        Assert.True(printers[0].Network);
        Assert.True(printers[0].Shared);
        Assert.Equal(PrinterStatus.Idle, printers[0].PrinterStatus);
        Assert.False(printers[1].Default);
        Assert.True(printers[1].Local);
    }

    [Fact]
    public async Task Printers_without_root_are_left_out_with_the_reason()
    {
        var system = new FakeLinuxSystem { { "/etc/printcap", "Office|Second floor:\n" } }
            .Deny("/etc/cups/printers.conf");

        var result = await new PrinterSnapshotProvider(system).GetSnapshotAsync();

        Assert.False(result.Success);
        Assert.True(result.IsSupported);
        Assert.Null(result.Data);
        Assert.Contains("root", result.Error);
    }

    [Fact]
    public async Task Environment_values_can_be_left_out()
    {
        var system = new FakeLinuxSystem
        {
            { "/etc/environment", "PATH=/bin\n" },
            { "/proc/self/environ", "PATH=/bin\0API_KEY=a=b\0USER=me\0" },
        };

        var with = await Read(new EnvironmentVariableSnapshotProvider(system, includeValues: true));
        var without = await Read(new EnvironmentVariableSnapshotProvider(system));

        Assert.Equal("a=b", with.Single(v => v.Name == "API_KEY").VariableValue);
        Assert.True(with.Single(v => v.Name == "PATH").SystemVariable);
        Assert.Equal(3, without.Length);
        Assert.All(without, v => Assert.Null(v.VariableValue));
    }

    [Fact]
    public async Task User_accounts_are_mapped()
    {
        var system = new FakeLinuxSystem
        {
            { "/etc/passwd", "root:x:0:0:root:/root:/bin/bash\nme:x:1000:1000:Me Myself,,,:/home/me:/bin/bash\nbroken\n" },
        };

        var users = await Read(new UserAccountSnapshotProvider(system));

        Assert.Equal(["root", "me"], users.Select(u => u.Name));
        Assert.Equal("Me Myself", users[1].FullName);
        Assert.Equal("1000", users[1].Sid);
    }

    /// <summary>
    /// .NET on Linux lists each past and future summer with fixed dates, then one repeating rule.
    /// </summary>
    [Fact]
    public async Task Time_zone_uses_the_repeating_rule()
    {
        var year = DateTime.Today.Year;
        var clock = new DateTime(1, 1, 1, 2, 0, 0);
        var dated = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
            new DateTime(year - 1, 1, 1), new DateTime(year - 1, 12, 31), TimeSpan.FromHours(1),
            TimeZoneInfo.TransitionTime.CreateFixedDateRule(clock, 3, 9),
            TimeZoneInfo.TransitionTime.CreateFixedDateRule(clock, 11, 2));
        var repeating = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
            new DateTime(year + 1, 1, 1), DateTime.MaxValue.Date, TimeSpan.FromHours(1),
            TimeZoneInfo.TransitionTime.CreateFloatingDateRule(clock, 3, 2, DayOfWeek.Sunday),
            TimeZoneInfo.TransitionTime.CreateFloatingDateRule(clock, 11, 1, DayOfWeek.Sunday));
        var zone = TimeZoneInfo.CreateCustomTimeZone(
            "Test", TimeSpan.FromHours(-5), "Test", "Standard", "Daylight", [dated, repeating]);

        var result = await Read(new TimeZoneSnapshotProvider(new FakeLinuxSystem(), zone));

        Assert.Equal(-60, result.DaylightBias);
        Assert.Equal((3U, 2U), (result.DaylightMonth!.Value, result.DaylightDay!.Value));
        Assert.Equal((11U, 1U), (result.StandardMonth!.Value, result.StandardDay!.Value));
    }

    [Fact]
    public async Task Time_zone_that_stopped_using_daylight_time_has_none()
    {
        var clock = new DateTime(1, 1, 1, 0, 0, 0);
        var past = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
            new DateTime(1951, 1, 1), new DateTime(1951, 12, 31), TimeSpan.FromHours(1),
            TimeZoneInfo.TransitionTime.CreateFixedDateRule(clock, 5, 6),
            TimeZoneInfo.TransitionTime.CreateFixedDateRule(clock, 9, 9));
        var zone = TimeZoneInfo.CreateCustomTimeZone(
            "Test", TimeSpan.FromHours(9), "Test", "Standard", "Daylight", [past]);

        var result = await Read(new TimeZoneSnapshotProvider(new FakeLinuxSystem(), zone));

        Assert.Equal(0, result.DaylightBias);
        Assert.Null(result.DaylightMonth);
    }

    [Fact]
    public async Task Time_zone_uses_the_signs_and_weeks_of_windows()
    {
        var start = TimeZoneInfo.TransitionTime.CreateFloatingDateRule(new DateTime(1, 1, 1, 2, 0, 0), 3, 2, DayOfWeek.Sunday);
        var end = TimeZoneInfo.TransitionTime.CreateFloatingDateRule(new DateTime(1, 1, 1, 2, 0, 0), 11, 1, DayOfWeek.Sunday);
        var rule = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
            DateTime.MinValue.Date, DateTime.MaxValue.Date, TimeSpan.FromHours(1), start, end);
        var zone = TimeZoneInfo.CreateCustomTimeZone(
            "Test", TimeSpan.FromHours(-5), "Test", "Standard", "Daylight", [rule]);

        var result = await Read(new TimeZoneSnapshotProvider(new FakeLinuxSystem(), zone));

        Assert.Equal(-300, result.Bias);
        Assert.Equal(-60, result.DaylightBias);
        Assert.Equal((3U, 2U, 2U), (result.DaylightMonth!.Value, result.DaylightDay!.Value, result.DaylightHour!.Value));
        Assert.Equal((11U, 1U), (result.StandardMonth!.Value, result.StandardDay!.Value));
    }
}

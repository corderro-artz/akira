using System.Buffers.Binary;
using System.Net;
using Vaporsoft.Akira.MacOS;
using static Vaporsoft.Akira.Tests.MacOS.HardwareProviderTests;

namespace Vaporsoft.Akira.Tests.MacOS;

/// <summary>Providers that read the operating system, its users and what it runs.</summary>
public class SystemProviderTests
{
    [Fact]
    public async Task Operating_system_is_mapped()
    {
        var system = new FakeMacOSSystem
        {
            PropertyLists = new()
            {
                ["/System/Library/CoreServices/SystemVersion.plist"] = new()
                {
                    ["ProductName"] = "macOS",
                    ["ProductVersion"] = "15.8.3",
                    ["ProductBuildVersion"] = "24H241",
                },
                ["/Library/Preferences/.GlobalPreferences.plist"] = new() { ["AppleLocale"] = "en_US" },
            },
            Kernel = new()
            {
                ["kern.hostname"] = "mac.local",
                ["hw.memsize"] = 16L << 30,
                ["hw.pagesize"] = 4096,
                ["vm.page_free_count"] = 1000,
                ["vm.page_purgeable_count"] = 20,
                ["vm.page_pageable_external_count"] = 300,
                ["vm.swapusage"] = Numbers(2048 * 1024, 1024 * 1024, 1024 * 1024),
                ["kern.boottime"] = Numbers(1_797_963_604, 0),
                ["kern.maxproc"] = 3132,
                [Processes.Table] = new byte[Processes.EntrySize * 2],
            },
            Mounts = [new("/dev/disk1s5s1", "/", "apfs")],
        };

        var os = await Data(new OperatingSystemSnapshotProvider(system));

        Assert.Equal(("macOS 15.8.3", "15.8.3", "24H241"), (os.Caption, os.Version, os.BuildNumber));
        Assert.Equal((16UL << 30, 5280UL * 1024), (os.TotalVisibleMemorySize, os.FreePhysicalMemory));
        Assert.Equal((2048UL * 1024, 1024UL * 1024), (os.SizeStoredInPagingFiles, os.FreeSpaceInPagingFiles));
        Assert.Equal(DateTimeOffset.FromUnixTimeSeconds(1_797_963_604).LocalDateTime, os.LastBootUpTime);
        Assert.Equal((2u, 3132u), (os.NumberOfProcesses, os.MaxNumberOfProcesses));
        Assert.Equal(("/dev/disk1s5s1", "en_US", "mac.local"), (os.BootDevice, os.Locale, os.CSName));
    }

    [Theory]
    [InlineData(true, 2)]
    [InlineData(false, 1)]
    public async Task Computer_with_a_battery_is_a_laptop(bool battery, int type)
    {
        var system = WithPlatform(new("Mac", "IOPlatformExpertDevice", new Dictionary<string, object?>
        {
            ["model"] = "Mac14,2\0"u8.ToArray(),
            ["manufacturer"] = "Apple Inc.\0"u8.ToArray(),
        }));
        // Desktops can have the entry too, without a battery in it.
        system.Registry["AppleSmartBattery"] =
            [new("AppleSmartBattery", "AppleSmartBattery", new Dictionary<string, object?> { ["BatteryInstalled"] = battery })];
        system.Kernel["hw.memsize"] = 8L << 30;
        system.Kernel["hw.logicalcpu"] = 8;
        system.Kernel["hw.packages"] = 1;
        system.Kernel["kern.hv_vmm_present"] = 0;

        var computer = await Data(new ComputerSystemSnapshotProvider(system));

        Assert.Equal((PCSystemType)type, computer.PCSystemType);
        Assert.Equal(("Mac14,2", "Apple Inc."), (computer.Model, computer.Manufacturer));
        Assert.Equal((8UL << 30, 8u, 1u), (computer.TotalPhysicalMemory, computer.NumberOfLogicalProcessors, computer.NumberOfProcessors));
        Assert.False(computer.HypervisorPresent);
    }

    [Fact]
    public async Task Process_of_the_user_has_all_values()
    {
        var provider = new ProcessSnapshotProvider(new FakeMacOSSystem { Processes = [Shell] }, includeCommandLine: true);

        var process = Assert.Single(await Data(provider));

        Assert.Equal((500u, 1u, 499u), (process.ProcessId, process.ParentProcessId, process.SessionId));
        Assert.Equal(("zsh", "/bin/zsh", "/bin/zsh -l"), (process.Name, process.ExecutablePath, process.CommandLine));
        Assert.Equal((20_000_000UL, 10_000_000UL), (process.UserModeTime, process.KernelModeTime));
        Assert.Equal((4096UL, 1024UL, 3u, 7u), (process.VirtualSize, process.WorkingSetSize, process.ThreadCount, process.HandleCount));
        Assert.Equal(Shell.Started!.Value.LocalDateTime, process.CreationDate);
    }

    [Fact]
    public async Task Process_of_another_user_makes_the_result_partial()
    {
        var system = new FakeMacOSSystem { Processes = [new(1, 0, "launchd"), new(83, 1, "logd"), Shell] };

        var result = await new ProcessSnapshotProvider(system).GetSnapshotAsync();

        Assert.True(result.IsPartial);
        Assert.StartsWith("2 processes: permission denied", Assert.Single(result.Warnings!));
        Assert.Null(result.Data![2].CommandLine);
    }

    [Fact]
    public async Task Services_are_the_daemons_of_launchd()
    {
        const string daemons = "/Library/LaunchDaemons";
        var system = new FakeMacOSSystem
        {
            PropertyLists = new()
            {
                [$"{daemons}/a.plist"] = new() { ["Label"] = "a", ["ProgramArguments"] = (object?[])["/bin/a", "--serve"], ["RunAtLoad"] = true },
                [$"{daemons}/b.plist"] = new() { ["Label"] = "b", ["Program"] = "/bin/b", ["UserName"] = "_b" },
                [$"{daemons}/c.plist"] = new() { ["Label"] = "c", ["Program"] = "/bin/c", ["KeepAlive"] = true },
                ["/var/db/com.apple.xpc.launchd/disabled.plist"] = new() { ["c"] = true, ["b"] = false },
            },
            // The second one was not started by launchd.
            Processes = [new(70, 1, "a") { Path = "/bin/a" }, new(71, 50, "b") { Path = "/bin/b" }],
        };

        var services = await Data(new ServiceSnapshotProvider(system));

        Assert.Equal(["a", "b", "c"], services.Select(s => s.Name));
        Assert.Equal(["Auto", "Manual", "Disabled"], services.Select(s => s.StartMode));
        Assert.Equal(["Running", "Stopped", "Stopped"], services.Select(s => s.State));
        Assert.Equal([70u, null, null], services.Select(s => s.ProcessId));
        Assert.Equal(["root", "_b", "root"], services.Select(s => s.StartName));
        Assert.Equal("/bin/a --serve", services[0].PathName);
    }

    /// <summary>launchd runs the real file, while many jobs name a path with links in it.</summary>
    [Fact]
    public async Task Service_whose_program_is_a_link_is_running()
    {
        var system = new FakeMacOSSystem
        {
            PropertyLists = new()
            {
                ["/Library/LaunchDaemons/a.plist"] = new()
                {
                    ["Label"] = "a",
                    ["Program"] = "/link/a",
                    ["ProgramArguments"] = (object?[])["a", "--serve"],
                },
            },
            Links = new() { ["/link/a"] = "/real/a" },
            Processes = [new(70, 1, "a") { Path = "/real/a", UserId = 0 }],
        };

        var service = Assert.Single(await Data(new ServiceSnapshotProvider(system)));

        Assert.Equal(("Running", 70u, "/link/a --serve"), (service.State, service.ProcessId, service.PathName));
    }

    /// <summary>launchd can run more copies for other accounts, but it starts the service itself first.</summary>
    [Fact]
    public async Task Process_of_a_service_is_the_first_one_started()
    {
        var start = DateTimeOffset.FromUnixTimeSeconds(1_797_963_604);
        var system = new FakeMacOSSystem
        {
            PropertyLists = new() { ["/Library/LaunchDaemons/a.plist"] = new() { ["Label"] = "a", ["Program"] = "/bin/a" } },
            Processes =
            [
                new(243, 1, "a") { Path = "/bin/a", UserId = 88, Started = start.AddSeconds(9) },
                new(151, 1, "a") { Path = "/bin/a", UserId = 0, Started = start },
            ],
        };

        Assert.Equal(151u, Assert.Single(await Data(new ServiceSnapshotProvider(system))).ProcessId);
    }

    [Fact]
    public async Task Service_is_not_running_if_only_a_user_runs_its_program()
    {
        var system = new FakeMacOSSystem
        {
            PropertyLists = new() { ["/Library/LaunchDaemons/a.plist"] = new() { ["Label"] = "a", ["Program"] = "/bin/a" } },
            Processes = [new(70, 1, "a") { Path = "/bin/a", UserId = 501 }],
        };

        var service = Assert.Single(await Data(new ServiceSnapshotProvider(system)));

        Assert.Equal(("Stopped", false, null), (service.State, service.Started, service.ProcessId));
    }

    [Fact]
    public async Task State_is_unknown_if_a_running_program_belongs_to_several_services()
    {
        var system = new FakeMacOSSystem
        {
            PropertyLists = new()
            {
                ["/Library/LaunchDaemons/a.plist"] = new() { ["Label"] = "a", ["Program"] = "/bin/a" },
                ["/Library/LaunchDaemons/b.plist"] = new() { ["Label"] = "b", ["Program"] = "/bin/a" },
            },
            Processes = [new(70, 1, "a") { Path = "/bin/a", UserId = 0 }],
        };

        Assert.All(await Data(new ServiceSnapshotProvider(system)), service =>
            Assert.Equal(("Unknown", null, null), (service.State, service.Started, service.ProcessId)));
    }

    [Fact]
    public async Task Startup_commands_are_the_agents_of_all_users()
    {
        var system = new FakeMacOSSystem
        {
            PropertyLists = new()
            {
                ["/Library/LaunchAgents/shared.plist"] = new() { ["Label"] = "shared", ["Program"] = "/bin/shared" },
                ["/Users/ann/Library/LaunchAgents/own.plist"] = new() { ["Label"] = "own", ["ProgramArguments"] = (object?[])["/bin/own", "-x"] },
                ["/Users/ann/Library/LaunchAgents/off.plist"] = new() { ["Label"] = "off", ["Program"] = "/bin/off", ["Disabled"] = true },
            },
            Users = [new("ann", 501, "Ann", "/Users/ann"), new("bob", 502, "Bob", "/Users/bob")],
        }.Deny("/Users/bob/Library/LaunchAgents");

        var result = await new StartupCommandSnapshotProvider(system).GetSnapshotAsync();

        Assert.Equal([("Public", "/bin/shared"), ("ann", "/bin/own -x")], result.Data!.Select(c => (c.User, c.Command)));
        Assert.Equal("/Users/bob/Library/LaunchAgents: permission denied", Assert.Single(result.Warnings!));
    }

    [Fact]
    public async Task User_accounts_are_mapped()
    {
        var system = new FakeMacOSSystem { Users = [new("ann", 501, "Ann Lee", "/Users/ann")] };

        var account = Assert.Single(await Data(new UserAccountSnapshotProvider(system)));

        Assert.Equal(("ann", "Ann Lee", "501"), (account.Name, account.FullName, account.Sid));
    }

    [Fact]
    public async Task Environment_values_can_be_left_out()
    {
        var system = new FakeMacOSSystem { Environment = new() { ["TOKEN"] = "secret", ["USER"] = "ann" } };

        var variable = (await Data(new EnvironmentVariableSnapshotProvider(system)))[0];

        Assert.Equal(("TOKEN", null, "ann"), (variable.Name, variable.VariableValue, variable.UserName));
    }

    [Fact]
    public async Task Network_adapters_leave_out_loopback()
    {
        var driver = new RegistryEntry("AppleVirtIONetwork", "AppleVirtIONetwork",
            new Dictionary<string, object?> { ["CFBundleIdentifier"] = "com.apple.driver.AppleVirtIO" });
        var system = new FakeMacOSSystem
        {
            Registry = new()
            {
                ["IONetworkInterface"] =
                    [new("en0", "IOEthernetInterface", new Dictionary<string, object?> { ["BSD Name"] = "en0" }, driver)],
            },
            Interfaces =
            [
                new("lo0") { Loopback = true, Up = true },
                new("en0") { DisplayName = "Ethernet", Type = "Ethernet", Index = 5, MacAddress = "3E:9A:28:1A:E3:FF", Speed = 1_000_000_000, Up = true },
                new("en1") { DisplayName = "Wi-Fi", Type = "IEEE80211", Index = 6 },
                new("utun0") { Index = 7, Up = true },
            ],
        };

        var adapters = await Data(new NetworkAdapterSnapshotProvider(system));

        Assert.Equal(["en0", "en1", "utun0"], adapters.Select(a => a.DeviceId));
        Assert.Equal(["Ethernet", "Wi-Fi", "utun0"], adapters.Select(a => a.Name));
        Assert.Equal(["Ethernet 802.3", "Wireless", null], adapters.Select(a => a.AdapterType));
        Assert.Equal([true, true, false], adapters.Select(a => a.PhysicalAdapter));
        Assert.Equal([true, false, true], adapters.Select(a => a.NetEnabled));
        Assert.Equal(["com.apple.driver.AppleVirtIO", null, null], adapters.Select(a => a.ServiceName));
    }

    [Fact]
    public async Task Network_configuration_is_mapped()
    {
        var system = new FakeMacOSSystem
        {
            Files = new() { ["/etc/resolv.conf"] = "# comment\nsearch example.org\nnameserver 192.168.64.1\n" },
            Interfaces =
            [
                new("en0")
                {
                    Index = 5, Mtu = 1500,
                    Addresses = [(IPAddress.Parse("192.168.64.17"), 24), (IPAddress.Parse("fe80::1%5"), 64)],
                    Gateways = [IPAddress.Parse("192.168.64.1")],
                },
            ],
        };

        var adapter = Assert.Single(await Data(new NetworkAdapterConfigurationSnapshotProvider(system)));

        Assert.Equal(["192.168.64.17", "fe80::1"], adapter.IPAddress!);
        Assert.Equal(["255.255.255.0", "64"], adapter.IPSubnet!);
        Assert.Equal(["192.168.64.1"], adapter.DefaultIPGateway!);
        Assert.Equal(["192.168.64.1"], adapter.DnsServerSearchOrder!);
        Assert.Equal(["example.org"], adapter.DnsDomainSuffixSearchOrder!);
        Assert.Equal(1500u, adapter.Mtu);
    }

    [Fact]
    public async Task Printers_need_root()
    {
        var system = new FakeMacOSSystem { Files = new() { ["/etc/cups/cupsd.conf"] = "" } }.Deny("/etc/cups/printers.conf");

        var result = await new PrinterSnapshotProvider(system).GetSnapshotAsync();

        Assert.False(result.Success);
        Assert.Contains("root", result.Error);
    }

    [Fact]
    public async Task Printers_come_from_the_print_system()
    {
        var system = new FakeMacOSSystem
        {
            Files = new() { ["/etc/cups/printers.conf"] = "<DefaultPrinter Office>\nInfo Second floor\nDeviceURI ipp://me:pw@printer/\n</DefaultPrinter>\n" },
        };

        var printer = Assert.Single(await Data(new PrinterSnapshotProvider(system)));

        Assert.Equal(("Office", "ipp://printer/", true), (printer.Name, printer.PortName, printer.Default));
    }

    [Fact]
    public async Task Time_zone_is_mapped() =>
        Assert.Equal(TimeZoneInfo.Local.Id, (await Data(new TimeZoneSnapshotProvider(new FakeMacOSSystem()))).SettingId);

    [Fact]
    public async Task Time_zone_is_the_one_linked_now()
    {
        if (Environment.GetEnvironmentVariable("TZ") is not null)
            return;

        var system = new FakeMacOSSystem { Links = { ["/etc/localtime"] = "/var/db/timezone/zoneinfo/Asia/Tokyo" } };

        Assert.Equal(540, (await Data(new TimeZoneSnapshotProvider(system))).Bias);
    }

    private static ProcessInfo Shell => new(500, 1, "zsh")
    {
        Started = DateTimeOffset.FromUnixTimeSeconds(1_797_963_700),
        SessionId = 499,
        Path = "/bin/zsh",
        Arguments = ["/bin/zsh", "-l"],
        Usage = new(3, 31, 100, 4096, 1024, TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(1), 7),
    };

    private static byte[] Numbers(params long[] values)
    {
        var bytes = new byte[values.Length * 8];
        for (var i = 0; i < values.Length; i++)
            BinaryPrimitives.WriteInt64LittleEndian(bytes.AsSpan(i * 8), values[i]);
        return bytes;
    }
}

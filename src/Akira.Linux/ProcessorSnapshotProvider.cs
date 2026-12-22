using System.Globalization;
using System.Runtime.InteropServices;

namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="ProcessorSnapshot"/> from /proc/cpuinfo and /sys/devices/system/cpu.</summary>
/// <param name="system">The system to read.</param>
public sealed class ProcessorSnapshotProvider(ILinuxSystem system) : LinuxSnapshotProvider<ProcessorSnapshot[]>(system)
{
    private const string Cpus = "/sys/devices/system/cpu";

    /// <inheritdoc />
    protected override string SourceName => CpuInfo.Path;

    private protected override ProcessorSnapshot[] Read(LinuxReader reader)
    {
        var packages = CpuInfo.Read(reader);
        if (packages.Count == 0)
            throw new LinuxSourceMissingException(CpuInfo.Path);

        return [.. packages.Select((package, index) => Map(reader, package, index))];
    }

    private static ProcessorSnapshot Map(LinuxReader reader, CpuPackage package, int index)
    {
        var numbers = package.Processors.Select(p => p["processor"]).ToArray();
        var first = $"{Cpus}/cpu{numbers[0]}";
        var name = package["model name"];
        var cores = Parse.UInt(Parse.Number(package["cpu cores"])) ?? (uint)numbers
            .Select(n => reader.Text($"{Cpus}/cpu{n}/topology/core_id") ?? n)
            .Distinct()
            .Count();
        var bits = RuntimeInformation.OSArchitecture is Architecture.X64 or Architecture.Arm64 ? (ushort)64 : (ushort)32;
        var logical = (uint)numbers.Length;
        return new ProcessorSnapshot
        {
            AddressWidth = bits,
            Architecture = RuntimeInformation.OSArchitecture switch
            {
                Architecture.X86 => 0,
                Architecture.Arm => 5,
                Architecture.X64 => 9,
                Architecture.Arm64 => 12,
                _ => null,
            },
            Caption = name,
            CurrentClockSpeed = Megahertz(reader.Number($"{first}/cpufreq/scaling_cur_freq"))
                ?? (double.TryParse(package["cpu MHz"], CultureInfo.InvariantCulture, out var mhz) ? (uint)mhz : null),
            DataWidth = bits,
            Description = package["cpu family"] is { } family
                ? $"Family {family} Model {package["model"]} Stepping {package["stepping"]}"
                : null,
            DeviceID = $"CPU{index}",
            L2CacheSize = CacheSize(reader, numbers, 2),
            L3CacheSize = CacheSize(reader, numbers, 3),
            Level = Parse.UShort(Parse.Number(package["cpu family"])),
            Manufacturer = package["vendor_id"] ?? package["CPU implementer"],
            MaxClockSpeed = Megahertz(reader.Number($"{first}/cpufreq/cpuinfo_max_freq")),
            Name = name,
            NumberOfCores = cores,
            NumberOfEnabledCore = cores,
            NumberOfLogicalProcessors = logical,
            PartNumber = package["CPU part"],
            SecondLevelAddressTranslationExtensions = X86Flag(package, "ept", "npt"),
            Stepping = package["stepping"],
            SystemName = reader.HostName,
            ThreadCount = logical,
            VMMonitorModeExtensions = X86Flag(package, "vmx", "svm"),
        };
    }

    // ARM lists other features, so a missing x86 flag says nothing there.
    private static bool? X86Flag(CpuPackage package, string intel, string amd) =>
        package["flags"] is null ? null : package.HasFlag(intel) || package.HasFlag(amd);

    private static uint? Megahertz(ulong? kilohertz) => Parse.UInt(kilohertz / 1000);

    /// <summary>Adds up the caches of one level, counting a cache shared by several processors once.</summary>
    private static uint? CacheSize(LinuxReader reader, string[] processors, ulong level)
    {
        var caches = new Dictionary<string, ulong>(StringComparer.Ordinal);
        foreach (var processor in processors)
        {
            var directory = $"{Cpus}/cpu{processor}/cache";
            foreach (var entry in reader.List(directory).Where(e => e.StartsWith("index", StringComparison.Ordinal)))
            {
                var cache = $"{directory}/{entry}";
                if (reader.Number($"{cache}/level") == level &&
                    Parse.LeadingNumber(reader.Text($"{cache}/size")) is { } size)
                    caches[reader.Text($"{cache}/shared_cpu_list") ?? processor] = size;
            }
        }

        return caches.Count == 0 ? null : Parse.UInt((ulong)caches.Values.Sum(size => (long)size));
    }
}

using System.Globalization;
using System.Runtime.InteropServices;

namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="ProcessorSnapshot"/> from /proc/cpuinfo, /proc/stat and /sys/devices/system/cpu.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class ProcessorSnapshotProvider(ILinuxSystem? system = null) : LinuxSnapshotProvider<ProcessorSnapshot[]>(system)
{
    /// <summary>The directory with one entry for each logical processor.</summary>
    private const string Cpus = "/sys/devices/system/cpu";

    /// <inheritdoc />
    protected override string SourceName => CpuInfo.Path;

    /// <inheritdoc />
    private protected override ProcessorSnapshot[] Read(LinuxReader reader)
    {
        var packages = CpuInfo.Read(reader);
        if (packages.Count == 0)
            throw new SourceMissingException(CpuInfo.Path);

        if (packages.Any(package => package.Id == "?"))
            reader.Warn("Some logical processors have no reported physical package; their package identity and core count are unavailable.");

        var load = reader.MeasureLoad("/proc/stat", () => ReadTicks(reader), Between);
        return [.. packages.Select((package, index) => Map(reader, package, index, load))];
    }

    /// <summary>Reads the aggregate cpu line. Guest times already count toward user and nice.</summary>
    /// <param name="reader">Reads the file.</param>
    /// <returns>The time counters, or <c>null</c> without a valid aggregate.</returns>
    private static (ulong Busy, ulong Idle, ulong Wait)? ReadTicks(LinuxReader reader)
    {
        using var text = new StringReader(reader.Text("/proc/stat") ?? "");
        var fields = text.ReadLine()?.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (fields is not ["cpu", _, _, _, _, ..])
            return null;

        Span<ulong> ticks = stackalloc ulong[8];
        ticks.Clear();
        for (var i = 0; i < Math.Min(fields.Length - 1, ticks.Length); i++)
        {
            if (Parse.Number(fields[i + 1]) is not { } value)
                return null;
            ticks[i] = value;
        }

        // user + nice + system + irq + softirq + steal. Waiting for I/O is idle.
        var busy = checked(ticks[0] + ticks[1] + ticks[2] + ticks[5] + ticks[6] + ticks[7]);
        return (busy, ticks[3], ticks[4]);
    }

    /// <summary>Calculates the busy percentage. Linux can revise I/O wait downward.</summary>
    /// <param name="before">The first reading.</param>
    /// <param name="after">The second reading.</param>
    /// <returns>The load or <c>null</c> if counters reset or did not advance.</returns>
    internal static ushort? Between((ulong Busy, ulong Idle, ulong Wait) before, (ulong Busy, ulong Idle, ulong Wait) after)
    {
        if (after.Busy < before.Busy || after.Idle < before.Idle)
            return null;

        var busy = after.Busy - before.Busy;
        var wait = after.Wait > before.Wait ? after.Wait - before.Wait : 0;
        var total = (double)busy + (after.Idle - before.Idle) + wait;
        return total > 0 ? (ushort)Math.Round(100d * busy / total) : null;
    }

    /// <summary>Reads one physical processor.</summary>
    /// <param name="reader">Reads the files.</param>
    /// <param name="package">The processor, from /proc/cpuinfo.</param>
    /// <param name="index">The number of the processor.</param>
    /// <param name="load">The system-wide processor load.</param>
    /// <returns>The snapshot.</returns>
    private static ProcessorSnapshot Map(LinuxReader reader, CpuPackage package, int index, ushort? load)
    {
        var numbers = package.Processors.Select(p => p["processor"]).ToArray();
        var first = $"{Cpus}/cpu{numbers[0]}";
        var name = package["model name"];
        var coreIds = numbers.Select(n => reader.Text($"{Cpus}/cpu{n}/topology/core_id")).ToArray();
        uint? cores = package.Id == "?" ? null : Parse.UInt(Parse.Number(package["cpu cores"]))
            ?? (coreIds.All(id => id != null) ? (uint)coreIds.Distinct().Count() : null);
        var bits = RuntimeInformation.OSArchitecture is Architecture.X64 or Architecture.Arm64 ? (ushort)64 : (ushort)32;
        var logical = (uint)numbers.Length;
        return new ProcessorSnapshot
        {
            AddressWidth = bits,
            Architecture = RuntimeInformation.OSArchitecture switch
            {
                Architecture.X86 => ProcessorArchitecture.X86,
                Architecture.Arm => ProcessorArchitecture.Arm,
                Architecture.X64 => ProcessorArchitecture.X64,
                Architecture.Arm64 => ProcessorArchitecture.Arm64,
                _ => null,
            },
            Caption = name,
            CurrentClockSpeed = Megahertz(reader.Number($"{first}/cpufreq/scaling_cur_freq"))
                ?? (double.TryParse(package["cpu MHz"], CultureInfo.InvariantCulture, out var mhz) ? (uint)mhz : null),
            DataWidth = bits,
            Description = package["cpu family"] is { } family
                ? $"Family {family} Model {package["model"]} Stepping {package["stepping"]}"
                : null,
            DeviceId = $"CPU{index}",
            PackageId = package.Id == "?" ? null : package.Id,
            L2CacheSize = CacheSize(reader, numbers, 2),
            L3CacheSize = CacheSize(reader, numbers, 3),
            Level = Parse.UShort(Parse.Number(package["cpu family"])),
            LoadPercentage = load,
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

    /// <summary>Returns whether an x86 processor has a feature.</summary>
    /// <param name="package">The processor.</param>
    /// <param name="intel">The name that Intel uses.</param>
    /// <param name="amd">The name that AMD uses.</param>
    /// <returns>The answer, or <c>null</c> for ARM, which lists other features.</returns>
    private static bool? X86Flag(CpuPackage package, string intel, string amd) =>
        package["flags"] is null ? null : package.HasFlag(intel) || package.HasFlag(amd);

    /// <summary>Converts a speed.</summary>
    /// <param name="kilohertz">The speed in kilohertz.</param>
    /// <returns>The speed in megahertz.</returns>
    private static uint? Megahertz(ulong? kilohertz) => Parse.UInt(kilohertz / 1000);

    /// <summary>Adds up the caches of one level, counting a cache shared by several processors once.</summary>
    /// <param name="reader">Reads the files.</param>
    /// <param name="processors">The numbers of the logical processors.</param>
    /// <param name="level">The level, such as 2.</param>
    /// <returns>The size in bytes, or <c>null</c> if there is no such cache.</returns>
    private static ulong? CacheSize(LinuxReader reader, string[] processors, ulong level)
    {
        var caches = new Dictionary<string, ulong>(StringComparer.Ordinal);
        foreach (var processor in processors)
        {
            var directory = $"{Cpus}/cpu{processor}/cache";
            foreach (var entry in reader.List(directory).Where(e => e.StartsWith("index", StringComparison.Ordinal)))
            {
                var cache = $"{directory}/{entry}";
                if (reader.Number($"{cache}/level") == level &&
                    Parse.LeadingNumber(reader.Text($"{cache}/size")) is { } kilobytes)
                    caches[reader.Text($"{cache}/shared_cpu_list") ?? processor] = kilobytes * 1024;
            }
        }

        return caches.Count == 0 ? null : (ulong)caches.Values.Sum(size => (long)size);
    }
}

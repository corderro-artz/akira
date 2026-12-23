using System.Globalization;
using System.Runtime.InteropServices;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="ProcessorSnapshot"/> from the kernel.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class ProcessorSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<ProcessorSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "machdep.cpu";

    /// <inheritdoc />
    private protected override ProcessorSnapshot[] Read(MacOSReader reader)
    {
        var name = reader.KernelText("machdep.cpu.brand_string") ?? throw new SourceMissingException(SourceName);
        var packages = Math.Max(reader.KernelNumber("hw.packages") ?? 1, 1);
        return [.. Enumerable.Range(0, (int)packages).Select(index => Map(reader, name, packages, index))];
    }

    /// <summary>Reads one physical processor.</summary>
    /// <param name="reader">Reads the values of the kernel.</param>
    /// <param name="name">The name of the processor.</param>
    /// <param name="packages">How many physical processors there are.</param>
    /// <param name="index">The number of the processor.</param>
    /// <returns>The snapshot.</returns>
    private static ProcessorSnapshot Map(MacOSReader reader, string name, ulong packages, int index)
    {
        var cores = Parse.UInt(reader.KernelNumber("hw.physicalcpu") / packages);
        var logical = Parse.UInt(reader.KernelNumber("hw.logicalcpu") / packages);
        var family = reader.KernelNumber("machdep.cpu.family");
        var stepping = reader.KernelNumber("machdep.cpu.stepping");
        return new ProcessorSnapshot
        {
            AddressWidth = 64,
            Architecture = RuntimeInformation.OSArchitecture == Architecture.Arm64
                ? ProcessorArchitecture.Arm64
                : ProcessorArchitecture.X64,
            Caption = name,
            DataWidth = 64,
            Description = family is null
                ? null
                : $"Family {family} Model {reader.KernelNumber("machdep.cpu.model")} Stepping {stepping}",
            DeviceId = $"CPU{index}",
            L2CacheSize = CacheSize(reader, packages, 2),
            L3CacheSize = CacheSize(reader, packages, 3),
            Level = Parse.UShort(family),
            // Only Intel processors report a vendor.
            Manufacturer = reader.KernelText("machdep.cpu.vendor")
                ?? (name.StartsWith("Apple", StringComparison.Ordinal) ? "Apple" : null),
            MaxClockSpeed = Parse.UInt(reader.KernelNumber("hw.cpufrequency_max") / 1_000_000),
            Name = name,
            NumberOfCores = cores,
            NumberOfEnabledCore = cores,
            NumberOfLogicalProcessors = logical,
            Stepping = stepping?.ToString(CultureInfo.InvariantCulture),
            SystemName = reader.HostName,
            ThreadCount = logical,
            VMMonitorModeExtensions = reader.KernelText("machdep.cpu.features")?.Split(' ').Contains("VMX"),
        };
    }

    /// <summary>
    /// Adds up the caches of one level in bytes. Apple silicon has two kinds of cores, each
    /// with its own caches.
    /// </summary>
    /// <param name="reader">Reads the values of the kernel.</param>
    /// <param name="packages">How many physical processors there are.</param>
    /// <param name="level">The level, such as 2.</param>
    /// <returns>The size for one processor, or <c>null</c> if there is no such cache.</returns>
    private static ulong? CacheSize(MacOSReader reader, ulong packages, int level)
    {
        ulong total = 0;
        for (var kind = 0UL; kind < (reader.KernelNumber("hw.nperflevels") ?? 0); kind++)
        {
            if (reader.KernelNumber($"hw.perflevel{kind}.l{level}cachesize") is { } size &&
                reader.KernelNumber($"hw.perflevel{kind}.cpusperl{level}") is > 0 and var sharing &&
                reader.KernelNumber($"hw.perflevel{kind}.logicalcpu") is { } processors)
                total += size * Math.Max(processors / sharing, 1);
        }

        return total == 0 ? null : total / packages;
    }
}

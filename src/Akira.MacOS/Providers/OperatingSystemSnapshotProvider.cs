using System.Runtime.InteropServices;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="OperatingSystemSnapshot"/> from the version file and the kernel.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class OperatingSystemSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<OperatingSystemSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "SystemVersion.plist";

    /// <inheritdoc />
    private protected override OperatingSystemSnapshot Read(MacOSReader reader)
    {
        var release = reader.PropertyList("/System/Library/CoreServices/SystemVersion.plist")
            ?? throw new SourceMissingException(SourceName);
        var version = release.Text("ProductVersion");
        var name = $"{release.Text("ProductName")} {version}";
        var total = reader.KernelNumber("hw.memsize");
        // Includes files kept in memory, which the kernel can free. Windows counts those as free too.
        var free = (reader.KernelNumber("vm.page_free_count") + reader.KernelNumber("vm.page_purgeable_count")
            + reader.KernelNumber("vm.page_pageable_external_count")) * reader.KernelNumber("hw.pagesize");
        // Total, free and used bytes, and then flags.
        var swap = reader.KernelNumbers("vm.swapusage") is [var size, var available, ..]
            ? (Total: size, Free: available)
            : ((ulong Total, ulong Free)?)null;
        // The table alone is enough for the number, without the details of each process.
        var processes = reader.System.ReadKernelValue(Processes.Table) is { } table ? Processes.ParseTable(table) : null;
        return new OperatingSystemSnapshot
        {
            BootDevice = reader.System.GetMounts().FirstOrDefault(m => m.Path == "/")?.Device,
            BuildNumber = release.Text("ProductBuildVersion"),
            Caption = name,
            CSName = reader.HostName,
            CurrentTimeZone = (short)reader.TimeZone.GetUtcOffset(DateTime.UtcNow).TotalMinutes,
            Description = reader.KernelText("kern.version"),
            FreePhysicalMemory = free,
            FreeSpaceInPagingFiles = swap?.Free,
            FreeVirtualMemory = free + swap?.Free,
            LastBootUpTime = reader.KernelNumbers("kern.boottime") is [var boot, ..]
                ? DateTimeOffset.FromUnixTimeSeconds((long)boot).LocalDateTime
                : null,
            LocalDateTime = DateTime.Now,
            Locale = reader.PropertyList("/Library/Preferences/.GlobalPreferences.plist")?.Text("AppleLocale"),
            Manufacturer = "Apple Inc.",
            MaxNumberOfProcesses = Parse.UInt(reader.KernelNumber("kern.maxproc")),
            Name = name,
            NumberOfProcesses = (uint?)processes?.Count,
            OSArchitecture = RuntimeInformation.OSArchitecture.ToString(),
            OSType = OSType.MacOS,
            Primary = true,
            SizeStoredInPagingFiles = swap?.Total,
            TotalVirtualMemorySize = total + swap?.Total,
            TotalVisibleMemorySize = total,
            Version = version,
        };
    }
}

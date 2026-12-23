using System.Runtime.InteropServices;

namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="OperatingSystemSnapshot"/> from /etc/os-release and /proc.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class OperatingSystemSnapshotProvider(ILinuxSystem? system = null)
    : LinuxSnapshotProvider<OperatingSystemSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "/etc/os-release";

    /// <inheritdoc />
    private protected override OperatingSystemSnapshot Read(LinuxReader reader)
    {
        var release = reader.KeyValues("/etc/os-release", '=');
        if (release.Count == 0)
            release = reader.KeyValues("/usr/lib/os-release", '=');

        var memory = MemInfo.Read(reader);
        var total = MemInfo.Bytes(memory, "MemTotal");
        // Includes caches the kernel can free, which is what Windows counts as free too.
        var available = MemInfo.Bytes(memory, "MemAvailable");
        var swapTotal = MemInfo.Bytes(memory, "SwapTotal");
        var swapFree = MemInfo.Bytes(memory, "SwapFree");
        var kernel = reader.Text("/proc/sys/kernel/osrelease");
        var name = Parse.Unquote(release.Get("PRETTY_NAME")) ?? Parse.Unquote(release.Get("NAME"));
        var locale = reader.KeyValues("/etc/locale.conf", '=').Get("LANG")
            ?? reader.KeyValues("/etc/default/locale", '=').Get("LANG");
        return new OperatingSystemSnapshot
        {
            BuildNumber = kernel,
            Caption = name,
            CSName = reader.HostName,
            CurrentTimeZone = (short)reader.TimeZone.GetUtcOffset(DateTime.UtcNow).TotalMinutes,
            Description = reader.Text("/proc/sys/kernel/version"),
            FreePhysicalMemory = available,
            FreeSpaceInPagingFiles = swapFree,
            FreeVirtualMemory = available + swapFree,
            LastBootUpTime = Processes.BootTime(reader)?.LocalDateTime,
            LocalDateTime = DateTime.Now,
            Locale = Parse.Unquote(locale),
            MaxNumberOfProcesses = Parse.UInt(reader.Number("/proc/sys/kernel/pid_max")),
            Name = name,
            NumberOfProcesses = (uint)Processes.Ids(reader).Count(),
            OSArchitecture = RuntimeInformation.OSArchitecture.ToString(),
            OSType = OSType.Linux,
            Primary = true,
            SizeStoredInPagingFiles = swapTotal,
            TotalVirtualMemorySize = total + swapTotal,
            TotalVisibleMemorySize = total,
            Version = Parse.Unquote(release.Get("VERSION_ID")),
        };
    }
}

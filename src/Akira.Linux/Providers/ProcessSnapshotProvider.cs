namespace Vaporsoft.Akira.Linux;

/// <summary>
/// Reads <see cref="ProcessSnapshot"/> from /proc/[pid]. Without root, the executable path,
/// handle count and I/O of other users' processes are not available.
/// </summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
/// <param name="includeCommandLine">Whether to include command lines, which can contain secrets.</param>
public sealed class ProcessSnapshotProvider(ILinuxSystem? system = null, bool includeCommandLine = false)
    : LinuxSnapshotProvider<ProcessSnapshot[]>(system)
{
    /// <summary>
    /// The unit of processor times. The kernel reports them to programs in 1/100 s on every
    /// architecture that .NET supports.
    /// </summary>
    private const ulong HundredNanosecondsPerTick = 100_000;

    /// <inheritdoc />
    protected override string SourceName => "/proc/[pid]";

    /// <inheritdoc />
    private protected override ProcessSnapshot[] Read(LinuxReader reader)
    {
        reader.RequireDirectory("/proc");
        var boot = Processes.BootTime(reader);
        var host = reader.HostName;
        var restricted = 0;
        var processes = new List<ProcessSnapshot>();
        foreach (var id in Processes.Ids(reader))
        {
            // The process may have exited since it was listed.
            if (reader.Text($"/proc/{id}/stat") is { } stat && Map(reader, id, stat, boot, host, ref restricted) is { } process)
                processes.Add(process);
        }

        if (restricted > 0)
            reader.Warn($"{restricted} processes: permission denied for handle count, I/O and executable path");

        return [.. processes];
    }

    /// <summary>Reads one process.</summary>
    /// <param name="reader">Reads the files.</param>
    /// <param name="id">The process ID.</param>
    /// <param name="stat">The text of its stat file.</param>
    /// <param name="boot">When the system started.</param>
    /// <param name="host">The name of the computer.</param>
    /// <param name="restricted">Counts the processes with details that the current user may not read.</param>
    /// <returns>The snapshot, or <c>null</c> if the process has ended.</returns>
    private ProcessSnapshot? Map(
        LinuxReader reader, string id, string stat, DateTimeOffset? boot, string? host, ref int restricted)
    {
        // "42 (name) S 1 ...". The name can contain spaces and parentheses.
        var open = stat.IndexOf('(');
        var close = stat.LastIndexOf(')');
        if (open < 0 || close < open || stat.Length < close + 2)
            return null;

        var name = stat[(open + 1)..close];
        var fields = stat[(close + 2)..].Split(' ');
        // Numbered as in proc_pid_stat(5), where the state is field 3.
        ulong? Field(int number) => number - 3 < fields.Length ? Parse.Number(fields[number - 3]) : null;

        var status = reader.KeyValues($"/proc/{id}/status", ':');
        ulong? Size(string key) => Parse.LeadingNumber(status.Get(key)) * 1024;

        uint? handles = null;
        var io = new Dictionary<string, string>();
        try
        {
            handles = (uint?)reader.System.List($"/proc/{id}/fd")?.Count;
            io = Parse.KeyValues((reader.System.ReadText($"/proc/{id}/io") ?? "").Split('\n'), ':');
        }
        catch (UnauthorizedAccessException)
        {
            restricted++;
        }

        ulong? Io(string key) => Parse.Number(io.Get(key));

        return new ProcessSnapshot
        {
            Caption = name,
            CommandLine = includeCommandLine ? reader.Text($"/proc/{id}/cmdline")?.Replace('\0', ' ') : null,
            CreationDate = boot is { } start && Field(22) is { } ticks
                ? start.AddMilliseconds(ticks * 10.0).LocalDateTime
                : null,
            CSName = host,
            ExecutablePath = reader.System.ReadLink($"/proc/{id}/exe"),
            Handle = id,
            HandleCount = handles,
            KernelModeTime = Field(15) * HundredNanosecondsPerTick,
            Name = name,
            PageFaults = Parse.UInt(Field(10) + Field(12)),
            PageFileUsage = Size("VmSwap"),
            ParentProcessId = Parse.UInt(Field(4)),
            PeakVirtualSize = Size("VmPeak"),
            PeakWorkingSetSize = Size("VmHWM"),
            Priority = Parse.UInt(Field(18)),
            ProcessId = Parse.UInt(Parse.Number(id)),
            ReadOperationCount = Io("syscr"),
            ReadTransferCount = Io("rchar"),
            SessionId = Parse.UInt(Field(6)),
            ThreadCount = Parse.UInt(Field(20)),
            UserModeTime = Field(14) * HundredNanosecondsPerTick,
            VirtualSize = Field(23),
            WorkingSetSize = Size("VmRSS"),
            WriteOperationCount = Io("syscw"),
            WriteTransferCount = Io("wchar"),
        };
    }
}

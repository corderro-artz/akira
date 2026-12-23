using System.Globalization;

namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Reads <see cref="ProcessSnapshot"/> for each running process. Without root, the command line and
/// resource use of other users' processes are not available.
/// </summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
/// <param name="includeCommandLine">Whether to include command lines, which can contain secrets.</param>
public sealed class ProcessSnapshotProvider(IMacOSSystem? system = null, bool includeCommandLine = false)
    : MacOSSnapshotProvider<ProcessSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "kern.proc";

    /// <inheritdoc />
    private protected override ProcessSnapshot[] Read(MacOSReader reader)
    {
        var processes = reader.System.GetProcesses(includeCommandLine);
        var restricted = processes.Count(p => p.Usage is null);
        if (restricted > 0)
            reader.Warn($"{restricted} processes: permission denied for command line, memory, times and open files");

        return [.. processes.Select(process => Map(process, reader.HostName))];
    }

    /// <summary>Converts one process.</summary>
    /// <param name="process">The process.</param>
    /// <param name="host">The name of the computer.</param>
    /// <returns>The snapshot.</returns>
    private static ProcessSnapshot Map(ProcessInfo process, string? host)
    {
        // The kernel cuts long names, but not the path.
        var name = process.Path is { } path ? path[(path.LastIndexOf('/') + 1)..] : process.Name;
        return new ProcessSnapshot
        {
            Caption = name,
            CommandLine = process.Arguments is { } arguments ? string.Join(' ', arguments) : null,
            CreationDate = process.Started?.LocalDateTime,
            CSName = host,
            ExecutablePath = process.Path,
            Handle = process.Id.ToString(CultureInfo.InvariantCulture),
            HandleCount = process.Usage?.OpenFiles,
            KernelModeTime = (ulong?)process.Usage?.KernelTime.Ticks,
            Name = name,
            PageFaults = process.Usage?.PageFaults,
            ParentProcessId = (uint)process.ParentId,
            Priority = process.Usage?.Priority,
            ProcessId = (uint)process.Id,
            SessionId = (uint?)process.SessionId,
            ThreadCount = process.Usage?.Threads,
            UserModeTime = (ulong?)process.Usage?.UserTime.Ticks,
            VirtualSize = process.Usage?.VirtualSize,
            WorkingSetSize = process.Usage?.ResidentSize,
        };
    }
}

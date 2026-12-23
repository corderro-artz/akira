namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Reads <see cref="ServiceSnapshot"/> from the daemons that launchd manages. A service counts as
/// running if launchd has started a process with its program. If other services use the same
/// program, its state is unknown.
/// </summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class ServiceSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<ServiceSnapshot[]>(system)
{
    /// <summary>The process ID of launchd, which starts all services.</summary>
    private const int LaunchdId = 1;

    /// <summary>Accounts of people have this ID or a higher one. What they run is not a service.</summary>
    private const uint FirstPersonalUserId = 500;

    /// <inheritdoc />
    protected override string SourceName => "launchd";

    /// <inheritdoc />
    private protected override ServiceSnapshot[] Read(MacOSReader reader)
    {
        // What the user or an installer turned on or off, by name.
        var disabled = reader.PropertyList("/var/db/com.apple.xpc.launchd/disabled.plist");
        var running = reader.System.GetProcesses(includeArguments: false)
            .Where(p => p is { ParentId: LaunchdId, Path: not null, UserId: null or < FirstPersonalUserId })
            // launchd starts more copies of some programs for other accounts, after the service itself.
            .OrderBy(p => p.Started)
            .ToLookup(p => p.Path);
        var host = reader.HostName;
        return [.. LaunchJobs.Read(reader, "/System/Library/LaunchDaemons")
            .Concat(LaunchJobs.Read(reader, "/Library/LaunchDaemons"))
            .GroupBy(job => job.Program is { } program ? reader.System.ResolvePath(program) : null)
            .SelectMany(jobs => jobs.Select(job =>
            {
                var process = running[jobs.Key].FirstOrDefault();
                var known = process is null || jobs.Count() == 1;
                return Map(job, disabled?.Flag(job.Label) ?? job.Disabled, known, process, host);
            }))
            .OrderBy(service => service.Name, StringComparer.Ordinal)];
    }

    /// <summary>Converts one job.</summary>
    /// <param name="job">The job.</param>
    /// <param name="disabled">Whether the user or its property list disabled it.</param>
    /// <param name="known">Whether it is clear which job the process belongs to.</param>
    /// <param name="process">Its process, or <c>null</c> if it is not running.</param>
    /// <param name="host">The name of the computer.</param>
    /// <returns>The snapshot.</returns>
    private static ServiceSnapshot Map(LaunchJob job, bool disabled, bool known, ProcessInfo? process, string? host) => new()
    {
        Caption = job.Label,
        DisplayName = job.Label,
        Name = job.Label,
        PathName = job.Command,
        ProcessId = known ? (uint?)process?.Id : null,
        Started = known ? process is not null : null,
        StartMode = disabled ? "Disabled" : job.StartsAutomatically ? "Auto" : "Manual",
        StartName = job.User ?? "root",
        State = !known ? "Unknown" : process is null ? "Stopped" : "Running",
        SystemName = host,
    };
}

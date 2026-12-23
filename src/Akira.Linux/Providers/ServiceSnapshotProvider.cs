namespace Vaporsoft.Akira.Linux;

/// <summary>
/// Reads <see cref="ServiceSnapshot"/> from the systemd unit files, and which services have
/// running processes from the control groups. Settings changed by drop-in files are not applied.
/// </summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class ServiceSnapshotProvider(ILinuxSystem? system = null) : LinuxSnapshotProvider<ServiceSnapshot[]>(system)
{
    /// <summary>
    /// Where units are, highest priority first: a unit in /etc replaces one of the same name in
    /// /usr/lib.
    /// </summary>
    private static readonly string[] UnitDirectories =
    [
        "/etc/systemd/system", "/run/systemd/system", "/usr/local/lib/systemd/system",
        "/usr/lib/systemd/system", "/lib/systemd/system",
    ];

    /// <inheritdoc />
    protected override string SourceName => "systemd";

    /// <inheritdoc />
    private protected override ServiceSnapshot[] Read(LinuxReader reader)
    {
        // This directory exists only while systemd manages the system.
        reader.RequireDirectory("/run/systemd/system");

        var units = new SortedDictionary<string, string>(StringComparer.Ordinal);
        var started = new HashSet<string>(StringComparer.Ordinal);
        foreach (var directory in UnitDirectories)
        {
            foreach (var entry in reader.List(directory))
            {
                if (IsService(entry))
                    units.TryAdd(entry, $"{directory}/{entry}");
                else if (entry.EndsWith(".wants", StringComparison.Ordinal) || entry.EndsWith(".requires", StringComparison.Ordinal))
                    started.UnionWith(reader.List($"{directory}/{entry}").Where(IsService));
            }
        }

        var running = Running(reader);
        // Instances such as getty@tty1.service have no file of their own.
        foreach (var instance in started.Concat(running.Keys).Where(name => name.Contains('@')))
        {
            if (units.TryGetValue(instance[..(instance.IndexOf('@') + 1)] + ".service", out var template))
                units.TryAdd(instance, template);
        }

        var host = reader.HostName;
        return [.. units
            .Where(unit => !unit.Key.Contains("@.", StringComparison.Ordinal) && !IsAlias(reader, unit.Key, unit.Value))
            .Select(unit => Map(reader, unit.Key, unit.Value, started, running, host))];
    }

    /// <summary>Returns whether a unit of systemd is a service.</summary>
    /// <param name="name">The file name of the unit.</param>
    /// <returns>Whether it is a service.</returns>
    private static bool IsService(string name) => name.EndsWith(".service", StringComparison.Ordinal);

    /// <summary>
    /// Returns whether a unit is a second name of another one. It then links to a unit with another
    /// name. A disabled ("masked") unit links to /dev/null instead.
    /// </summary>
    /// <param name="reader">Reads the link.</param>
    /// <param name="name">The file name of the unit.</param>
    /// <param name="path">Full path of the unit.</param>
    /// <returns>Whether it is an alias.</returns>
    private static bool IsAlias(LinuxReader reader, string name, string path) =>
        !name.Contains('@') && reader.LinkName(path) is { } target && target != name && target != "null";

    /// <summary>Reads one service.</summary>
    /// <param name="reader">Reads the files.</param>
    /// <param name="name">The file name of the unit.</param>
    /// <param name="path">Full path of the unit.</param>
    /// <param name="started">The units that start with the system.</param>
    /// <param name="running">The services that <see cref="Running"/> returned.</param>
    /// <param name="host">The name of the computer.</param>
    /// <returns>The snapshot.</returns>
    private static ServiceSnapshot Map(
        LinuxReader reader, string name, string path, HashSet<string> started,
        Dictionary<string, uint?> running, string? host)
    {
        var settings = reader.KeyValues(path, '=');
        var active = running.TryGetValue(name, out var processId);
        var description = settings.Get("Description");
        return new ServiceSnapshot
        {
            Caption = description ?? name,
            Description = description,
            DisplayName = description ?? name,
            Name = name[..^".service".Length],
            // Prefixes such as - and @ tell systemd how to run the command.
            PathName = settings.Get("ExecStart")?.TrimStart('-', '@', ':', '+', '!', '|'),
            ProcessId = processId,
            ServiceType = settings.Get("Type"),
            Started = active,
            StartMode = reader.LinkName(path) == "null" ? "Disabled" : started.Contains(name) ? "Auto" : "Manual",
            StartName = settings.Get("User") ?? "root",
            State = active ? "Running" : "Stopped",
            SystemName = host,
        };
    }

    /// <summary>Returns the services that have a control group, with their lowest process ID.</summary>
    /// <param name="reader">Reads the control groups.</param>
    /// <returns>The process IDs, by service.</returns>
    private static Dictionary<string, uint?> Running(LinuxReader reader)
    {
        var services = new Dictionary<string, uint?>(StringComparer.Ordinal);
        // The second path is where control groups version 1 keeps them.
        string[] roots = ["/sys/fs/cgroup/system.slice", "/sys/fs/cgroup/systemd/system.slice"];
        foreach (var root in roots)
        {
            Add(root);
            foreach (var slice in reader.List(root).Where(n => n.EndsWith(".slice", StringComparison.Ordinal)))
                Add($"{root}/{slice}");
        }

        return services;

        uint? FirstProcess(string group) =>
            Parse.UInt(reader.Lines($"{group}/cgroup.procs").Select(Parse.Number).Min());

        void Add(string directory)
        {
            foreach (var name in reader.List(directory).Where(IsService))
            {
                var group = $"{directory}/{name}";
                // Some services, such as systemd-udevd, keep their processes in groups of their own.
                services.TryAdd(name, FirstProcess(group)
                    ?? reader.List(group).Select(child => FirstProcess($"{group}/{child}")).Min());
            }
        }
    }
}

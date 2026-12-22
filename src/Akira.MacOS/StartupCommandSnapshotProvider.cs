namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Reads <see cref="StartupCommandSnapshot"/> from the launch agents shared by all users, and those
/// of each account. Leaves out the agents of macOS itself. Login items are not available.
/// </summary>
/// <param name="system">The system to read.</param>
public sealed class StartupCommandSnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<StartupCommandSnapshot[]>(system)
{
    private const string AllUsers = "/Library/LaunchAgents";

    /// <inheritdoc />
    protected override string SourceName => AllUsers;

    private protected override StartupCommandSnapshot[] Read(MacOSReader reader) =>
        [.. Entries(reader, AllUsers, "Public"),
            .. reader.System.GetUsers().SelectMany(u => Entries(reader, u.Home.TrimEnd('/') + AllUsers, u.Name))];

    private static IEnumerable<StartupCommandSnapshot> Entries(MacOSReader reader, string directory, string user) =>
        from job in LaunchJobs.Read(reader, directory)
        where !job.Disabled && job.Command is not null
        select new StartupCommandSnapshot
        {
            Caption = job.Label,
            Command = job.Command,
            Description = job.Label,
            Location = job.File,
            Name = job.Label,
            User = user,
        };
}

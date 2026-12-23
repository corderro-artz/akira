namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Reads <see cref="StartupCommandSnapshot"/> from the launch agents shared by all users, and those
/// of each account. Leaves out the agents of macOS itself. Login items are not available.
/// </summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class StartupCommandSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<StartupCommandSnapshot[]>(system)
{
    /// <summary>The directory with the programs that start for every user.</summary>
    private const string AllUsers = "/Library/LaunchAgents";

    /// <inheritdoc />
    protected override string SourceName => AllUsers;

    /// <inheritdoc />
    private protected override StartupCommandSnapshot[] Read(MacOSReader reader) =>
        [.. Entries(reader, AllUsers, "Public"),
            .. reader.System.GetUsers().SelectMany(u => Entries(reader, u.Home.TrimEnd('/') + AllUsers, u.Name))];

    /// <summary>Reads the jobs in one directory.</summary>
    /// <param name="reader">Reads the files.</param>
    /// <param name="directory">Full path of the directory.</param>
    /// <param name="user">Who the jobs are for.</param>
    /// <returns>One snapshot for each program that starts.</returns>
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

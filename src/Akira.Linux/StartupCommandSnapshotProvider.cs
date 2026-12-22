namespace Vaporsoft.Akira.Linux;

/// <summary>
/// Reads <see cref="StartupCommandSnapshot"/> from the desktop autostart entries shared by all
/// users, and those of each local account. Without root, only those of the current user are available.
/// </summary>
/// <param name="system">The system to read.</param>
public sealed class StartupCommandSnapshotProvider(ILinuxSystem system)
    : LinuxSnapshotProvider<StartupCommandSnapshot[]>(system)
{
    private const string AllUsers = "/etc/xdg/autostart";

    /// <inheritdoc />
    protected override string SourceName => AllUsers;

    private protected override StartupCommandSnapshot[] Read(LinuxReader reader) =>
        [.. Entries(reader, AllUsers, "Public"),
            .. Accounts.Read(reader).SelectMany(a => Entries(reader, $"{a.Home}/.config/autostart", a.Name))];

    private static IEnumerable<StartupCommandSnapshot> Entries(LinuxReader reader, string directory, string user) =>
        from file in reader.List(directory)
        where file.EndsWith(".desktop", StringComparison.Ordinal)
        let path = $"{directory}/{file}"
        let settings = reader.KeyValues(path, '=')
        where settings.Get("Hidden") != "true" && settings.Get("Exec") is not null
        let name = settings.Get("Name")
        select new StartupCommandSnapshot
        {
            Caption = name,
            Command = settings.Get("Exec"),
            Description = settings.Get("Comment") ?? name,
            Location = path,
            Name = name,
            User = user,
        };
}

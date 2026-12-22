using System.Globalization;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="UserAccountSnapshot"/> for each account, including those of the system.</summary>
/// <param name="system">The system to read.</param>
public sealed class UserAccountSnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<UserAccountSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "getpwent";

    private protected override UserAccountSnapshot[] Read(MacOSReader reader)
    {
        var host = reader.HostName;
        return [.. reader.System.GetUsers().Select(user => new UserAccountSnapshot
        {
            Caption = user.Name,
            Description = user.FullName.Length > 0 ? user.FullName : null,
            Domain = host,
            FullName = user.FullName.Length > 0 ? user.FullName : null,
            Name = user.Name,
            SID = user.Id.ToString(CultureInfo.InvariantCulture),
        })];
    }
}

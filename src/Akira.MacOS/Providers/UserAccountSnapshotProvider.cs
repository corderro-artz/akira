using System.Globalization;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="UserAccountSnapshot"/> for each account, including those of the system.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class UserAccountSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<UserAccountSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "getpwent";

    /// <inheritdoc />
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
            Sid = user.Id.ToString(CultureInfo.InvariantCulture),
        })];
    }
}

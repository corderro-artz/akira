namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="UserAccountSnapshot"/> from the local accounts in /etc/passwd.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class UserAccountSnapshotProvider(ILinuxSystem? system = null)
    : LinuxSnapshotProvider<UserAccountSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Accounts.Source;

    /// <inheritdoc />
    private protected override UserAccountSnapshot[] Read(LinuxReader reader)
    {
        var host = reader.HostName;
        return [.. from account in Accounts.Read(reader)
                   let fullName = account.Comment.Split(',')[0]
                   select new UserAccountSnapshot
                   {
                       Caption = account.Name,
                       Description = account.Comment.Length > 0 ? account.Comment : null,
                       Domain = host,
                       FullName = fullName.Length > 0 ? fullName : null,
                       LocalAccount = true,
                       Name = account.Name,
                       Sid = account.Id,
                   }];
    }
}

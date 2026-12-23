namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="UserAccountSnapshot"/>. Queries Win32_UserAccount.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class UserAccountSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<UserAccountSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_UserAccount";

    /// <inheritdoc />
    protected override UserAccountSnapshot Map(WmiRow row) => new()
    {
        AccountType = row.GetUInt32("AccountType"),
        Caption = row.GetString("Caption"),
        Description = row.GetString("Description"),
        Disabled = row.GetBoolean("Disabled"),
        Domain = row.GetString("Domain"),
        FullName = row.GetString("FullName"),
        InstallDate = row.GetDateTime("InstallDate"),
        LocalAccount = row.GetBoolean("LocalAccount"),
        Lockout = row.GetBoolean("Lockout"),
        Name = row.GetString("Name"),
        PasswordChangeable = row.GetBoolean("PasswordChangeable"),
        PasswordExpires = row.GetBoolean("PasswordExpires"),
        PasswordRequired = row.GetBoolean("PasswordRequired"),
        Sid = row.GetString("SID"),
        SidType = row.GetEnum<SidType>("SIDType"),
        Status = row.GetString("Status"),
    };
}

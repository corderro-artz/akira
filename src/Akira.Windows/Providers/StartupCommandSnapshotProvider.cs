namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="StartupCommandSnapshot"/>. Queries Win32_StartupCommand.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class StartupCommandSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<StartupCommandSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_StartupCommand";

    /// <inheritdoc />
    protected override StartupCommandSnapshot Map(WmiRow row) => new()
    {
        Caption = row.GetString("Caption"),
        Command = row.GetString("Command"),
        Description = row.GetString("Description"),
        Location = row.GetString("Location"),
        Name = row.GetString("Name"),
        SettingId = row.GetString("SettingID"),
        User = row.GetString("User"),
        UserSid = row.GetString("UserSID"),
    };
}

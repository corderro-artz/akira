namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="EnvironmentVariableSnapshot"/>. Queries Win32_Environment.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
/// <param name="includeValues">Whether to include variable values, which can contain secrets.</param>
public sealed class EnvironmentVariableSnapshotProvider(IWmiQueryExecutor? executor = null, bool includeValues = false)
    : WmiCollectionSnapshotProvider<EnvironmentVariableSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_Environment";

    /// <inheritdoc />
    protected override EnvironmentVariableSnapshot Map(WmiRow row) => new()
    {
        Caption = row.GetString("Caption"),
        Description = row.GetString("Description"),
        InstallDate = row.GetDateTime("InstallDate"),
        Name = row.GetString("Name"),
        Status = row.GetString("Status"),
        SystemVariable = row.GetBoolean("SystemVariable"),
        UserName = row.GetString("UserName"),
        VariableValue = includeValues ? row.GetString("VariableValue") : null,
    };
}

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="ServiceSnapshot"/>. Queries Win32_Service.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class ServiceSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<ServiceSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_Service";

    /// <inheritdoc />
    protected override ServiceSnapshot Map(WmiRow row) => new()
    {
        AcceptPause = row.GetBoolean("AcceptPause"),
        AcceptStop = row.GetBoolean("AcceptStop"),
        Caption = row.GetString("Caption"),
        CheckPoint = row.GetUInt32("CheckPoint"),
        CreationClassName = row.GetString("CreationClassName"),
        DelayedAutoStart = row.GetBoolean("DelayedAutoStart"),
        Description = row.GetString("Description"),
        DesktopInteract = row.GetBoolean("DesktopInteract"),
        DisplayName = row.GetString("DisplayName"),
        ErrorControl = row.GetString("ErrorControl"),
        ExitCode = row.GetUInt32("ExitCode"),
        InstallDate = row.GetDateTime("InstallDate"),
        Name = row.GetString("Name"),
        PathName = row.GetString("PathName"),
        ProcessId = row.GetUInt32("ProcessId"),
        ServiceSpecificExitCode = row.GetUInt32("ServiceSpecificExitCode"),
        ServiceType = row.GetString("ServiceType"),
        Started = row.GetBoolean("Started"),
        StartMode = row.GetString("StartMode"),
        StartName = row.GetString("StartName"),
        State = row.GetString("State"),
        Status = row.GetString("Status"),
        SystemCreationClassName = row.GetString("SystemCreationClassName"),
        SystemName = row.GetString("SystemName"),
        TagId = row.GetUInt32("TagId"),
        WaitHint = row.GetUInt32("WaitHint"),
    };
}

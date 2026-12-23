namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="FanSnapshot"/>. Queries Win32_Fan.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class FanSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<FanSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_Fan";

    /// <inheritdoc />
    protected override FanSnapshot Map(WmiRow row) => new()
    {
        ActiveCooling = row.GetBoolean("ActiveCooling"),
        Availability = row.GetEnum<Availability>("Availability"),
        Caption = row.GetString("Caption"),
        ConfigManagerErrorCode = row.GetEnum<DeviceProblem>("ConfigManagerErrorCode"),
        ConfigManagerUserConfig = row.GetBoolean("ConfigManagerUserConfig"),
        CreationClassName = row.GetString("CreationClassName"),
        Description = row.GetString("Description"),
        DesiredSpeed = row.GetUInt64("DesiredSpeed"),
        DeviceId = row.GetString("DeviceID"),
        ErrorCleared = row.GetBoolean("ErrorCleared"),
        ErrorDescription = row.GetString("ErrorDescription"),
        InstallDate = row.GetDateTime("InstallDate"),
        LastErrorCode = row.GetUInt32("LastErrorCode"),
        Name = row.GetString("Name"),
        PnpDeviceId = row.GetString("PNPDeviceID"),
        PowerManagementCapabilities = row.GetEnumArray<PowerManagementCapability>("PowerManagementCapabilities"),
        PowerManagementSupported = row.GetBoolean("PowerManagementSupported"),
        Status = row.GetString("Status"),
        StatusInfo = row.GetEnum<StatusInfo>("StatusInfo"),
        SystemCreationClassName = row.GetString("SystemCreationClassName"),
        SystemName = row.GetString("SystemName"),
        VariableSpeed = row.GetBoolean("VariableSpeed"),
    };
}

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="DesktopMonitorSnapshot"/>. Queries Win32_DesktopMonitor.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class DesktopMonitorSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<DesktopMonitorSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_DesktopMonitor";

    /// <inheritdoc />
    protected override DesktopMonitorSnapshot Map(WmiRow row) => new()
    {
        Availability = row.GetEnum<Availability>("Availability"),
        Bandwidth = row.GetUInt32("Bandwidth"),
        Caption = row.GetString("Caption"),
        ConfigManagerErrorCode = row.GetEnum<DeviceProblem>("ConfigManagerErrorCode"),
        ConfigManagerUserConfig = row.GetBoolean("ConfigManagerUserConfig"),
        CreationClassName = row.GetString("CreationClassName"),
        Description = row.GetString("Description"),
        DeviceId = row.GetString("DeviceID"),
        DisplayType = row.GetEnum<DisplayType>("DisplayType"),
        ErrorCleared = row.GetBoolean("ErrorCleared"),
        ErrorDescription = row.GetString("ErrorDescription"),
        InstallDate = row.GetDateTime("InstallDate"),
        IsLocked = row.GetBoolean("IsLocked"),
        LastErrorCode = row.GetUInt32("LastErrorCode"),
        MonitorManufacturer = row.GetString("MonitorManufacturer"),
        MonitorType = row.GetString("MonitorType"),
        Name = row.GetString("Name"),
        PixelsPerXLogicalInch = row.GetUInt32("PixelsPerXLogicalInch"),
        PixelsPerYLogicalInch = row.GetUInt32("PixelsPerYLogicalInch"),
        PnpDeviceId = row.GetString("PNPDeviceID"),
        PowerManagementCapabilities = row.GetEnumArray<PowerManagementCapability>("PowerManagementCapabilities"),
        PowerManagementSupported = row.GetBoolean("PowerManagementSupported"),
        ScreenHeight = row.GetUInt32("ScreenHeight"),
        ScreenWidth = row.GetUInt32("ScreenWidth"),
        Status = row.GetString("Status"),
        StatusInfo = row.GetEnum<StatusInfo>("StatusInfo"),
        SystemCreationClassName = row.GetString("SystemCreationClassName"),
        SystemName = row.GetString("SystemName"),
    };
}

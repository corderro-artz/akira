namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="BatterySnapshot"/>. Queries Win32_Battery.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class BatterySnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<BatterySnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_Battery";

    /// <inheritdoc />
    protected override BatterySnapshot Map(WmiRow row) => new()
    {
        Availability = row.GetEnum<Availability>("Availability"),
        BatteryRechargeTime = row.GetUInt32("BatteryRechargeTime"),
        BatteryStatus = row.GetEnum<BatteryStatus>("BatteryStatus"),
        Caption = row.GetString("Caption"),
        Chemistry = row.GetEnum<BatteryChemistry>("Chemistry"),
        ConfigManagerErrorCode = row.GetEnum<DeviceProblem>("ConfigManagerErrorCode"),
        ConfigManagerUserConfig = row.GetBoolean("ConfigManagerUserConfig"),
        CreationClassName = row.GetString("CreationClassName"),
        Description = row.GetString("Description"),
        DesignCapacity = row.GetUInt32("DesignCapacity"),
        DesignVoltage = row.GetUInt64("DesignVoltage"),
        DeviceId = row.GetString("DeviceID"),
        ErrorCleared = row.GetBoolean("ErrorCleared"),
        ErrorDescription = row.GetString("ErrorDescription"),
        EstimatedChargeRemaining = row.GetUInt16("EstimatedChargeRemaining"),
        EstimatedRunTime = row.GetUInt32("EstimatedRunTime"),
        ExpectedBatteryLife = row.GetUInt32("ExpectedBatteryLife"),
        ExpectedLife = row.GetUInt32("ExpectedLife"),
        FullChargeCapacity = row.GetUInt32("FullChargeCapacity"),
        InstallDate = row.GetDateTime("InstallDate"),
        LastErrorCode = row.GetUInt32("LastErrorCode"),
        MaxRechargeTime = row.GetUInt32("MaxRechargeTime"),
        Name = row.GetString("Name"),
        PnpDeviceId = row.GetString("PNPDeviceID"),
        PowerManagementCapabilities = row.GetEnumArray<PowerManagementCapability>("PowerManagementCapabilities"),
        PowerManagementSupported = row.GetBoolean("PowerManagementSupported"),
        SmartBatteryVersion = row.GetString("SmartBatteryVersion"),
        Status = row.GetString("Status"),
        StatusInfo = row.GetEnum<StatusInfo>("StatusInfo"),
        SystemCreationClassName = row.GetString("SystemCreationClassName"),
        SystemName = row.GetString("SystemName"),
        TimeOnBattery = row.GetUInt32("TimeOnBattery"),
        TimeToFullCharge = row.GetUInt32("TimeToFullCharge"),
    };
}

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="SoundDeviceSnapshot"/>. Queries Win32_SoundDevice.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class SoundDeviceSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<SoundDeviceSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_SoundDevice";

    /// <inheritdoc />
    protected override SoundDeviceSnapshot Map(WmiRow row) => new()
    {
        Availability = row.GetEnum<Availability>("Availability"),
        Caption = row.GetString("Caption"),
        ConfigManagerErrorCode = row.GetEnum<DeviceProblem>("ConfigManagerErrorCode"),
        ConfigManagerUserConfig = row.GetBoolean("ConfigManagerUserConfig"),
        CreationClassName = row.GetString("CreationClassName"),
        Description = row.GetString("Description"),
        DeviceId = row.GetString("DeviceID"),
        DmaBufferSize = row.GetKilobytes("DMABufferSize"),
        ErrorCleared = row.GetBoolean("ErrorCleared"),
        ErrorDescription = row.GetString("ErrorDescription"),
        InstallDate = row.GetDateTime("InstallDate"),
        LastErrorCode = row.GetUInt32("LastErrorCode"),
        Manufacturer = row.GetString("Manufacturer"),
        Mpu401Address = row.GetUInt32("MPU401Address"),
        Name = row.GetString("Name"),
        PnpDeviceId = row.GetString("PNPDeviceID"),
        PowerManagementCapabilities = row.GetEnumArray<PowerManagementCapability>("PowerManagementCapabilities"),
        PowerManagementSupported = row.GetBoolean("PowerManagementSupported"),
        ProductName = row.GetString("ProductName"),
        Status = row.GetString("Status"),
        StatusInfo = row.GetEnum<StatusInfo>("StatusInfo"),
        SystemCreationClassName = row.GetString("SystemCreationClassName"),
        SystemName = row.GetString("SystemName"),
    };
}

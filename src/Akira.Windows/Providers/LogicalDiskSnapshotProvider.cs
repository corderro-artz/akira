namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="LogicalDiskSnapshot"/>. Queries Win32_LogicalDisk.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class LogicalDiskSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<LogicalDiskSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_LogicalDisk";

    /// <inheritdoc />
    protected override LogicalDiskSnapshot Map(WmiRow row) => new()
    {
        Access = row.GetEnum<StorageAccess>("Access"),
        Availability = row.GetEnum<Availability>("Availability"),
        BlockSize = row.GetUInt64("BlockSize"),
        Caption = row.GetString("Caption"),
        Compressed = row.GetBoolean("Compressed"),
        ConfigManagerErrorCode = row.GetEnum<DeviceProblem>("ConfigManagerErrorCode"),
        ConfigManagerUserConfig = row.GetBoolean("ConfigManagerUserConfig"),
        CreationClassName = row.GetString("CreationClassName"),
        Description = row.GetString("Description"),
        DeviceId = row.GetString("DeviceID"),
        DriveType = row.GetEnum<DriveType>("DriveType"),
        ErrorCleared = row.GetBoolean("ErrorCleared"),
        ErrorDescription = row.GetString("ErrorDescription"),
        ErrorMethodology = row.GetString("ErrorMethodology"),
        FileSystem = row.GetString("FileSystem"),
        FreeSpace = row.GetUInt64("FreeSpace"),
        InstallDate = row.GetDateTime("InstallDate"),
        LastErrorCode = row.GetUInt32("LastErrorCode"),
        MaximumComponentLength = row.GetUInt32("MaximumComponentLength"),
        MediaType = row.GetUInt32("MediaType"),
        Name = row.GetString("Name"),
        NumberOfBlocks = row.GetUInt64("NumberOfBlocks"),
        PnpDeviceId = row.GetString("PNPDeviceID"),
        PowerManagementCapabilities = row.GetEnumArray<PowerManagementCapability>("PowerManagementCapabilities"),
        PowerManagementSupported = row.GetBoolean("PowerManagementSupported"),
        ProviderName = row.GetString("ProviderName"),
        Purpose = row.GetString("Purpose"),
        QuotasDisabled = row.GetBoolean("QuotasDisabled"),
        QuotasIncomplete = row.GetBoolean("QuotasIncomplete"),
        QuotasRebuilding = row.GetBoolean("QuotasRebuilding"),
        Size = row.GetUInt64("Size"),
        Status = row.GetString("Status"),
        StatusInfo = row.GetEnum<StatusInfo>("StatusInfo"),
        SupportsDiskQuotas = row.GetBoolean("SupportsDiskQuotas"),
        SupportsFileBasedCompression = row.GetBoolean("SupportsFileBasedCompression"),
        SystemCreationClassName = row.GetString("SystemCreationClassName"),
        SystemName = row.GetString("SystemName"),
        VolumeDirty = row.GetBoolean("VolumeDirty"),
        VolumeName = row.GetString("VolumeName"),
        VolumeSerialNumber = row.GetString("VolumeSerialNumber"),
    };
}

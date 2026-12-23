namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="VolumeSnapshot"/>. Queries Win32_Volume.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class VolumeSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<VolumeSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_Volume";

    /// <inheritdoc />
    protected override VolumeSnapshot Map(WmiRow row) => new()
    {
        Access = row.GetEnum<StorageAccess>("Access"),
        Automount = row.GetBoolean("Automount"),
        Availability = row.GetEnum<Availability>("Availability"),
        BlockSize = row.GetUInt64("BlockSize"),
        BootVolume = row.GetBoolean("BootVolume"),
        Capacity = row.GetUInt64("Capacity"),
        Caption = row.GetString("Caption"),
        Compressed = row.GetBoolean("Compressed"),
        ConfigManagerErrorCode = row.GetEnum<DeviceProblem>("ConfigManagerErrorCode"),
        ConfigManagerUserConfig = row.GetBoolean("ConfigManagerUserConfig"),
        CreationClassName = row.GetString("CreationClassName"),
        Description = row.GetString("Description"),
        DeviceId = row.GetString("DeviceID"),
        DirtyBitSet = row.GetBoolean("DirtyBitSet"),
        DriveLetter = row.GetString("DriveLetter"),
        DriveType = row.GetEnum<DriveType>("DriveType"),
        ErrorCleared = row.GetBoolean("ErrorCleared"),
        ErrorDescription = row.GetString("ErrorDescription"),
        ErrorMethodology = row.GetString("ErrorMethodology"),
        FileSystem = row.GetString("FileSystem"),
        FreeSpace = row.GetUInt64("FreeSpace"),
        IndexingEnabled = row.GetBoolean("IndexingEnabled"),
        InstallDate = row.GetDateTime("InstallDate"),
        Label = row.GetString("Label"),
        LastErrorCode = row.GetUInt32("LastErrorCode"),
        MaximumFileNameLength = row.GetUInt32("MaximumFileNameLength"),
        Name = row.GetString("Name"),
        NumberOfBlocks = row.GetUInt64("NumberOfBlocks"),
        PageFilePresent = row.GetBoolean("PageFilePresent"),
        PnpDeviceId = row.GetString("PNPDeviceID"),
        PowerManagementCapabilities = row.GetEnumArray<PowerManagementCapability>("PowerManagementCapabilities"),
        PowerManagementSupported = row.GetBoolean("PowerManagementSupported"),
        Purpose = row.GetString("Purpose"),
        QuotasEnabled = row.GetBoolean("QuotasEnabled"),
        QuotasIncomplete = row.GetBoolean("QuotasIncomplete"),
        QuotasRebuilding = row.GetBoolean("QuotasRebuilding"),
        SerialNumber = row.GetUInt32("SerialNumber"),
        Status = row.GetString("Status"),
        StatusInfo = row.GetEnum<StatusInfo>("StatusInfo"),
        SupportsDiskQuotas = row.GetBoolean("SupportsDiskQuotas"),
        SupportsFileBasedCompression = row.GetBoolean("SupportsFileBasedCompression"),
        SystemCreationClassName = row.GetString("SystemCreationClassName"),
        SystemName = row.GetString("SystemName"),
        SystemVolume = row.GetBoolean("SystemVolume"),
    };
}

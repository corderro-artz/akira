namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="DiskPartitionSnapshot"/>. Queries Win32_DiskPartition.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class DiskPartitionSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<DiskPartitionSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_DiskPartition";

    /// <inheritdoc />
    protected override DiskPartitionSnapshot Map(WmiRow row) => new()
    {
        AdditionalAvailability = row.GetUInt16("AdditionalAvailability"),
        Access = row.GetEnum<StorageAccess>("Access"),
        Availability = row.GetEnum<Availability>("Availability"),
        BlockSize = row.GetUInt64("BlockSize"),
        Bootable = row.GetBoolean("Bootable"),
        BootPartition = row.GetBoolean("BootPartition"),
        Caption = row.GetString("Caption"),
        ConfigManagerErrorCode = row.GetEnum<DeviceProblem>("ConfigManagerErrorCode"),
        ConfigManagerUserConfig = row.GetBoolean("ConfigManagerUserConfig"),
        CreationClassName = row.GetString("CreationClassName"),
        Description = row.GetString("Description"),
        DeviceId = row.GetString("DeviceID"),
        DiskIndex = row.GetUInt32("DiskIndex"),
        ErrorCleared = row.GetBoolean("ErrorCleared"),
        ErrorDescription = row.GetString("ErrorDescription"),
        ErrorMethodology = row.GetString("ErrorMethodology"),
        HiddenSectors = row.GetUInt32("HiddenSectors"),
        IdentifyingDescriptions = row.GetStringArray("IdentifyingDescriptions"),
        Index = row.GetUInt32("Index"),
        InstallDate = row.GetDateTime("InstallDate"),
        LastErrorCode = row.GetUInt32("LastErrorCode"),
        MaxQuiesceTime = row.GetUInt64("MaxQuiesceTime"),
        Name = row.GetString("Name"),
        NumberOfBlocks = row.GetUInt64("NumberOfBlocks"),
        OtherIdentifyingInfo = row.GetUInt64("OtherIdentifyingInfo"),
        PnpDeviceId = row.GetString("PNPDeviceID"),
        PowerManagementCapabilities = row.GetEnumArray<PowerManagementCapability>("PowerManagementCapabilities"),
        PowerManagementSupported = row.GetBoolean("PowerManagementSupported"),
        PowerOnHours = row.GetUInt64("PowerOnHours"),
        PrimaryPartition = row.GetBoolean("PrimaryPartition"),
        Purpose = row.GetString("Purpose"),
        RewritePartition = row.GetBoolean("RewritePartition"),
        Size = row.GetUInt64("Size"),
        StartingOffset = row.GetUInt64("StartingOffset"),
        Status = row.GetString("Status"),
        StatusInfo = row.GetEnum<StatusInfo>("StatusInfo"),
        SystemCreationClassName = row.GetString("SystemCreationClassName"),
        SystemName = row.GetString("SystemName"),
        TotalPowerOnHours = row.GetUInt64("TotalPowerOnHours"),
        Type = row.GetString("Type"),
    };
}

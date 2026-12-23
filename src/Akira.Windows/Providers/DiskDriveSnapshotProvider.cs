namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="DiskDriveSnapshot"/>. Queries Win32_DiskDrive.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class DiskDriveSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<DiskDriveSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_DiskDrive";

    /// <inheritdoc />
    protected override DiskDriveSnapshot Map(WmiRow row) => new()
    {
        Availability = row.GetEnum<Availability>("Availability"),
        BytesPerSector = row.GetUInt32("BytesPerSector"),
        Capabilities = row.GetEnumArray<DiskCapability>("Capabilities"),
        CapabilityDescriptions = row.GetStringArray("CapabilityDescriptions"),
        Caption = row.GetString("Caption"),
        CompressionMethod = row.GetString("CompressionMethod"),
        ConfigManagerErrorCode = row.GetEnum<DeviceProblem>("ConfigManagerErrorCode"),
        ConfigManagerUserConfig = row.GetBoolean("ConfigManagerUserConfig"),
        CreationClassName = row.GetString("CreationClassName"),
        DefaultBlockSize = row.GetUInt64("DefaultBlockSize"),
        Description = row.GetString("Description"),
        DeviceId = row.GetString("DeviceID"),
        ErrorCleared = row.GetBoolean("ErrorCleared"),
        ErrorDescription = row.GetString("ErrorDescription"),
        ErrorMethodology = row.GetString("ErrorMethodology"),
        FirmwareRevision = row.GetString("FirmwareRevision"),
        Index = row.GetUInt32("Index"),
        InstallDate = row.GetDateTime("InstallDate"),
        InterfaceType = row.GetString("InterfaceType"),
        LastErrorCode = row.GetUInt32("LastErrorCode"),
        Manufacturer = row.GetString("Manufacturer"),
        MaxBlockSize = row.GetUInt64("MaxBlockSize"),
        MaxMediaSize = row.GetKilobytes("MaxMediaSize"),
        MediaLoaded = row.GetBoolean("MediaLoaded"),
        MediaType = row.GetString("MediaType"),
        MinBlockSize = row.GetUInt64("MinBlockSize"),
        Model = row.GetString("Model"),
        Name = row.GetString("Name"),
        NeedsCleaning = row.GetBoolean("NeedsCleaning"),
        NumberOfMediaSupported = row.GetUInt32("NumberOfMediaSupported"),
        Partitions = row.GetUInt32("Partitions"),
        PnpDeviceId = row.GetString("PNPDeviceID"),
        PowerManagementCapabilities = row.GetEnumArray<PowerManagementCapability>("PowerManagementCapabilities"),
        PowerManagementSupported = row.GetBoolean("PowerManagementSupported"),
        ScsiBus = row.GetUInt32("SCSIBus"),
        ScsiLogicalUnit = row.GetUInt16("SCSILogicalUnit"),
        ScsiPort = row.GetUInt16("SCSIPort"),
        ScsiTargetId = row.GetUInt16("SCSITargetId"),
        SectorsPerTrack = row.GetUInt32("SectorsPerTrack"),
        SerialNumber = row.GetString("SerialNumber"),
        Signature = row.GetUInt32("Signature"),
        Size = row.GetUInt64("Size"),
        Status = row.GetString("Status"),
        StatusInfo = row.GetEnum<StatusInfo>("StatusInfo"),
        SystemCreationClassName = row.GetString("SystemCreationClassName"),
        SystemName = row.GetString("SystemName"),
        TotalCylinders = row.GetUInt64("TotalCylinders"),
        TotalHeads = row.GetUInt32("TotalHeads"),
        TotalSectors = row.GetUInt64("TotalSectors"),
        TotalTracks = row.GetUInt64("TotalTracks"),
        TracksPerCylinder = row.GetUInt32("TracksPerCylinder"),
    };
}

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="PhysicalMemorySnapshot"/>. Queries Win32_PhysicalMemory.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class PhysicalMemorySnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<PhysicalMemorySnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_PhysicalMemory";

    /// <inheritdoc />
    protected override PhysicalMemorySnapshot Map(WmiRow row) => new()
    {
        Attributes = row.GetUInt32("Attributes"),
        BankLabel = row.GetString("BankLabel"),
        Capacity = row.GetUInt64("Capacity"),
        Caption = row.GetString("Caption"),
        ConfiguredClockSpeed = row.GetUInt32("ConfiguredClockSpeed"),
        ConfiguredVoltage = row.GetUInt32("ConfiguredVoltage"),
        CreationClassName = row.GetString("CreationClassName"),
        DataWidth = row.GetUInt16("DataWidth"),
        Description = row.GetString("Description"),
        DeviceLocator = row.GetString("DeviceLocator"),
        FormFactor = row.GetEnum<MemoryFormFactor>("FormFactor"),
        HotSwappable = row.GetBoolean("HotSwappable"),
        InstallDate = row.GetDateTime("InstallDate"),
        InterleaveDataDepth = row.GetUInt16("InterleaveDataDepth"),
        InterleavePosition = row.GetUInt32("InterleavePosition"),
        Manufacturer = row.GetString("Manufacturer"),
        MaxVoltage = row.GetUInt32("MaxVoltage"),
        MemoryType = row.GetEnum<MemoryType>("MemoryType"),
        MinVoltage = row.GetUInt32("MinVoltage"),
        Model = row.GetString("Model"),
        Name = row.GetString("Name"),
        OtherIdentifyingInfo = row.GetString("OtherIdentifyingInfo"),
        PartNumber = row.GetString("PartNumber"),
        PositionInRow = row.GetUInt32("PositionInRow"),
        PoweredOn = row.GetBoolean("PoweredOn"),
        Removable = row.GetBoolean("Removable"),
        Replaceable = row.GetBoolean("Replaceable"),
        SerialNumber = row.GetString("SerialNumber"),
        Sku = row.GetString("SKU"),
        SmbiosMemoryType = row.GetEnum<SmbiosMemoryType>("SMBIOSMemoryType"),
        Speed = row.GetUInt32("Speed"),
        Status = row.GetString("Status"),
        Tag = row.GetString("Tag"),
        TotalWidth = row.GetUInt16("TotalWidth"),
        TypeDetail = row.GetUInt16("TypeDetail"),
        Version = row.GetString("Version"),
    };
}

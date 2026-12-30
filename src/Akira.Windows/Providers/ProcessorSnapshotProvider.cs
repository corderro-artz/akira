namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="ProcessorSnapshot"/>. Queries Win32_Processor, and measures the
/// load itself, because WMI takes a second for it.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class ProcessorSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiCollectionSnapshotProvider<ProcessorSnapshot>(
        new FastPropertyExecutor(executor, "LoadPercentage", () => ProcessorLoad.Measure()))
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_Processor";

    /// <inheritdoc />
    protected override ProcessorSnapshot Map(WmiRow row) => new()
    {
        AddressWidth = row.GetUInt16("AddressWidth"),
        Architecture = row.GetEnum<ProcessorArchitecture>("Architecture"),
        AssetTag = row.GetString("AssetTag"),
        Availability = row.GetEnum<Availability>("Availability"),
        Caption = row.GetString("Caption"),
        Characteristics = row.GetUInt32("Characteristics"),
        ConfigManagerErrorCode = row.GetEnum<DeviceProblem>("ConfigManagerErrorCode"),
        ConfigManagerUserConfig = row.GetBoolean("ConfigManagerUserConfig"),
        CpuStatus = row.GetEnum<CpuStatus>("CpuStatus"),
        CreationClassName = row.GetString("CreationClassName"),
        CurrentClockSpeed = row.GetUInt32("CurrentClockSpeed"),
        CurrentVoltage = row.GetUInt16("CurrentVoltage"),
        DataWidth = row.GetUInt16("DataWidth"),
        Description = row.GetString("Description"),
        DeviceId = row.GetString("DeviceID"),
        ErrorCleared = row.GetBoolean("ErrorCleared"),
        ErrorDescription = row.GetString("ErrorDescription"),
        ExtClock = row.GetUInt32("ExtClock"),
        Family = row.GetUInt16("Family"),
        InstallDate = row.GetDateTime("InstallDate"),
        L2CacheSize = row.GetKilobytes("L2CacheSize"),
        L2CacheSpeed = row.GetUInt32("L2CacheSpeed"),
        L3CacheSize = row.GetKilobytes("L3CacheSize"),
        L3CacheSpeed = row.GetUInt32("L3CacheSpeed"),
        LastErrorCode = row.GetUInt32("LastErrorCode"),
        Level = row.GetUInt16("Level"),
        LoadPercentage = row.GetUInt16("LoadPercentage"),
        Manufacturer = row.GetString("Manufacturer"),
        MaxClockSpeed = row.GetUInt32("MaxClockSpeed"),
        Name = row.GetString("Name"),
        NumberOfCores = row.GetUInt32("NumberOfCores"),
        NumberOfEnabledCore = row.GetUInt32("NumberOfEnabledCore"),
        NumberOfLogicalProcessors = row.GetUInt32("NumberOfLogicalProcessors"),
        OtherFamilyDescription = row.GetString("OtherFamilyDescription"),
        PartNumber = row.GetString("PartNumber"),
        PnpDeviceId = row.GetString("PNPDeviceID"),
        PowerManagementCapabilities = row.GetEnumArray<PowerManagementCapability>("PowerManagementCapabilities"),
        PowerManagementSupported = row.GetBoolean("PowerManagementSupported"),
        ProcessorId = row.GetString("ProcessorId"),
        ProcessorType = row.GetEnum<ProcessorType>("ProcessorType"),
        Revision = row.GetUInt16("Revision"),
        Role = row.GetString("Role"),
        SecondLevelAddressTranslationExtensions = row.GetBoolean("SecondLevelAddressTranslationExtensions"),
        SerialNumber = row.GetString("SerialNumber"),
        SocketDesignation = row.GetString("SocketDesignation"),
        PackageId = row.GetString("SocketDesignation"),
        Status = row.GetString("Status"),
        StatusInfo = row.GetEnum<StatusInfo>("StatusInfo"),
        Stepping = row.GetString("Stepping"),
        SystemCreationClassName = row.GetString("SystemCreationClassName"),
        SystemName = row.GetString("SystemName"),
        ThreadCount = row.GetUInt32("ThreadCount"),
        UniqueId = row.GetString("UniqueId"),
        UpgradeMethod = row.GetUInt16("UpgradeMethod"),
        Version = row.GetString("Version"),
        VirtualizationFirmwareEnabled = row.GetBoolean("VirtualizationFirmwareEnabled"),
        VMMonitorModeExtensions = row.GetBoolean("VMMonitorModeExtensions"),
        VoltageCaps = row.GetUInt32("VoltageCaps"),
    };
}

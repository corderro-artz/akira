namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="ComputerSystemSnapshot"/>. Queries Win32_ComputerSystem.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class ComputerSystemSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiSnapshotProvider<ComputerSystemSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_ComputerSystem";

    /// <inheritdoc />
    protected override ComputerSystemSnapshot Map(WmiRow row) => new()
    {
        AdminPasswordStatus = row.GetEnum<HardwareSecurityStatus>("AdminPasswordStatus"),
        AutomaticManagedPagefile = row.GetBoolean("AutomaticManagedPagefile"),
        AutomaticResetBootOption = row.GetBoolean("AutomaticResetBootOption"),
        AutomaticResetCapability = row.GetBoolean("AutomaticResetCapability"),
        BootOptionOnLimit = row.GetUInt16("BootOptionOnLimit"),
        BootOptionOnWatchDog = row.GetUInt16("BootOptionOnWatchDog"),
        BootRomSupported = row.GetBoolean("BootROMSupported"),
        BootStatus = row.GetUInt16Array("BootStatus"),
        BootupState = row.GetString("BootupState"),
        Caption = row.GetString("Caption"),
        ChassisBootupState = row.GetEnum<ChassisState>("ChassisBootupState"),
        ChassisSkuNumber = row.GetString("ChassisSKUNumber"),
        CreationClassName = row.GetString("CreationClassName"),
        CurrentTimeZone = row.GetInt16("CurrentTimeZone"),
        DaylightInEffect = row.GetBoolean("DaylightInEffect"),
        Description = row.GetString("Description"),
        DnsHostName = row.GetString("DNSHostName"),
        Domain = row.GetString("Domain"),
        DomainRole = row.GetEnum<DomainRole>("DomainRole"),
        EnableDaylightSavingsTime = row.GetBoolean("EnableDaylightSavingsTime"),
        FrontPanelResetStatus = row.GetEnum<HardwareSecurityStatus>("FrontPanelResetStatus"),
        HypervisorPresent = row.GetBoolean("HypervisorPresent"),
        InfraredSupported = row.GetBoolean("InfraredSupported"),
        InitialLoadInfo = row.GetStringArray("InitialLoadInfo"),
        InstallDate = row.GetDateTime("InstallDate"),
        KeyboardPasswordStatus = row.GetEnum<HardwareSecurityStatus>("KeyboardPasswordStatus"),
        LastLoadInfo = row.GetString("LastLoadInfo"),
        Manufacturer = row.GetString("Manufacturer"),
        Model = row.GetString("Model"),
        Name = row.GetString("Name"),
        NameFormat = row.GetString("NameFormat"),
        NetworkServerModeEnabled = row.GetBoolean("NetworkServerModeEnabled"),
        NumberOfLogicalProcessors = row.GetUInt32("NumberOfLogicalProcessors"),
        NumberOfProcessors = row.GetUInt32("NumberOfProcessors"),
        OemLogoBitmap = row.GetByteArray("OEMLogoBitmap"),
        OemStringArray = row.GetStringArray("OEMStringArray"),
        PartOfDomain = row.GetBoolean("PartOfDomain"),
        PauseAfterReset = row.GetInt64("PauseAfterReset"),
        PCSystemType = row.GetEnum<PCSystemType>("PCSystemType"),
        PCSystemTypeEx = row.GetEnum<PCSystemType>("PCSystemTypeEx"),
        PowerManagementCapabilities = row.GetEnumArray<PowerManagementCapability>("PowerManagementCapabilities"),
        PowerManagementSupported = row.GetBoolean("PowerManagementSupported"),
        PowerOnPasswordStatus = row.GetEnum<HardwareSecurityStatus>("PowerOnPasswordStatus"),
        PowerState = row.GetEnum<ComputerPowerState>("PowerState"),
        PowerSupplyState = row.GetEnum<ChassisState>("PowerSupplyState"),
        PrimaryOwnerContact = row.GetString("PrimaryOwnerContact"),
        PrimaryOwnerName = row.GetString("PrimaryOwnerName"),
        ResetCapability = row.GetEnum<ResetCapability>("ResetCapability"),
        ResetCount = row.GetInt16("ResetCount"),
        ResetLimit = row.GetInt16("ResetLimit"),
        Roles = row.GetStringArray("Roles"),
        Status = row.GetString("Status"),
        SupportContactDescription = row.GetStringArray("SupportContactDescription"),
        SystemFamily = row.GetString("SystemFamily"),
        SystemSkuNumber = row.GetString("SystemSKUNumber"),
        SystemStartupDelay = row.GetUInt16("SystemStartupDelay"),
        SystemStartupOptions = row.GetStringArray("SystemStartupOptions"),
        SystemStartupSetting = row.GetByte("SystemStartupSetting"),
        SystemType = row.GetString("SystemType"),
        ThermalState = row.GetEnum<ChassisState>("ThermalState"),
        TotalPhysicalMemory = row.GetUInt64("TotalPhysicalMemory"),
        UserName = row.GetString("UserName"),
        WakeUpType = row.GetEnum<WakeUpType>("WakeUpType"),
        Workgroup = row.GetString("Workgroup"),
    };
}

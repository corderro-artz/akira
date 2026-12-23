using System.Diagnostics;

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="OperatingSystemSnapshot"/>. Queries Win32_OperatingSystem, and
/// counts the processes itself, because WMI takes a quarter of a second for it.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class OperatingSystemSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiSnapshotProvider<OperatingSystemSnapshot>(
        new FastPropertyExecutor(executor, "NumberOfProcesses", () => Process.GetProcesses().Length))
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_OperatingSystem";

    /// <inheritdoc />
    protected override OperatingSystemSnapshot Map(WmiRow row) => new()
    {
        BootDevice = row.GetString("BootDevice"),
        BuildNumber = row.GetString("BuildNumber"),
        BuildType = row.GetString("BuildType"),
        Caption = row.GetString("Caption"),
        CodeSet = row.GetString("CodeSet"),
        CountryCode = row.GetString("CountryCode"),
        CreationClassName = row.GetString("CreationClassName"),
        CSCreationClassName = row.GetString("CSCreationClassName"),
        CsdVersion = row.GetString("CSDVersion"),
        CSName = row.GetString("CSName"),
        CurrentTimeZone = row.GetInt16("CurrentTimeZone"),
        DataExecutionPreventionAvailable = row.GetBoolean("DataExecutionPrevention_Available"),
        DataExecutionPrevention32BitApplications = row.GetBoolean("DataExecutionPrevention_32BitApplications"),
        DataExecutionPreventionDrivers = row.GetBoolean("DataExecutionPrevention_Drivers"),
        DataExecutionPreventionSupportPolicy = row.GetEnum<DataExecutionPreventionPolicy>("DataExecutionPrevention_SupportPolicy"),
        Debug = row.GetBoolean("Debug"),
        Description = row.GetString("Description"),
        Distributed = row.GetBoolean("Distributed"),
        EncryptionLevel = row.GetUInt32("EncryptionLevel"),
        ForegroundApplicationBoost = row.GetByte("ForegroundApplicationBoost"),
        FreePhysicalMemory = row.GetKilobytes("FreePhysicalMemory"),
        FreeSpaceInPagingFiles = row.GetKilobytes("FreeSpaceInPagingFiles"),
        FreeVirtualMemory = row.GetKilobytes("FreeVirtualMemory"),
        InstallDate = row.GetDateTime("InstallDate"),
        LargeSystemCache = row.GetUInt32("LargeSystemCache"),
        LastBootUpTime = row.GetDateTime("LastBootUpTime"),
        LocalDateTime = row.GetDateTime("LocalDateTime"),
        Locale = row.GetString("Locale"),
        Manufacturer = row.GetString("Manufacturer"),
        MaxNumberOfProcesses = row.GetUInt32("MaxNumberOfProcesses"),
        MaxProcessMemorySize = row.GetKilobytes("MaxProcessMemorySize"),
        MuiLanguages = row.GetStringArray("MUILanguages"),
        Name = row.GetString("Name"),
        NumberOfLicensedUsers = row.GetUInt32("NumberOfLicensedUsers"),
        NumberOfProcesses = row.GetUInt32("NumberOfProcesses"),
        NumberOfUsers = row.GetUInt32("NumberOfUsers"),
        OperatingSystemSku = row.GetUInt32("OperatingSystemSKU"),
        Organization = row.GetString("Organization"),
        OSArchitecture = row.GetString("OSArchitecture"),
        OSLanguage = row.GetUInt32("OSLanguage"),
        OSProductSuite = row.GetUInt32("OSProductSuite"),
        OSType = row.GetEnum<OSType>("OSType"),
        OtherTypeDescription = row.GetString("OtherTypeDescription"),
        PaeEnabled = row.GetBoolean("PAEEnabled"),
        PlusProductId = row.GetString("PlusProductID"),
        PlusVersionNumber = row.GetString("PlusVersionNumber"),
        PortableOperatingSystem = row.GetBoolean("PortableOperatingSystem"),
        Primary = row.GetBoolean("Primary"),
        ProductType = row.GetEnum<ProductType>("ProductType"),
        QuantumLength = row.GetByte("QuantumLength"),
        QuantumType = row.GetByte("QuantumType"),
        RegisteredUser = row.GetString("RegisteredUser"),
        SerialNumber = row.GetString("SerialNumber"),
        ServicePackMajorVersion = row.GetUInt16("ServicePackMajorVersion"),
        ServicePackMinorVersion = row.GetUInt16("ServicePackMinorVersion"),
        SizeStoredInPagingFiles = row.GetKilobytes("SizeStoredInPagingFiles"),
        Status = row.GetString("Status"),
        SuiteMask = row.GetUInt32("SuiteMask"),
        SystemDevice = row.GetString("SystemDevice"),
        SystemDirectory = row.GetString("SystemDirectory"),
        SystemDrive = row.GetString("SystemDrive"),
        TotalSwapSpaceSize = row.GetKilobytes("TotalSwapSpaceSize"),
        TotalVirtualMemorySize = row.GetKilobytes("TotalVirtualMemorySize"),
        TotalVisibleMemorySize = row.GetKilobytes("TotalVisibleMemorySize"),
        Version = row.GetString("Version"),
        WindowsDirectory = row.GetString("WindowsDirectory"),
    };
}

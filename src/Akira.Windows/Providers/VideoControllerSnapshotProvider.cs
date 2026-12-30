namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="VideoControllerSnapshot"/>. Queries Win32_VideoController, and
/// the registry for the memory size.
/// </summary>
public sealed class VideoControllerSnapshotProvider : WmiCollectionSnapshotProvider<VideoControllerSnapshot>
{
    /// <summary>Reads the video memory of a device that WMI cannot report.</summary>
    private readonly Func<string, ulong?> _readMemory;

    /// <summary>Whether to correlate native adapter paths on a real host.</summary>
    private readonly bool _native;

    /// <summary>Initializes the provider.</summary>
    /// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
    public VideoControllerSnapshotProvider(IWmiQueryExecutor? executor = null) : this(executor, VideoMemory.Read) { }

    /// <summary>Initializes the provider with another source for the memory size, for tests.</summary>
    /// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
    /// <param name="readMemory">Reads the memory size of the device with the given PNP device ID.</param>
    internal VideoControllerSnapshotProvider(IWmiQueryExecutor? executor, Func<string, ulong?> readMemory) : base(executor)
    {
        _readMemory = readMemory;
        _native = executor is null;
    }

    /// <inheritdoc />
    protected override string WmiClassName => "Win32_VideoController";

    /// <inheritdoc />
    protected override VideoControllerSnapshot Map(WmiRow row) => new()
    {
        AcceleratorCapabilities = row.GetEnumArray<AcceleratorCapability>("AcceleratorCapabilities"),
        AdapterId = _native ? DisplayConfig.AdapterFor(row.GetString("PNPDeviceID")) : null,
        AdapterCompatibility = row.GetString("AdapterCompatibility"),
        AdapterDacType = row.GetString("AdapterDACType"),
        AdapterRam = (row.GetString("PNPDeviceID") is { } device ? _readMemory(device) : null)
            ?? VideoMemory.BelowLimit(row.GetUInt32("AdapterRAM")),
        Availability = row.GetEnum<Availability>("Availability"),
        CapabilityDescriptions = row.GetStringArray("CapabilityDescriptions"),
        Caption = row.GetString("Caption"),
        ColorTableEntries = row.GetUInt32("ColorTableEntries"),
        ConfigManagerErrorCode = row.GetEnum<DeviceProblem>("ConfigManagerErrorCode"),
        ConfigManagerUserConfig = row.GetBoolean("ConfigManagerUserConfig"),
        CreationClassName = row.GetString("CreationClassName"),
        CurrentBitsPerPixel = row.GetUInt32("CurrentBitsPerPixel"),
        CurrentHorizontalResolution = row.GetUInt32("CurrentHorizontalResolution"),
        CurrentNumberOfColors = row.GetUInt64("CurrentNumberOfColors"),
        CurrentNumberOfColumns = row.GetUInt32("CurrentNumberOfColumns"),
        CurrentNumberOfRows = row.GetUInt32("CurrentNumberOfRows"),
        CurrentRefreshRate = row.GetUInt32("CurrentRefreshRate"),
        CurrentScanMode = row.GetEnum<ScanMode>("CurrentScanMode"),
        CurrentVerticalResolution = row.GetUInt32("CurrentVerticalResolution"),
        Description = row.GetString("Description"),
        DeviceId = row.GetString("DeviceID"),
        DeviceSpecificPens = row.GetUInt32("DeviceSpecificPens"),
        DitherType = row.GetUInt32("DitherType"),
        DriverDate = row.GetDateTime("DriverDate"),
        DriverVersion = row.GetString("DriverVersion"),
        ErrorCleared = row.GetBoolean("ErrorCleared"),
        ErrorDescription = row.GetString("ErrorDescription"),
        IcmIntent = row.GetUInt32("ICMIntent"),
        IcmMethod = row.GetUInt32("ICMMethod"),
        InfFilename = row.GetString("InfFilename"),
        InfSection = row.GetString("InfSection"),
        InstallDate = row.GetDateTime("InstallDate"),
        InstalledDisplayDrivers = row.GetString("InstalledDisplayDrivers"),
        LastErrorCode = row.GetUInt32("LastErrorCode"),
        MaxMemorySupported = row.GetUInt32("MaxMemorySupported"),
        MaxNumberControlled = row.GetUInt32("MaxNumberControlled"),
        MaxRefreshRate = row.GetUInt32("MaxRefreshRate"),
        MinRefreshRate = row.GetUInt32("MinRefreshRate"),
        Monochrome = row.GetBoolean("Monochrome"),
        Name = row.GetString("Name"),
        NumberOfColorPlanes = row.GetUInt16("NumberOfColorPlanes"),
        NumberOfVideoPages = row.GetUInt32("NumberOfVideoPages"),
        PnpDeviceId = row.GetString("PNPDeviceID"),
        PowerManagementCapabilities = row.GetEnumArray<PowerManagementCapability>("PowerManagementCapabilities"),
        PowerManagementSupported = row.GetBoolean("PowerManagementSupported"),
        ProtocolSupported = row.GetUInt16("ProtocolSupported"),
        ReservedSystemPaletteEntries = row.GetUInt32("ReservedSystemPaletteEntries"),
        SpecificationVersion = row.GetUInt32("SpecificationVersion"),
        Status = row.GetString("Status"),
        StatusInfo = row.GetEnum<StatusInfo>("StatusInfo"),
        SystemCreationClassName = row.GetString("SystemCreationClassName"),
        SystemName = row.GetString("SystemName"),
        SystemPaletteEntries = row.GetUInt32("SystemPaletteEntries"),
        TimeOfLastReset = row.GetDateTime("TimeOfLastReset"),
        VideoArchitecture = row.GetEnum<VideoArchitecture>("VideoArchitecture"),
        VideoMemoryType = row.GetEnum<VideoMemoryType>("VideoMemoryType"),
        VideoMode = row.GetUInt16("VideoMode"),
        VideoModeDescription = row.GetString("VideoModeDescription"),
        VideoProcessor = row.GetString("VideoProcessor"),
    };
}

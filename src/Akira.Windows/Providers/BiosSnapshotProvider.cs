namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="BiosSnapshot"/>. Queries Win32_BIOS.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class BiosSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiSnapshotProvider<BiosSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_BIOS";

    /// <inheritdoc />
    protected override BiosSnapshot Map(WmiRow row) => new()
    {
        BiosCharacteristics = row.GetUInt16Array("BiosCharacteristics"),
        BiosVersion = row.GetStringArray("BIOSVersion"),
        BuildNumber = row.GetString("BuildNumber"),
        Caption = row.GetString("Caption"),
        CodeSet = row.GetString("CodeSet"),
        CurrentLanguage = row.GetString("CurrentLanguage"),
        Description = row.GetString("Description"),
        EmbeddedControllerMajorVersion = row.GetByte("EmbeddedControllerMajorVersion"),
        EmbeddedControllerMinorVersion = row.GetByte("EmbeddedControllerMinorVersion"),
        IdentificationCode = row.GetString("IdentificationCode"),
        InstallableLanguages = row.GetUInt16("InstallableLanguages"),
        InstallDate = row.GetDateTime("InstallDate"),
        LanguageEdition = row.GetString("LanguageEdition"),
        ListOfLanguages = row.GetStringArray("ListOfLanguages"),
        Manufacturer = row.GetString("Manufacturer"),
        Name = row.GetString("Name"),
        OtherTargetOS = row.GetString("OtherTargetOS"),
        PrimaryBios = row.GetBoolean("PrimaryBIOS"),
        ReleaseDate = row.GetDateOnly("ReleaseDate"),
        SerialNumber = row.GetString("SerialNumber"),
        SmbiosBiosVersion = row.GetString("SMBIOSBIOSVersion"),
        SmbiosMajorVersion = row.GetUInt16("SMBIOSMajorVersion"),
        SmbiosMinorVersion = row.GetUInt16("SMBIOSMinorVersion"),
        SmbiosPresent = row.GetBoolean("SMBIOSPresent"),
        SoftwareElementId = row.GetString("SoftwareElementID"),
        SoftwareElementState = row.GetUInt16("SoftwareElementState"),
        Status = row.GetString("Status"),
        SystemBiosMajorVersion = row.GetByte("SystemBiosMajorVersion"),
        SystemBiosMinorVersion = row.GetByte("SystemBiosMinorVersion"),
        TargetOperatingSystem = row.GetUInt16("TargetOperatingSystem"),
        Version = row.GetString("Version"),
    };
}

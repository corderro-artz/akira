namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="BaseBoardSnapshot"/>. Queries Win32_BaseBoard.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class BaseBoardSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiSnapshotProvider<BaseBoardSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_BaseBoard";

    /// <inheritdoc />
    protected override BaseBoardSnapshot Map(WmiRow row) => new()
    {
        Caption = row.GetString("Caption"),
        ConfigOptions = row.GetStringArray("ConfigOptions"),
        CreationClassName = row.GetString("CreationClassName"),
        Depth = row.GetSingle("Depth"),
        Description = row.GetString("Description"),
        Height = row.GetSingle("Height"),
        HostingBoard = row.GetBoolean("HostingBoard"),
        HotSwappable = row.GetBoolean("HotSwappable"),
        InstallDate = row.GetDateTime("InstallDate"),
        Manufacturer = row.GetString("Manufacturer"),
        Model = row.GetString("Model"),
        Name = row.GetString("Name"),
        OtherIdentifyingInfo = row.GetString("OtherIdentifyingInfo"),
        PartNumber = row.GetString("PartNumber"),
        PoweredOn = row.GetBoolean("PoweredOn"),
        Product = row.GetString("Product"),
        Removable = row.GetBoolean("Removable"),
        Replaceable = row.GetBoolean("Replaceable"),
        RequirementsDescription = row.GetString("RequirementsDescription"),
        RequiresDaughterBoard = row.GetBoolean("RequiresDaughterBoard"),
        SerialNumber = row.GetString("SerialNumber"),
        Sku = row.GetString("SKU"),
        SlotLayout = row.GetString("SlotLayout"),
        SpecialRequirements = row.GetBoolean("SpecialRequirements"),
        Status = row.GetString("Status"),
        Tag = row.GetString("Tag"),
        Version = row.GetString("Version"),
        Weight = row.GetSingle("Weight"),
        Width = row.GetSingle("Width"),
    };
}

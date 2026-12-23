namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="ComputerSystemProductSnapshot"/>. Queries Win32_ComputerSystemProduct.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class ComputerSystemProductSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiSnapshotProvider<ComputerSystemProductSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_ComputerSystemProduct";

    /// <inheritdoc />
    protected override ComputerSystemProductSnapshot Map(WmiRow row) => new()
    {
        Caption = row.GetString("Caption"),
        Description = row.GetString("Description"),
        IdentifyingNumber = row.GetString("IdentifyingNumber"),
        Name = row.GetString("Name"),
        SkuNumber = row.GetString("SKUNumber"),
        Uuid = row.GetString("UUID"),
        Vendor = row.GetString("Vendor"),
        Version = row.GetString("Version"),
    };
}

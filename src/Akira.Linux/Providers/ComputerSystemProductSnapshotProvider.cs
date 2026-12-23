namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="ComputerSystemProductSnapshot"/> from the firmware tables in /sys/class/dmi/id.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class ComputerSystemProductSnapshotProvider(ILinuxSystem? system = null)
    : LinuxSnapshotProvider<ComputerSystemProductSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Dmi.Path;

    /// <inheritdoc />
    private protected override ComputerSystemProductSnapshot Read(LinuxReader reader)
    {
        reader.RequireDirectory(Dmi.Path);
        var name = Dmi.Value(reader, "product_name");
        return new ComputerSystemProductSnapshot
        {
            Caption = name,
            IdentifyingNumber = Dmi.Value(reader, "product_serial"),
            Name = name,
            SkuNumber = Dmi.Value(reader, "product_sku"),
            Uuid = Dmi.Value(reader, "product_uuid")?.ToUpperInvariant(),
            Vendor = Dmi.Value(reader, "sys_vendor"),
            Version = Dmi.Value(reader, "product_version"),
        };
    }
}

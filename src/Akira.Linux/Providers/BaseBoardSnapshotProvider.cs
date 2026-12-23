namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="BaseBoardSnapshot"/> from the firmware tables in /sys/class/dmi/id.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class BaseBoardSnapshotProvider(ILinuxSystem? system = null) : LinuxSnapshotProvider<BaseBoardSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Dmi.Path;

    /// <inheritdoc />
    private protected override BaseBoardSnapshot Read(LinuxReader reader)
    {
        reader.RequireDirectory(Dmi.Path);
        var name = Dmi.Value(reader, "board_name");
        return new BaseBoardSnapshot
        {
            Caption = name,
            Manufacturer = Dmi.Value(reader, "board_vendor"),
            Name = name,
            Product = name,
            SerialNumber = Dmi.Value(reader, "board_serial"),
            Tag = Dmi.Value(reader, "board_asset_tag"),
            Version = Dmi.Value(reader, "board_version"),
        };
    }
}

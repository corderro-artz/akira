namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="BaseBoardSnapshot"/> from the platform device.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class BaseBoardSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<BaseBoardSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "IOPlatformExpertDevice";

    /// <inheritdoc />
    private protected override BaseBoardSnapshot Read(MacOSReader reader)
    {
        var platform = reader.Platform.Properties;
        // Only Intel Macs have a board ID.
        var name = platform.Text("board-id") ?? reader.KernelText("hw.target");
        return new BaseBoardSnapshot
        {
            Caption = name,
            Manufacturer = platform.Text("manufacturer"),
            Name = name,
            Product = name,
        };
    }
}

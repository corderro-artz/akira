namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="ComputerSystemProductSnapshot"/> from the platform device.</summary>
/// <param name="system">The system to read.</param>
public sealed class ComputerSystemProductSnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<ComputerSystemProductSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "IOPlatformExpertDevice";

    private protected override ComputerSystemProductSnapshot Read(MacOSReader reader)
    {
        var platform = reader.Platform.Properties;
        var name = platform.Text("model");
        return new ComputerSystemProductSnapshot
        {
            Caption = name,
            // Only Apple silicon has the name it is sold as.
            Description = reader.System.GetRegistryEntry("IODeviceTree:/product")?.Properties.Text("product-name"),
            IdentifyingNumber = platform.Text("IOPlatformSerialNumber"),
            Name = name,
            UUID = platform.Text("IOPlatformUUID"),
            Vendor = platform.Text("manufacturer"),
            Version = platform.Text("version"),
        };
    }
}

using System.Buffers.Binary;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="VideoControllerSnapshot"/> from the graphics drivers.</summary>
/// <param name="system">The system to read.</param>
public sealed class VideoControllerSnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<VideoControllerSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "IOAccelerator";

    private protected override VideoControllerSnapshot[] Read(MacOSReader reader)
    {
        var cards = reader.System.GetRegistryEntries(SourceName);
        // macOS does not say which card drives a display, so this is known only if there is one.
        var display = cards.Count == 1 ? reader.System.GetDisplays().FirstOrDefault(d => d.Main) : null;
        return [.. cards.Select(card => Map(card, display, reader.HostName))];
    }

    private static VideoControllerSnapshot Map(RegistryEntry card, DisplayInfo? display, string? host)
    {
        // The driver has these itself on Apple silicon. On Intel, the device it drives has them.
        var devices = card.WithParents().TakeWhile(e => e.ClassName != "IOPlatformExpertDevice").ToArray();
        var name = devices.Select(e => e.Properties.Text("model")).FirstOrDefault(m => m is not null) ?? card.Name;
        var vendor = devices.Select(e => e.Properties.GetValueOrDefault("vendor-id")).OfType<byte[]>().FirstOrDefault();
        var driver = card.Properties.Text("CFBundleIdentifier");
        return new VideoControllerSnapshot
        {
            AdapterCompatibility = vendor is { Length: >= 2 }
                ? BinaryPrimitives.ReadUInt16LittleEndian(vendor) switch
                {
                    0x106B => "Apple",
                    0x8086 => "Intel",
                    0x1002 => "AMD",
                    0x10DE => "NVIDIA",
                    _ => null,
                }
                : null,
            // Apple silicon has none of its own. The property holds at most 4 GB, as on Windows.
            AdapterRAM = Parse.UInt(card.Properties.Number("VRAM,totalMB") << 20),
            Caption = name,
            CurrentHorizontalResolution = Known(display?.Width),
            CurrentRefreshRate = Known((uint?)display?.RefreshRate),
            CurrentVerticalResolution = Known(display?.Height),
            DeviceID = card.Name,
            InstalledDisplayDrivers = driver,
            Name = name,
            SystemName = host,
            VideoProcessor = name,
        };
    }

    private static uint? Known(uint? value) => value is 0 ? null : value;
}

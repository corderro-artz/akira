using System.Buffers.Binary;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="VideoControllerSnapshot"/> from the graphics drivers.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class VideoControllerSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<VideoControllerSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "IOAccelerator";

    /// <inheritdoc />
    private protected override VideoControllerSnapshot[] Read(MacOSReader reader)
    {
        var cards = reader.System.GetRegistryEntries(SourceName);
        // macOS does not say which card drives a display, so this is known only if there is one.
        var display = cards.Count == 1 ? reader.System.GetDisplays().FirstOrDefault(d => d.Main) : null;
        return [.. cards.Select(card => Map(card, display, reader.HostName))];
    }

    /// <summary>Reads one graphics card.</summary>
    /// <param name="card">The card.</param>
    /// <param name="display">The display that it drives, or <c>null</c> if that is not known.</param>
    /// <param name="host">The name of the computer.</param>
    /// <returns>The snapshot.</returns>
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
            // Apple silicon has none of its own.
            AdapterRam = card.Properties.Number("VRAM,totalMB") << 20,
            Caption = name,
            CurrentHorizontalResolution = Known(display?.Width),
            CurrentRefreshRate = Known((uint?)display?.RefreshRate),
            CurrentVerticalResolution = Known(display?.Height),
            DeviceId = card.Name,
            InstalledDisplayDrivers = driver,
            Name = name,
            SystemName = host,
            VideoProcessor = name,
        };
    }

    /// <summary>Removes a zero, which means "unknown".</summary>
    /// <param name="value">The value.</param>
    /// <returns>The value, or <c>null</c> if it is unknown.</returns>
    private static uint? Known(uint? value) => value is 0 ? null : value;
}

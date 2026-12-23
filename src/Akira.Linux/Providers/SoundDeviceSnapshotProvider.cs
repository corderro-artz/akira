namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="SoundDeviceSnapshot"/> from the ALSA cards in /proc/asound/cards.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class SoundDeviceSnapshotProvider(ILinuxSystem? system = null)
    : LinuxSnapshotProvider<SoundDeviceSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "/proc/asound/cards";

    /// <inheritdoc />
    private protected override SoundDeviceSnapshot[] Read(LinuxReader reader)
    {
        reader.RequireDirectory("/proc/asound");
        var cards = new List<SoundDeviceSnapshot>();
        foreach (var line in reader.Lines(SourceName))
        {
            // " 0 [PCH            ]: HDA-Intel - HDA Intel PCH", then an indented line with details.
            var id = line.TrimStart().Split(' ')[0];
            var details = line.IndexOf("]: ", StringComparison.Ordinal);
            if (Parse.Number(id) is null || details < 0)
                continue;

            var description = line[(details + 3)..];
            var separator = description.IndexOf(" - ", StringComparison.Ordinal);
            var name = separator < 0 ? description : description[(separator + 3)..];
            var device = $"/sys/class/sound/card{id}/device";
            cards.Add(new SoundDeviceSnapshot
            {
                Caption = name,
                Description = description,
                DeviceId = $"card{id}",
                Manufacturer = PciIds.Find(reader, device).Vendor,
                Name = name,
                PnpDeviceId = reader.LinkName(device),
                ProductName = name,
                SystemName = reader.HostName,
            });
        }

        return [.. cards];
    }
}

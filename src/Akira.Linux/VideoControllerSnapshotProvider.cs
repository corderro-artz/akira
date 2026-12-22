namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="VideoControllerSnapshot"/> from /sys/class/drm.</summary>
/// <param name="system">The system to read.</param>
public sealed class VideoControllerSnapshotProvider(ILinuxSystem system)
    : LinuxSnapshotProvider<VideoControllerSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Drm.Path;

    private protected override VideoControllerSnapshot[] Read(LinuxReader reader)
    {
        reader.RequireDirectory(Drm.Path);
        return [.. Drm.Cards(reader).Select(card => Map(reader, card))];
    }

    private static VideoControllerSnapshot Map(LinuxReader reader, string card)
    {
        var device = $"{Drm.Path}/{card}/device";
        var (vendor, name) = PciIds.Find(reader, device);
        var driver = reader.LinkName($"{device}/driver");
        var resolution = Drm.ConnectedMonitors(reader)
            .Where(connector => connector.StartsWith(card + "-", StringComparison.Ordinal))
            .Select(connector => Drm.Resolution(reader, connector))
            .FirstOrDefault(r => r is not null);
        return new VideoControllerSnapshot
        {
            AdapterCompatibility = vendor,
            // Only amdgpu reports this. The property holds at most 4 GB, as on Windows.
            AdapterRAM = Parse.UInt(reader.Number($"{device}/mem_info_vram_total")),
            Caption = name ?? driver,
            CurrentHorizontalResolution = resolution?.Width,
            CurrentVerticalResolution = resolution?.Height,
            DeviceID = card,
            DriverVersion = driver is null ? null : reader.Text($"/sys/module/{driver}/version"),
            InstalledDisplayDrivers = driver,
            Name = name ?? driver,
            PNPDeviceID = reader.LinkName(device),
            SystemName = reader.HostName,
            VideoProcessor = name,
        };
    }
}

namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="VideoControllerSnapshot"/> from /sys/class/drm.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class VideoControllerSnapshotProvider(ILinuxSystem? system = null)
    : LinuxSnapshotProvider<VideoControllerSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Drm.Path;

    /// <inheritdoc />
    private protected override VideoControllerSnapshot[] Read(LinuxReader reader)
    {
        reader.RequireDirectory(Drm.Path);
        return [.. Drm.Cards(reader).Select(card => Map(reader, card))];
    }

    /// <summary>Reads one graphics card.</summary>
    /// <param name="reader">Reads the files.</param>
    /// <param name="card">The name of the card, such as <c>card0</c>.</param>
    /// <returns>The snapshot.</returns>
    private static VideoControllerSnapshot Map(LinuxReader reader, string card)
    {
        var device = $"{Drm.Path}/{card}/device";
        var (vendor, name) = PciIds.Find(reader, device);
        var driver = reader.LinkName($"{device}/driver");
        var resolution = Drm.ConnectedMonitors(reader)
            .Where(connector => connector.StartsWith(card + "-", StringComparison.Ordinal))
            .Where(connector => reader.Text($"{Drm.Path}/{connector}/enabled") != "disabled")
            .Select(connector => Drm.Current(reader, connector)).OfType<LinuxDisplayMode>().ToArray();
        var mode = resolution.Length == 1 ? resolution[0] : null;
        return new VideoControllerSnapshot
        {
            AdapterCompatibility = vendor,
            AdapterId = $"drm:{card}",
            // Only amdgpu reports this.
            AdapterRam = reader.Number($"{device}/mem_info_vram_total"),
            Caption = name ?? driver,
            CurrentHorizontalResolution = mode?.Width,
            CurrentVerticalResolution = mode?.Height,
            DeviceId = card,
            DriverVersion = driver is null ? null : reader.Text($"/sys/module/{driver}/version"),
            InstalledDisplayDrivers = driver,
            Name = name ?? driver,
            PnpDeviceId = reader.LinkName(device),
            SystemName = reader.HostName,
            VideoProcessor = name,
        };
    }
}

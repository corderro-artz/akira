namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="DesktopMonitorSnapshot"/> from the connected outputs in /sys/class/drm.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class DesktopMonitorSnapshotProvider(ILinuxSystem? system = null)
    : LinuxSnapshotProvider<DesktopMonitorSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Drm.Path;

    /// <inheritdoc />
    private protected override DesktopMonitorSnapshot[] Read(LinuxReader reader)
    {
        reader.RequireDirectory(Drm.Path);
        var outputs = Drm.ConnectedMonitors(reader).Select(connector =>
        {
            var (manufacturer, model) = Edid.Identify(reader.Bytes($"{Drm.Path}/{connector}/edid"));
            var preferred = Drm.Resolution(reader, connector);
            var enabled = reader.Text($"{Drm.Path}/{connector}/enabled");
            var mode = enabled == "disabled" ? null : Drm.Current(reader, connector);
            if (enabled == "enabled" && mode is null)
                reader.Warn($"{connector}: current scanout mode could not be verified. Advertised modes are not current modes.");
            return (Connector: connector, Manufacturer: manufacturer, Model: model, Preferred: preferred, Enabled: enabled, Mode: mode);
        }).ToArray();
        var mirrored = outputs.Where(output => output.Mode != null)
            .GroupBy(output => (Drm.Card(output.Connector), output.Mode!.CrtcId))
            .ToDictionary(group => group.Key, group => group.Count());
        return [.. outputs.Select(output =>
        {
            var (connector, manufacturer, model, preferred, enabled, mode) = output;
            var card = Drm.Card(connector);
            return new DesktopMonitorSnapshot
            {
                DisplayId = $"drm:{connector}",
                AdapterId = $"drm:{card}",
                SourceId = mode is null ? null : $"drm:{card}:crtc:{mode.CrtcId}",
                IsConnected = true,
                IsActive = mode != null ? true : enabled == "disabled" ? false : null,
                IsMirrored = mode != null ? mirrored[(card, mode.CrtcId)] > 1 : null,
                Connector = connector[(card.Length + 1)..],
                ModeSource = mode != null ? "DRM current CRTC" : null,
                ActivePixelWidth = mode?.Width,
                ActivePixelHeight = mode?.Height,
                PreferredPixelWidth = mode?.PreferredWidth,
                PreferredPixelHeight = mode?.PreferredHeight,
                RefreshRateNumerator = mode?.RefreshNumerator,
                RefreshRateDenominator = mode?.RefreshDenominator,
                RefreshRateHz = mode is { RefreshNumerator: > 0 and var n, RefreshDenominator: > 0 and var d }
                    ? (double)n / d : null,
                Caption = model ?? connector,
                DeviceId = connector,
                MonitorManufacturer = manufacturer,
                MonitorType = model,
                Name = model ?? connector,
                // Legacy fields retain the previous preferred-mode fallback for consumers.
                ScreenHeight = mode?.Height ?? (enabled == "enabled" ? preferred?.Height : null),
                ScreenWidth = mode?.Width ?? (enabled == "enabled" ? preferred?.Width : null),
                SystemName = reader.HostName,
            };
        })];
    }
}

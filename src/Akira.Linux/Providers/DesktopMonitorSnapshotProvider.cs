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
        return [.. Drm.ConnectedMonitors(reader).Select(connector =>
        {
            var (manufacturer, model) = Edid.Identify(reader.Bytes($"{Drm.Path}/{connector}/edid"));
            var resolution = Drm.Resolution(reader, connector);
            return new DesktopMonitorSnapshot
            {
                Caption = model ?? connector,
                DeviceId = connector,
                MonitorManufacturer = manufacturer,
                MonitorType = model,
                Name = model ?? connector,
                ScreenHeight = resolution?.Height,
                ScreenWidth = resolution?.Width,
                SystemName = reader.HostName,
            };
        })];
    }
}

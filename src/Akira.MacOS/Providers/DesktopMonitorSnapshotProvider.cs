namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="DesktopMonitorSnapshot"/> for each connected display.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class DesktopMonitorSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<DesktopMonitorSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "CoreGraphics";

    /// <inheritdoc />
    private protected override DesktopMonitorSnapshot[] Read(MacOSReader reader)
    {
        var names = Names(reader);
        return [.. reader.System.GetDisplays().Select(display =>
        {
            var model = names.GetValueOrDefault((display.Vendor, display.Model));
            var id = $"Display{display.Id}";
            var name = model ?? (display.BuiltIn ? "Built-in display" : id);
            if (display.Active == true && (display.Width == 0 || display.Height == 0))
                reader.Warn($"{id}: active pixel mode is unavailable.");
            return new DesktopMonitorSnapshot
            {
                DisplayId = id,
                SourceId = $"Display{display.MirrorSource ?? display.Id}",
                IsConnected = true,
                IsActive = display.Active,
                IsPrimary = display.Main,
                IsMirrored = display.Mirrored,
                Connector = display.BuiltIn ? "Built-in" : null,
                ModeSource = display.Width > 0 && display.Height > 0 ? "CoreGraphics" : null,
                LogicalX = display.X,
                LogicalY = display.Y,
                LogicalWidth = display.LogicalWidth,
                LogicalHeight = display.LogicalHeight,
                ActivePixelWidth = display.Width > 0 ? display.Width : null,
                ActivePixelHeight = display.Height > 0 ? display.Height : null,
                RefreshRateHz = double.IsFinite(display.RefreshRate) && display.RefreshRate > 0 ? display.RefreshRate : null,
                RotationDegrees = display.Rotation,
                Caption = name,
                DeviceId = id,
                MonitorManufacturer = Edid.Manufacturer((int)display.Vendor),
                MonitorType = model,
                Name = name,
                ScreenHeight = display.Height == 0 ? null : display.Height,
                ScreenWidth = display.Width == 0 ? null : display.Width,
                SystemName = reader.HostName,
            };
        })];
    }

    /// <summary>Returns the names of the displays by manufacturer and model number.</summary>
    /// <param name="reader">Reads the registry.</param>
    /// <returns>The names.</returns>
    private static Dictionary<(uint Vendor, uint Model), string> Names(MacOSReader reader)
    {
        var names = new Dictionary<(uint, uint), string>();
        // Apple silicon.
        foreach (var output in reader.System.GetRegistryEntries("IOMobileFramebuffer"))
        {
            var product = output.Properties.Group("DisplayAttributes").Group("ProductAttributes");
            Add(product.Number("LegacyManufacturerID"), product.Number("ProductID"), product.Text("ProductName"));
        }

        // Intel.
        foreach (var display in reader.System.GetRegistryEntries("IODisplay"))
        {
            var properties = display.Properties;
            Add(properties.Number("DisplayVendorID"), properties.Number("DisplayProductID"),
                Edid.Identify(properties.GetValueOrDefault("IODisplayEDID") as byte[]).Model);
        }

        return names;

        void Add(ulong? vendor, ulong? model, string? name)
        {
            if (vendor is { } v && model is { } m && !string.IsNullOrEmpty(name))
                names.TryAdd(((uint)v, (uint)m), name);
        }
    }
}

namespace Vaporsoft.Akira.MacOS;

/// <summary>A connected display.</summary>
/// <param name="Id">Display ID.</param>
/// <param name="Vendor">Manufacturer, as a number that stands for three letters.</param>
/// <param name="Model">Model number.</param>
/// <param name="Width">Width in pixels.</param>
/// <param name="Height">Height in pixels.</param>
/// <param name="RefreshRate">Refresh rate in hertz, or 0 if the display has no fixed one.</param>
/// <param name="BuiltIn">Whether it is part of the machine.</param>
/// <param name="Main">Whether it shows the menu bar.</param>
public sealed record DisplayInfo(
    uint Id, uint Vendor, uint Model, uint Width, uint Height, double RefreshRate, bool BuiltIn, bool Main)
{
    /// <summary>Whether the online display is drawable.</summary>
    public bool? Active { get; init; }

    /// <summary>Whether the display participates in a mirror set.</summary>
    public bool? Mirrored { get; init; }

    /// <summary>The mirror source, or null when unknown or not a mirror target.</summary>
    public uint? MirrorSource { get; init; }

    /// <summary>Desktop bounds left position.</summary>
    public int? X { get; init; }

    /// <summary>Desktop bounds top position.</summary>
    public int? Y { get; init; }

    /// <summary>Width in desktop coordinates.</summary>
    public uint? LogicalWidth { get; init; }

    /// <summary>Height in desktop coordinates.</summary>
    public uint? LogicalHeight { get; init; }

    /// <summary>Display rotation in degrees.</summary>
    public int? Rotation { get; init; }
}

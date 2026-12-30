namespace Vaporsoft.Akira.Linux;

/// <summary>An active display signal mode read from DRM, not from the advertised mode list.</summary>
/// <param name="Width">Signal width.</param>
/// <param name="Height">Signal height.</param>
/// <param name="RefreshNumerator">Refresh numerator, if known.</param>
/// <param name="RefreshDenominator">Refresh denominator, if known.</param>
/// <param name="CrtcId">Current scanout source ID.</param>
public sealed record LinuxDisplayMode(uint Width, uint Height, uint? RefreshNumerator, uint? RefreshDenominator, uint CrtcId)
{
    /// <summary>Preferred signal width, only when DRM flags the mode as preferred.</summary>
    public uint? PreferredWidth { get; init; }

    /// <summary>Preferred signal height, only when DRM flags the mode as preferred.</summary>
    public uint? PreferredHeight { get; init; }
}

using System.Runtime.InteropServices;

namespace Vaporsoft.Akira.Linux;

/// <summary>Read-only libdrm mode queries. No modesetting or compositor control is performed.</summary>
internal static unsafe partial class DrmMode
{
    /// <summary>Reads the currently assigned encoder and CRTC, when the card is accessible.</summary>
    /// <param name="card">A kernel DRM card name.</param>
    /// <param name="connectorId">The DRM connector ID.</param>
    /// <returns>The current mode, or null when libdrm or the current scanout is unavailable.</returns>
    public static LinuxDisplayMode? Read(string card, uint connectorId)
    {
        if (!OperatingSystem.IsLinux() || !card.StartsWith("card", StringComparison.Ordinal) ||
            card.Length <= 4 || !card.Skip(4).All(char.IsAsciiDigit))
            return null;

        try
        {
            using var handle = File.OpenHandle($"/dev/dri/{card}", FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            var fd = handle.DangerousGetHandle().ToInt32();
            var connector = drmModeGetConnectorCurrent(fd, connectorId);
            if (connector == null)
                return null;
            try
            {
                if (connector->Id != connectorId || connector->Connection != 1 || connector->Encoder == 0)
                    return null;
                var encoder = drmModeGetEncoder(fd, connector->Encoder);
                if (encoder == null)
                    return null;
                try
                {
                    if (encoder->Crtc == 0)
                        return null;
                    var crtc = drmModeGetCrtc(fd, encoder->Crtc);
                    if (crtc == null)
                        return null;
                    try
                    {
                        if (crtc->ModeValid == 0 || crtc->Mode.HDisplay == 0 || crtc->Mode.VDisplay == 0)
                            return null;
                        var (numerator, denominator) = Rate(crtc->Mode);
                        var preferred = Preferred(connector);
                        return new(crtc->Mode.HDisplay, crtc->Mode.VDisplay, numerator, denominator, encoder->Crtc)
                        {
                            PreferredWidth = preferred?.Width,
                            PreferredHeight = preferred?.Height,
                        };
                    }
                    finally
                    {
                        drmModeFreeCrtc(crtc);
                    }
                }
                finally
                {
                    drmModeFreeEncoder(encoder);
                }
            }
            finally
            {
                drmModeFreeConnector(connector);
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or DllNotFoundException or EntryPointNotFoundException)
        {
            return null;
        }
    }

    /// <summary>Reads an explicitly preferred mode, not merely the first advertised mode.</summary>
    /// <param name="connector">The existing native connector information.</param>
    /// <returns>The preferred dimensions, or null if preference is not proven.</returns>
    private static (uint Width, uint Height)? Preferred(Connector* connector)
    {
        if (connector->Modes == null || connector->CountModes is <= 0 or > 4096)
            return null;
        for (var i = 0; i < connector->CountModes; i++)
            if (connector->Modes[i] is var mode && (mode.Type & (1 << 3)) != 0 && mode.HDisplay > 0 && mode.VDisplay > 0)
                return (mode.HDisplay, mode.VDisplay);
        return null;
    }

    /// <summary>Calculates the nominal rational refresh from the current scanout timing.</summary>
    /// <param name="mode">Current DRM timing.</param>
    /// <returns>Reduced nominal refresh rational, or nulls.</returns>
    internal static (uint? Numerator, uint? Denominator) Rate(Mode mode)
    {
        if (mode.Clock == 0 || mode.HTotal == 0 || mode.VTotal == 0)
            return (null, null);
        ulong numerator = (ulong)mode.Clock * 1000;
        ulong denominator = (ulong)mode.HTotal * mode.VTotal;
        if ((mode.Flags & (1 << 4)) != 0)
            numerator *= 2; // DRM_MODE_FLAG_INTERLACE.
        if ((mode.Flags & (1 << 5)) != 0)
            denominator *= 2; // DRM_MODE_FLAG_DBLSCAN.
        if (mode.VScan > 1)
            denominator *= mode.VScan;
        var a = numerator;
        var b = denominator;
        while (b != 0)
            (a, b) = (b, a % b);
        numerator /= a;
        denominator /= a;
        return numerator <= uint.MaxValue && denominator <= uint.MaxValue ? ((uint)numerator, (uint)denominator) : (null, null);
    }

    // Prefixes of the libdrm structures and the entire mode timing structure, in native field order.
    /// <summary>Native connector.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct Connector
    {
        /// <summary>Native id.</summary>
        public uint Id;
        /// <summary>Native encoder.</summary>
        public uint Encoder;
        /// <summary>Native type.</summary>
        public uint Type;
        /// <summary>Native type id.</summary>
        public uint TypeId;
        /// <summary>Native connection.</summary>
        public int Connection;
        /// <summary>Native width mm.</summary>
        public uint WidthMm;
        /// <summary>Native height mm.</summary>
        public uint HeightMm;
        /// <summary>Native subpixel.</summary>
        public int Subpixel;
        /// <summary>Native count modes.</summary>
        public int CountModes;
        /// <summary>Native modes.</summary>
        public Mode* Modes;
    }

    /// <summary>Native encoder.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct Encoder
    {
        /// <summary>Native id.</summary>
        public uint Id;
        /// <summary>Native type.</summary>
        public uint Type;
        /// <summary>Native crtc.</summary>
        public uint Crtc;
    }

    /// <summary>Native crtc.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct Crtc
    {
        /// <summary>Native id.</summary>
        public uint Id;
        /// <summary>Native buffer.</summary>
        public uint Buffer;
        /// <summary>Native x.</summary>
        public uint X;
        /// <summary>Native y.</summary>
        public uint Y;
        /// <summary>Native width.</summary>
        public uint Width;
        /// <summary>Native height.</summary>
        public uint Height;
        /// <summary>Native mode valid.</summary>
        public int ModeValid;
        /// <summary>Native mode.</summary>
        public Mode Mode;
    }

    /// <summary>Native mode.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct Mode
    {
        /// <summary>Native clock.</summary>
        public uint Clock;
        /// <summary>Native hdisplay.</summary>
        public ushort HDisplay;
        /// <summary>Native hsync start.</summary>
        public ushort HSyncStart;
        /// <summary>Native hsync end.</summary>
        public ushort HSyncEnd;
        /// <summary>Native htotal.</summary>
        public ushort HTotal;
        /// <summary>Native hskew.</summary>
        public ushort HSkew;
        /// <summary>Native vdisplay.</summary>
        public ushort VDisplay;
        /// <summary>Native vsync start.</summary>
        public ushort VSyncStart;
        /// <summary>Native vsync end.</summary>
        public ushort VSyncEnd;
        /// <summary>Native vtotal.</summary>
        public ushort VTotal;
        /// <summary>Native vscan.</summary>
        public ushort VScan;
        /// <summary>Native vrefresh.</summary>
        public uint VRefresh;
        /// <summary>Native flags.</summary>
        public uint Flags;
        /// <summary>Native type.</summary>
        public uint Type;
        /// <summary>Native name.</summary>
        public fixed byte Name[32];
    }

    /// <summary>Invokes the native drmModeGetConnectorCurrent operation.</summary>
    /// <param name="fd">Native fd argument.</param>
    /// <param name="connector">Native connector argument.</param>
    /// <returns>The native result.</returns>
    [LibraryImport("libdrm.so.2")]
    private static partial Connector* drmModeGetConnectorCurrent(int fd, uint connector);

    /// <summary>Invokes the native drmModeFreeConnector operation.</summary>
    /// <param name="connector">Native connector argument.</param>
    [LibraryImport("libdrm.so.2")]
    private static partial void drmModeFreeConnector(Connector* connector);

    /// <summary>Invokes the native drmModeGetEncoder operation.</summary>
    /// <param name="fd">Native fd argument.</param>
    /// <param name="encoder">Native encoder argument.</param>
    /// <returns>The native result.</returns>
    [LibraryImport("libdrm.so.2")]
    private static partial Encoder* drmModeGetEncoder(int fd, uint encoder);

    /// <summary>Invokes the native drmModeFreeEncoder operation.</summary>
    /// <param name="encoder">Native encoder argument.</param>
    [LibraryImport("libdrm.so.2")]
    private static partial void drmModeFreeEncoder(Encoder* encoder);

    /// <summary>Invokes the native drmModeGetCrtc operation.</summary>
    /// <param name="fd">Native fd argument.</param>
    /// <param name="crtc">Native crtc argument.</param>
    /// <returns>The native result.</returns>
    [LibraryImport("libdrm.so.2")]
    private static partial Crtc* drmModeGetCrtc(int fd, uint crtc);

    /// <summary>Invokes the native drmModeFreeCrtc operation.</summary>
    /// <param name="crtc">Native crtc argument.</param>
    [LibraryImport("libdrm.so.2")]
    private static partial void drmModeFreeCrtc(Crtc* crtc);
}

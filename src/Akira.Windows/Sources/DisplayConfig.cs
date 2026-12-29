using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace Vaporsoft.Akira.Windows;

/// <summary>Reads the applied display topology without changing it.</summary>
internal static unsafe partial class DisplayConfig
{
    /// <summary>CCD all paths.</summary>
    private const uint AllPaths = 1;
    /// <summary>CCD only active paths.</summary>
    private const uint OnlyActivePaths = 2;
    /// <summary>CCD virtual mode aware.</summary>
    private const uint VirtualModeAware = 0x10;
    /// <summary>CCD virtual refresh aware.</summary>
    private const uint VirtualRefreshAware = 0x40;
    /// <summary>CCD path active.</summary>
    private const uint PathActive = 1;
    /// <summary>CCD path supports virtual mode.</summary>
    private const uint PathSupportsVirtualMode = 8;
    /// <summary>CCD path boost refresh rate.</summary>
    private const uint PathBoostRefreshRate = 0x10;
    /// <summary>CCD source type.</summary>
    private const uint SourceType = 1;
    /// <summary>CCD target type.</summary>
    private const uint TargetType = 2;
    /// <summary>CCD invalid index.</summary>
    private const uint InvalidIndex = uint.MaxValue;
    /// <summary>CCD insufficient buffer.</summary>
    private const int InsufficientBuffer = 122;
    /// <summary>CCD invalid parameter.</summary>
    private const int InvalidParameter = 87;
    /// <summary>CCD maximum entries.</summary>
    private const uint MaximumEntries = 16_384;

    /// <summary>Reads all connected targets, including active forced or virtual outputs.</summary>
    /// <param name="cancellationToken">Stops a retry before the next native request.</param>
    /// <returns>Display inventory and any incomplete evidence.</returns>
    internal static (DesktopMonitorSnapshot[] Displays, string[] Warnings) Read(CancellationToken cancellationToken)
    {
        var warnings = new List<string>();
        Path[] paths;
        Mode[] modes;
        bool virtualAware;
        try
        {
            (paths, modes, virtualAware) = Query(AllPaths, cancellationToken);
        }
        catch (Win32Exception)
        {
            (paths, modes, virtualAware) = Query(OnlyActivePaths, cancellationToken);
            warnings.Add("Connected inactive display inventory is unavailable; only active paths were collected.");
        }

        return (Project(paths, modes, virtualAware, FriendlyName, Preferred, warnings), [.. warnings]);
    }

    /// <summary>Finds an adapter in the current topology by an exact normalized PnP instance match.</summary>
    /// <param name="device">A WMI Plug and Play instance identifier.</param>
    /// <returns>A session adapter key, or null if it cannot be proven.</returns>
    internal static string? AdapterFor(string? device)
    {
        if (string.IsNullOrWhiteSpace(device))
            return null;
        try
        {
            var (paths, _, _) = Query(OnlyActivePaths, CancellationToken.None);
            var matches = paths.SelectMany(path => new[] { path.Source.Adapter, path.Target.Adapter }).Distinct()
                .Where(adapter => string.Equals(AdapterInstance(adapter), device, StringComparison.OrdinalIgnoreCase)).ToArray();
            return matches.Length == 1 ? Key(matches[0]) : null;
        }
        catch (Win32Exception)
        {
            return null;
        }
    }

    /// <summary>Projects one row per target, not per source, driver, or candidate path.</summary>
    /// <param name="paths">Native candidate paths.</param>
    /// <param name="modes">Native modes table.</param>
    /// <param name="virtualAware">Whether the mode-index unions are in use.</param>
    /// <param name="name">Reads a target's friendly name.</param>
    /// <param name="preferred">Reads a target's preferred mode.</param>
    /// <param name="warnings">Incomplete evidence.</param>
    /// <returns>The deduplicated display inventory.</returns>
    internal static DesktopMonitorSnapshot[] Project(
        IReadOnlyList<Path> paths, IReadOnlyList<Mode> modes, bool virtualAware,
        Func<Luid, uint, string?> name, Func<Luid, uint, (uint Width, uint Height)?> preferred, List<string> warnings)
    {
        var targets = paths.Where(path => IsActive(path) || path.Target.Available != 0)
            .GroupBy(path => (path.Target.Adapter, path.Target.Id))
            .Select(group => group.OrderByDescending(IsActive).First()).ToArray();
        var sources = targets.Where(IsActive)
            .GroupBy(path => (path.Source.Adapter, path.Source.Id))
            .ToDictionary(group => group.Key, group => group.Count());
        var clones = targets.Where(path => IsActive(path) && virtualAware && (path.Flags & PathSupportsVirtualMode) != 0
                && (path.Source.ModeIndex & 0xffff) != 0xffff)
            .GroupBy(path => (path.Source.Adapter, Clone: path.Source.ModeIndex & 0xffff))
            .ToDictionary(group => group.Key, group => group.Count());

        return [.. targets.Select(path =>
        {
            var target = path.Target;
            var active = IsActive(path);
            var adapter = Key(target.Adapter);
            var id = $"{adapter}:target:{target.Id}";
            var sourceKey = (path.Source.Adapter, path.Source.Id);
            var vm = virtualAware && (path.Flags & PathSupportsVirtualMode) != 0;
            var sourceIndex = Index(path.Source.ModeIndex, vm);
            var targetIndex = Index(target.ModeIndex, vm);
            var source = active ? Find(sourceIndex, SourceType, path.Source.Adapter, path.Source.Id)?.Source : null;
            var signal = active ? Find(targetIndex, TargetType, target.Adapter, target.Id)?.Target : null;
            var refresh = signal?.VerticalRate;
            if (refresh is not { Numerator: > 0, Denominator: > 0 } && active && (path.Flags & PathBoostRefreshRate) == 0)
                refresh = target.Refresh;
            if (refresh is not { Numerator: > 0, Denominator: > 0 })
                refresh = null;
            if (active && (source is null || signal is null))
                warnings.Add("An active display did not provide complete source and target modes.");

            var friendly = name(target.Adapter, target.Id);
            var preferredMode = preferred(target.Adapter, target.Id);
            var model = string.IsNullOrWhiteSpace(friendly) ? "Display" : friendly;
            var mirror = active && (sources.GetValueOrDefault(sourceKey) > 1 ||
                (vm && clones.GetValueOrDefault((path.Source.Adapter, path.Source.ModeIndex & 0xffff)) > 1));
            return new DesktopMonitorSnapshot
            {
                DeviceId = id,
                DisplayId = id,
                AdapterId = adapter,
                SourceId = active ? $"{Key(path.Source.Adapter)}:source:{path.Source.Id}" : null,
                IsConnected = target.Available != 0,
                IsActive = active,
                IsPrimary = source is { } desktop ? desktop.X == 0 && desktop.Y == 0 : null,
                IsMirrored = active ? mirror : null,
                Connector = Technology(target.Technology),
                ModeSource = active && (source != null || signal != null) ? "QueryDisplayConfig" : null,
                LogicalX = source?.X,
                LogicalY = source?.Y,
                LogicalWidth = Positive(source?.Width),
                LogicalHeight = Positive(source?.Height),
                ActivePixelWidth = Positive(signal?.ActiveWidth),
                ActivePixelHeight = Positive(signal?.ActiveHeight),
                PreferredPixelWidth = Positive(preferredMode?.Width),
                PreferredPixelHeight = Positive(preferredMode?.Height),
                RefreshRateNumerator = refresh?.Numerator,
                RefreshRateDenominator = refresh?.Denominator,
                RefreshRateHz = refresh is { } rate ? (double)rate.Numerator / rate.Denominator : null,
                RotationDegrees = active ? target.Rotation switch { 1 => 0, 2 => 90, 3 => 180, 4 => 270, _ => (int?)null } : null,
                Name = model,
                Caption = model,
                MonitorType = friendly,
                ScreenWidth = Positive(source?.Width),
                ScreenHeight = Positive(source?.Height),
            };
        })];

        Mode? Find(uint index, uint type, Luid adapter, uint id) =>
            index < modes.Count && modes[(int)index] is var mode && mode.Type == type && mode.Adapter == adapter && mode.Id == id ? mode : null;
    }

    /// <summary>Translates a path's mode-table index, including the virtual-mode union layout.</summary>
    /// <param name="index">Raw mode index.</param>
    /// <param name="virtualAware">Whether split virtual-mode indices are used.</param>
    /// <returns>The table index or invalid sentinel.</returns>
    private static uint Index(uint index, bool virtualAware) =>
        virtualAware ? (index >> 16) == 0xffff ? InvalidIndex : index >> 16 : index;

    /// <summary>Checks that the path participates in the applied topology.</summary>
    /// <param name="path">The path.</param>
    /// <returns>Whether active.</returns>
    private static bool IsActive(Path path) => (path.Flags & PathActive) != 0;

    /// <summary>Turns zero dimensions into unknown.</summary>
    /// <param name="value">Reported dimension.</param>
    /// <returns>Positive dimension or null.</returns>
    private static uint? Positive(uint? value) => value > 0 ? value : null;

    /// <summary>Formats a nonsecret adapter key scoped to this session.</summary>
    /// <param name="adapter">The native adapter ID.</param>
    /// <returns>The session key.</returns>
    private static string Key(Luid adapter) => $"win:{unchecked((uint)adapter.High):x8}{adapter.Low:x8}";

    /// <summary>Returns a human-readable native connection technology, without guessing unknown values.</summary>
    /// <param name="value">Output technology code.</param>
    /// <returns>Connector label if recognized.</returns>
    private static string? Technology(uint value) => value switch
    {
        0 => "VGA",
        1 => "S-video",
        2 => "Composite",
        3 => "Component",
        4 => "DVI",
        5 => "HDMI",
        6 => "LVDS",
        8 => "D-JPN",
        9 => "SDI",
        10 => "DisplayPort",
        11 => "Embedded DisplayPort",
        12 => "UDI",
        13 => "Embedded UDI",
        14 => "SDTV",
        15 => "Miracast",
        16 => "Indirect wired",
        17 => "Indirect virtual",
        18 => "DisplayPort USB tunnel",
        0x80000000 => "Internal",
        _ => null,
    };

    /// <summary>Gets the reported target name, not its private device path.</summary>
    /// <param name="adapter">The target adapter.</param>
    /// <param name="id">The target ID.</param>
    /// <returns>The friendly name, or null.</returns>
    private static string? FriendlyName(Luid adapter, uint id)
    {
        var request = new TargetName { Header = new(2, (uint)sizeof(TargetName), adapter, id) };
        if (GetDeviceInfo(&request) != 0)
            return null;
        return new string(new ReadOnlySpan<char>(request.Name, 64)).TrimEnd('\0').Trim() is { Length: > 0 } value ? value : null;
    }

    /// <summary>Gets the explicitly preferred target dimensions from CCD.</summary>
    /// <param name="adapter">The target adapter.</param>
    /// <param name="id">The target ID.</param>
    /// <returns>The preferred mode dimensions, or null.</returns>
    private static (uint Width, uint Height)? Preferred(Luid adapter, uint id)
    {
        var request = new PreferredMode { Header = new(3, (uint)sizeof(PreferredMode), adapter, id) };
        return GetDeviceInfo(&request) == 0 && request.Width > 0 && request.Height > 0 ? (request.Width, request.Height) : null;
    }

    /// <summary>Returns an adapter instance ID only for the documented device interface path format.</summary>
    /// <param name="adapter">Native adapter ID.</param>
    /// <returns>A normalized device instance identifier if the path is recognized.</returns>
    private static string? AdapterInstance(Luid adapter)
    {
        var request = new AdapterName { Header = new(4, (uint)sizeof(AdapterName), adapter, 0) };
        if (GetDeviceInfo(&request) != 0)
            return null;
        var path = new string(new ReadOnlySpan<char>(request.Path, 128)).TrimEnd('\0');
        var match = AdapterPath().Match(path);
        return match.Success ? match.Groups[1].Value.Replace('#', '\\') : null;
    }

    /// <summary>Recognizes the exact device-interface path layout.</summary>
    /// <returns>The matching pattern.</returns>
    [GeneratedRegex(@"^\\\\\?\\([^#]+#[^#]+#[^#]+)#\{[0-9A-Fa-f-]{36}\}$", RegexOptions.CultureInvariant)]
    private static partial Regex AdapterPath();

    /// <summary>Retries changing display inventories and falls back from unsupported virtual flags.</summary>
    /// <param name="kind">The path-query scope.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>Paths, mode table and virtual-awareness.</returns>
    private static (Path[] Paths, Mode[] Modes, bool VirtualAware) Query(uint kind, CancellationToken cancellationToken)
    {
        foreach (var flags in new[] { kind | VirtualModeAware | VirtualRefreshAware, kind | VirtualModeAware, kind })
        {
            for (var attempt = 0; attempt < 5; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var error = GetDisplayConfigBufferSizes(flags, out var pathCount, out var modeCount);
                if (error == InvalidParameter && flags != kind)
                    break;
                if (error != 0)
                    throw new Win32Exception(error);
                if (pathCount > MaximumEntries || modeCount > MaximumEntries)
                    throw new Win32Exception(InsufficientBuffer, "Display topology exceeded the bounded query size.");
                var paths = new Path[pathCount];
                var modes = new Mode[modeCount];
                fixed (Path* pathBuffer = paths)
                fixed (Mode* modeBuffer = modes)
                    error = QueryDisplayConfig(flags, ref pathCount, pathBuffer, ref modeCount, modeBuffer, null);
                if (error == InsufficientBuffer)
                    continue;
                if (error == InvalidParameter && flags != kind)
                    break;
                if (error != 0)
                    throw new Win32Exception(error);
                if (pathCount > paths.Length || modeCount > modes.Length)
                    continue;
                return (paths[..(int)pathCount], modes[..(int)modeCount], (flags & VirtualModeAware) != 0);
            }
        }
        throw new Win32Exception(InsufficientBuffer, "Display topology changed during collection.");
    }

    // The CCD ABI uses a signed high DWORD and an unsigned low DWORD for a LUID.
    /// <summary>Native locally unique identifier.</summary>
    /// <param name="Low">Low DWORD.</param>
    /// <param name="High">High DWORD.</param>
    [StructLayout(LayoutKind.Sequential)]
    internal readonly record struct Luid(uint Low, int High);

    /// <summary>Native rational.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct Rational
    {
        /// <summary>Native numerator.</summary>
        public uint Numerator;
        /// <summary>Native denominator.</summary>
        public uint Denominator;
    }

    /// <summary>Native source.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct Source
    {
        /// <summary>Native adapter.</summary>
        public Luid Adapter;
        /// <summary>Native id.</summary>
        public uint Id;
        /// <summary>Native mode index.</summary>
        public uint ModeIndex;
        /// <summary>Native status.</summary>
        public uint Status;
    }

    /// <summary>Native target.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct Target
    {
        /// <summary>Native adapter.</summary>
        public Luid Adapter;
        /// <summary>Native id.</summary>
        public uint Id;
        /// <summary>Native mode index.</summary>
        public uint ModeIndex;
        /// <summary>Native technology.</summary>
        public uint Technology;
        /// <summary>Native rotation.</summary>
        public uint Rotation;
        /// <summary>Native scaling.</summary>
        public uint Scaling;
        /// <summary>Native refresh.</summary>
        public Rational Refresh;
        /// <summary>Native scan line ordering.</summary>
        public uint ScanLineOrdering;
        /// <summary>Native available.</summary>
        public int Available;
        /// <summary>Native status.</summary>
        public uint Status;
    }

    /// <summary>Native path.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct Path
    {
        /// <summary>Native source.</summary>
        public Source Source;
        /// <summary>Native target.</summary>
        public Target Target;
        /// <summary>Native flags.</summary>
        public uint Flags;
    }

    /// <summary>Native source mode.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct SourceMode
    {
        /// <summary>Native width.</summary>
        public uint Width;
        /// <summary>Native height.</summary>
        public uint Height;
        /// <summary>Native format.</summary>
        public uint Format;
        /// <summary>Native x.</summary>
        public int X;
        /// <summary>Native y.</summary>
        public int Y;
    }

    /// <summary>Native signal.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct Signal
    {
        /// <summary>Native pixel rate.</summary>
        public ulong PixelRate;
        /// <summary>Native horizontal rate.</summary>
        public Rational HorizontalRate;
        /// <summary>Native vertical rate.</summary>
        public Rational VerticalRate;
        /// <summary>Native active width.</summary>
        public uint ActiveWidth;
        /// <summary>Native active height.</summary>
        public uint ActiveHeight;
        /// <summary>Native total width.</summary>
        public uint TotalWidth;
        /// <summary>Native total height.</summary>
        public uint TotalHeight;
        /// <summary>Native video standard.</summary>
        public uint VideoStandard;
        /// <summary>Native scan line ordering.</summary>
        public uint ScanLineOrdering;
    }

    /// <summary>Native mode.</summary>
    [StructLayout(LayoutKind.Explicit, Size = 64)]
    internal struct Mode
    {
        /// <summary>Native type.</summary>
        [FieldOffset(0)] public uint Type;
        /// <summary>Native mode ID.</summary>
        [FieldOffset(4)] public uint Id;
        /// <summary>Native adapter ID.</summary>
        [FieldOffset(8)] public Luid Adapter;
        /// <summary>Desktop source mode union member.</summary>
        [FieldOffset(16)] public SourceMode Source;
        /// <summary>Display target signal union member.</summary>
        [FieldOffset(16)] public Signal Target;
    }

    /// <summary>Native request header.</summary>
    /// <param name="Type">Request type.</param>
    /// <param name="Size">Request size in bytes.</param>
    /// <param name="Adapter">Target adapter.</param>
    /// <param name="Id">Target ID.</param>
    [StructLayout(LayoutKind.Sequential)]
    private readonly record struct Header(uint Type, uint Size, Luid Adapter, uint Id);

    /// <summary>Native target name.</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct TargetName
    {
        /// <summary>Native request header.</summary>
        public Header Header;
        /// <summary>Native flags.</summary>
        public uint Flags;
        /// <summary>Native output technology.</summary>
        public uint OutputTechnology;
        /// <summary>Native edid manufacturer.</summary>
        public ushort EdidManufacturer;
        /// <summary>Native edid product.</summary>
        public ushort EdidProduct;
        /// <summary>Native connector instance.</summary>
        public uint ConnectorInstance;
        /// <summary>Native name.</summary>
        public fixed char Name[64];
        /// <summary>Native path.</summary>
        public fixed char Path[128];
    }

    /// <summary>Native preferred mode.</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct PreferredMode
    {
        /// <summary>Native request header.</summary>
        public Header Header;
        /// <summary>Native width.</summary>
        public uint Width;
        /// <summary>Native height.</summary>
        public uint Height;
        /// <summary>Native signal.</summary>
        public Signal Signal;
    }

    /// <summary>Native adapter name.</summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct AdapterName
    {
        /// <summary>Native request header.</summary>
        public Header Header;
        /// <summary>Native path.</summary>
        public fixed char Path[128];
    }

    /// <summary>Invokes the native GetDisplayConfigBufferSizes operation.</summary>
    /// <param name="flags">Native flags argument.</param>
    /// <param name="pathCount">Native pathCount argument.</param>
    /// <param name="modeCount">Native modeCount argument.</param>
    /// <returns>The native result.</returns>
    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int GetDisplayConfigBufferSizes(uint flags, out uint pathCount, out uint modeCount);

    /// <summary>Invokes the native QueryDisplayConfig operation.</summary>
    /// <param name="flags">Native flags argument.</param>
    /// <param name="pathCount">Native pathCount argument.</param>
    /// <param name="paths">Native paths argument.</param>
    /// <param name="modeCount">Native modeCount argument.</param>
    /// <param name="modes">Native modes argument.</param>
    /// <param name="topology">Native topology argument.</param>
    /// <returns>The native result.</returns>
    [LibraryImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int QueryDisplayConfig(uint flags, ref uint pathCount, Path* paths, ref uint modeCount, Mode* modes, void* topology);

    /// <summary>Invokes the native GetDeviceInfo operation.</summary>
    /// <param name="request">Native request argument.</param>
    /// <returns>The native result.</returns>
    [LibraryImport("user32.dll", EntryPoint = "DisplayConfigGetDeviceInfo")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int GetDeviceInfo(void* request);
}

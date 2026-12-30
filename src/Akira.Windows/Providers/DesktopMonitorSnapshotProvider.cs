using System.ComponentModel;
using System.Diagnostics;

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// Display provider for <see cref="DesktopMonitorSnapshot"/>. Queries native CCD and retains WMI as a legacy fallback.
/// </summary>
public sealed class DesktopMonitorSnapshotProvider : WmiCollectionSnapshotProvider<DesktopMonitorSnapshot>
{
    /// <summary>Whether the running system rather than a supplied legacy test executor is queried.</summary>
    private readonly bool _native;

    /// <summary>Creates the monitor provider.</summary>
    /// <param name="executor">An explicit WMI executor for legacy queries, or null to read the native desktop.</param>
    public DesktopMonitorSnapshotProvider(IWmiQueryExecutor? executor = null) : base(executor) => _native = executor is null;

    /// <param name="cancellationToken">Cancels the collection.</param>
    /// <returns>The display inventory or a partial legacy fallback.</returns>
    /// <summary>Uses native CCD for the running desktop and preserves WMI as a partial fallback.</summary>
    public override async Task<SnapshotResult<DesktopMonitorSnapshot[]>> GetSnapshotAsync(CancellationToken cancellationToken = default)
    {
        if (!_native)
            return await base.GetSnapshotAsync(cancellationToken).ConfigureAwait(false);

        var watch = Stopwatch.StartNew();
        try
        {
            var (displays, warnings) = DisplayConfig.Read(cancellationToken);
            return SnapshotResult<DesktopMonitorSnapshot[]>.Ok(displays, "QueryDisplayConfig", watch.Elapsed.TotalMilliseconds, warnings);
        }
        catch (Win32Exception error)
        {
            var legacy = await base.GetSnapshotAsync(cancellationToken).ConfigureAwait(false);
            if (!legacy.Success)
                return SnapshotResult<DesktopMonitorSnapshot[]>.Fail("QueryDisplayConfig / WMI", $"Display topology unavailable ({error.NativeErrorCode}); {legacy.Error}", watch.Elapsed.TotalMilliseconds);

            return SnapshotResult<DesktopMonitorSnapshot[]>.Ok(legacy.Data, "WMI:Win32_DesktopMonitor (legacy)",
                watch.Elapsed.TotalMilliseconds, [.. legacy.Warnings ?? [], $"Native display topology unavailable ({error.NativeErrorCode}); legacy dimensions are not confirmed current modes."]);
        }
    }

    /// <inheritdoc />
    protected override string WmiClassName => "Win32_DesktopMonitor";

    /// <inheritdoc />
    protected override DesktopMonitorSnapshot Map(WmiRow row) => new()
    {
        Availability = row.GetEnum<Availability>("Availability"),
        Bandwidth = row.GetUInt32("Bandwidth"),
        Caption = row.GetString("Caption"),
        ConfigManagerErrorCode = row.GetEnum<DeviceProblem>("ConfigManagerErrorCode"),
        ConfigManagerUserConfig = row.GetBoolean("ConfigManagerUserConfig"),
        CreationClassName = row.GetString("CreationClassName"),
        Description = row.GetString("Description"),
        DeviceId = row.GetString("DeviceID"),
        DisplayType = row.GetEnum<DisplayType>("DisplayType"),
        ErrorCleared = row.GetBoolean("ErrorCleared"),
        ErrorDescription = row.GetString("ErrorDescription"),
        InstallDate = row.GetDateTime("InstallDate"),
        IsLocked = row.GetBoolean("IsLocked"),
        LastErrorCode = row.GetUInt32("LastErrorCode"),
        MonitorManufacturer = row.GetString("MonitorManufacturer"),
        MonitorType = row.GetString("MonitorType"),
        Name = row.GetString("Name"),
        PixelsPerXLogicalInch = row.GetUInt32("PixelsPerXLogicalInch"),
        PixelsPerYLogicalInch = row.GetUInt32("PixelsPerYLogicalInch"),
        PnpDeviceId = row.GetString("PNPDeviceID"),
        PowerManagementCapabilities = row.GetEnumArray<PowerManagementCapability>("PowerManagementCapabilities"),
        PowerManagementSupported = row.GetBoolean("PowerManagementSupported"),
        ScreenHeight = row.GetUInt32("ScreenHeight"),
        ScreenWidth = row.GetUInt32("ScreenWidth"),
        Status = row.GetString("Status"),
        StatusInfo = row.GetEnum<StatusInfo>("StatusInfo"),
        SystemCreationClassName = row.GetString("SystemCreationClassName"),
        SystemName = row.GetString("SystemName"),
    };
}

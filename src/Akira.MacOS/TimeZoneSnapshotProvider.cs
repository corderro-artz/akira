namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="TimeZoneSnapshot"/> from the local time zone, which .NET loads from /etc/localtime.</summary>
/// <param name="system">The system to read.</param>
public sealed class TimeZoneSnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<TimeZoneSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "/etc/localtime";

    private protected override TimeZoneSnapshot Read(MacOSReader reader) => TimeZones.Describe(TimeZoneInfo.Local);
}
